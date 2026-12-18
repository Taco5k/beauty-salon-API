using System.Data;
using Npgsql;

namespace Stage.Core.Helpers;

/// <summary>
/// Defines the contract for executing read-only SQL queries against a database.
/// </summary>
public interface IDbExecutor
{
    Task<IDataReader> ExecuteReaderAsync(string sqlQuery);
}

/// <summary>
/// Implements database execution for PostgreSQL using the Npgsql provider.
/// </summary>
public class PostgresDbExecutor(string connectionString) : IDbExecutor
{
    // Own pool (different Application Name), so read-only sessions never reach EF Core
    private readonly string _connectionString =
        new NpgsqlConnectionStringBuilder(connectionString) { ApplicationName = "stage-ai-readonly" }.ConnectionString;

    public async Task<IDataReader> ExecuteReaderAsync(string sqlQuery)
    {
        var connection = new NpgsqlConnection(_connectionString);
        var command = new NpgsqlCommand(sqlQuery, connection);

        try
        {
            await connection.OpenAsync();

            // The query is written by an LLM, so never trust it: the session is read-only
            // (writes fail even if the text sneaks past the SELECT check) and has a time limit.
            await using (var guard = new NpgsqlCommand(
                "SET SESSION CHARACTERISTICS AS TRANSACTION READ ONLY; SET statement_timeout = 5000;", connection))
            {
                await guard.ExecuteNonQueryAsync();
            }

            // CommandBehavior.CloseConnection ensures the connection is closed when the reader is disposed.
            return await command.ExecuteReaderAsync(CommandBehavior.CloseConnection);
        }
        catch (NpgsqlException ex)
        {
            connection.Close(); 
            throw new InvalidOperationException($"PostgreSQL query failed: {ex.Message}", ex);
        }
    }
}