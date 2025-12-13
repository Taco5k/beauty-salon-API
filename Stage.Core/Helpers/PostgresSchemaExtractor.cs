using System.Text;
using Npgsql;

/// <summary>
/// Defines the contract for extracting the database schema structure 
/// into a context string suitable for an LLM.
/// </summary>
public interface ISchemaExtractor
{
    Task<string> GetDatabaseSchemaContextAsync();
}

/// <summary>
/// Implements schema extraction for PostgreSQL by querying the information_schema views.
/// </summary>
public class PostgresSchemaExtractor(string connectionString) : ISchemaExtractor
{
    private readonly string _connectionString = connectionString;

    public async Task<string> GetDatabaseSchemaContextAsync()
    {
        var schemaBuilder = new StringBuilder();

        const string schemaQuery = @"
            SELECT 
                t.TABLE_NAME, 
                c.COLUMN_NAME, 
                c.DATA_TYPE
            FROM 
                information_schema.tables t
            INNER JOIN 
                information_schema.columns c 
                ON t.TABLE_NAME = c.TABLE_NAME AND t.TABLE_SCHEMA = c.TABLE_SCHEMA
            WHERE 
                t.TABLE_TYPE = 'BASE TABLE'
                AND t.TABLE_SCHEMA = 'public' 
            ORDER BY 
                t.TABLE_NAME, c.ORDINAL_POSITION;";

        using (var connection = new NpgsqlConnection(_connectionString))
        {
            await connection.OpenAsync();
            using (var command = new NpgsqlCommand(schemaQuery, connection))
            using (var reader = await command.ExecuteReaderAsync())
            {
                string currentTable = string.Empty;
                var columns = new List<string>();

                while (reader.Read())
                {
                    string tableName = reader["TABLE_NAME"].ToString()!;
                    string columnName = reader["COLUMN_NAME"].ToString()!;
                    string dataType = reader["DATA_TYPE"].ToString()!;

                    if (tableName != currentTable && currentTable != string.Empty)
                    {
                        schemaBuilder.AppendLine($"TABLE: {currentTable} ({string.Join(", ", columns)});");
                        columns.Clear();
                    }
                    
                    currentTable = tableName;
                    columns.Add($"{columnName} {dataType}");
                }

                if (currentTable != string.Empty)
                {
                    schemaBuilder.AppendLine($"TABLE: {currentTable} ({string.Join(", ", columns)});");
                }
            }
        }

        return schemaBuilder.ToString();
    }
}