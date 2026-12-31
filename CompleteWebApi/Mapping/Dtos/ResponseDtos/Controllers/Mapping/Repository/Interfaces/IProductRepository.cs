using CompleteWebApi.Models;

namespace CompleteWebApi.Repository.Interfaces;

public interface IProductRepository
{
    Task<bool> NameExistsAsync(string productName, CancellationToken ct = default);
    Task<Product> CreateAsync(Product product, CancellationToken ct = default);
}
