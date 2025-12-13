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
    private readonly string _connectionString = connectionString;

    public async Task<IDataReader> ExecuteReaderAsync(string sqlQuery)
    {
        var connection = new NpgsqlConnection(_connectionString);
        var command = new NpgsqlCommand(sqlQuery, connection);

        try
        {
            await connection.OpenAsync();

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