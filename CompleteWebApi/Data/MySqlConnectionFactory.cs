using MySqlConnector;
using System.Data;

namespace CompleteWebApi.Data;

public class MySqlConnectionFactory : IDbConnectionFactory
{
    private readonly string _connectionString;

    public MySqlConnectionFactory(IConfiguration configuration)
    {
        _connectionString = configuration.GetConnectionString("ColdStoreDb")
            ?? throw new InvalidOperationException(
                "Connection string 'ColdStoreDb' is missing. Check appsettings.json.");
    }

    public async Task<IDbConnection> CreateOpenConnectionAsync(
        CancellationToken ct = default)
    {
        var connection = new MySqlConnection(_connectionString);

        try
        {
            await connection.OpenAsync(ct);
            return connection;
        }
        catch
        {
            await connection.DisposeAsync();
            throw;
        }
    }
}