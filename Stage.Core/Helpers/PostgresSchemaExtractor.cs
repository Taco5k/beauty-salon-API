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
public class PostgresSchemaExtractor : ISchemaExtractor
{
    private readonly string _connectionString;

    public PostgresSchemaExtractor(string connectionString)
    {
        _connectionString = connectionString;
    }

    public async Task<string> GetDatabaseSchemaContextAsync()
    {
        var schemaBuilder = new StringBuilder();
        schemaBuilder.AppendLine("=== DATABASE SCHEMA ===");
        schemaBuilder.AppendLine();

        const string schemaQuery = @"
            SELECT 
                t.table_name,
                c.column_name,
                c.data_type,
                c.is_nullable,
                CASE 
                    WHEN pk.column_name IS NOT NULL THEN 'PRIMARY KEY'
                    WHEN fk.column_name IS NOT NULL THEN 'FOREIGN KEY -> ' || fk.foreign_table_name || '(' || fk.foreign_column_name || ')'
                    ELSE ''
                END as key_info
            FROM information_schema.tables t
            INNER JOIN information_schema.columns c 
                ON t.table_name = c.table_name 
                AND t.table_schema = c.table_schema
            LEFT JOIN (
                SELECT 
                    kcu.table_name,
                    kcu.column_name
                FROM information_schema.table_constraints tc
                JOIN information_schema.key_column_usage kcu 
                    ON tc.constraint_name = kcu.constraint_name
                    AND tc.table_schema = kcu.table_schema
                WHERE tc.constraint_type = 'PRIMARY KEY'
            ) pk ON c.table_name = pk.table_name AND c.column_name = pk.column_name
            LEFT JOIN (
                SELECT 
                    kcu.table_name,
                    kcu.column_name,
                    ccu.table_name AS foreign_table_name,
                    ccu.column_name AS foreign_column_name
                FROM information_schema.table_constraints AS tc 
                JOIN information_schema.key_column_usage AS kcu
                    ON tc.constraint_name = kcu.constraint_name
                    AND tc.table_schema = kcu.table_schema
                JOIN information_schema.constraint_column_usage AS ccu
                    ON ccu.constraint_name = tc.constraint_name
                    AND ccu.table_schema = tc.table_schema
                WHERE tc.constraint_type = 'FOREIGN KEY'
            ) fk ON c.table_name = fk.table_name AND c.column_name = fk.column_name
            WHERE t.table_schema = 'public' 
                AND t.table_type = 'BASE TABLE'
            ORDER BY t.table_name, c.ordinal_position;";

        using var connection = new NpgsqlConnection(_connectionString);
        await connection.OpenAsync();
        
        using var command = new NpgsqlCommand(schemaQuery, connection);
        using var reader = await command.ExecuteReaderAsync();

        string? currentTable = null;

        while (await reader.ReadAsync())
        {
            string tableName = reader["table_name"].ToString()!;
            string columnName = reader["column_name"].ToString()!;
            string dataType = reader["data_type"].ToString()!;
            string isNullable = reader["is_nullable"].ToString()!;
            string keyInfo = reader["key_info"]?.ToString() ?? "";

            // New table section
            if (currentTable != tableName)
            {
                if (currentTable != null)
                {
                    schemaBuilder.AppendLine(); // Spacing between tables
                }
                
                currentTable = tableName;
                schemaBuilder.AppendLine($"Table: \"{tableName}\"");
                schemaBuilder.AppendLine("Columns:");
            }

            // Column details
            string nullableText = isNullable == "YES" ? "NULLABLE" : "NOT NULL";
            string keyText = string.IsNullOrWhiteSpace(keyInfo) ? "" : $" [{keyInfo}]";
            
            schemaBuilder.AppendLine($"  - \"{columnName}\" ({dataType}, {nullableText}){keyText}");
        }

        schemaBuilder.AppendLine();
        schemaBuilder.AppendLine("=== CRITICAL SQL GENERATION RULES ===");
        schemaBuilder.AppendLine("1. PostgreSQL is case-sensitive - use EXACT table and column names as shown");
        schemaBuilder.AppendLine("2. ALWAYS wrap identifiers in double quotes: \"Customers\", \"Id\", \"CustomerName\"");
        schemaBuilder.AppendLine("3. Map user terms to actual table names:");
        schemaBuilder.AppendLine("   - 'customers' or 'customer' → \"Customers\"");
        schemaBuilder.AppendLine("   - 'users' or 'user' → \"Users\"");
        schemaBuilder.AppendLine("   - 'orders' or 'order' → \"Orders\"");
        schemaBuilder.AppendLine("   - etc. (apply this pattern to all tables)");
        schemaBuilder.AppendLine("4. ONLY generate SELECT queries - never INSERT, UPDATE, DELETE, DROP, ALTER");
        schemaBuilder.AppendLine("5. Use JOINs for queries involving multiple tables (follow foreign key relationships)");
        schemaBuilder.AppendLine();
        schemaBuilder.AppendLine("=== EXAMPLE QUERIES ===");
        schemaBuilder.AppendLine("User: \"How many customers?\" → SELECT COUNT(*) as \"Total\" FROM \"Customers\"");
        schemaBuilder.AppendLine("User: \"List users\" → SELECT * FROM \"Users\" LIMIT 10");
        schemaBuilder.AppendLine("User: \"Orders by customer\" → SELECT c.\"Name\", COUNT(o.\"Id\") FROM \"Customers\" c LEFT JOIN \"Orders\" o ON c.\"Id\" = o.\"CustomerId\" GROUP BY c.\"Name\"");

        return schemaBuilder.ToString();
    }
}