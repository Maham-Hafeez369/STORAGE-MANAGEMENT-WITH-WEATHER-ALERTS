using CompleteWebApi.Data;
using CompleteWebApi.Exceptions;
using CompleteWebApi.Models;
using CompleteWebApi.Repository.Interfaces;
using Dapper;
using MySqlConnector;

namespace CompleteWebApi.Repository.Implementation;

public class ProductRepository : IProductRepository
{
    private readonly IDbConnectionFactory _factory;

    public ProductRepository(IDbConnectionFactory factory)
    {
        _factory = factory;
    }

    public async Task<bool> NameExistsAsync(string productName, CancellationToken ct = default)
    {
        const string sql = "SELECT EXISTS (SELECT 1 FROM products WHERE product_name = @productName);";

        using var db = await _factory.CreateOpenConnectionAsync(ct);

        return await db.ExecuteScalarAsync<bool>(
            new CommandDefinition(sql, new { productName }, cancellationToken: ct));
    }

    public async Task<Product> CreateAsync(Product product, CancellationToken ct = default)
    {
        const string sql = """
            INSERT INTO products
                (product_name, unit_weight_kg, unit_volume_m3,
                 min_temperature, max_temperature, min_humidity, max_humidity, is_active)
            VALUES
                (@ProductName, @UnitWeightKg, @UnitVolumeM3,
                 @MinTemperature, @MaxTemperature, @MinHumidity, @MaxHumidity, @IsActive);

            SELECT * FROM products WHERE product_id = LAST_INSERT_ID();
            """;

        using var db = await _factory.CreateOpenConnectionAsync(ct);

        try
        {
            return await db.QuerySingleAsync<Product>(
                new CommandDefinition(sql, product, cancellationToken: ct));
        }
        catch (MySqlException ex) when (ex.ErrorCode == MySqlErrorCode.DuplicateKeyEntry)
        {
            // two requests with the same name at the same time
            throw new ConflictException("A product with this name already exists.");
        }
    }
}
