using CompleteWebApi.Dtos.RequestDtos;
using CompleteWebApi.Dtos.ResponseDtos;
using CompleteWebApi.Exceptions;
using CompleteWebApi.Mapping;
using CompleteWebApi.Repository.Interfaces;
using CompleteWebApi.Services.Interfaces;

namespace CompleteWebApi.Services.Implementation;

public class ProductService : IProductService
{
    private readonly IProductRepository _productRepository;

    public ProductService(IProductRepository productRepository)
    {
        _productRepository = productRepository;
    }

    public async Task<ProductResponse> CreateAsync(
        CreateProductRequest request,
        CancellationToken ct = default)
    {
        var product = ProductMapper.ToModel(request);

        if (product.MinTemperature > product.MaxTemperature)
        {
            throw new AppException(400, "Bad Request",
                "Minimum temperature cannot be greater than maximum temperature.");
        }

        if (product.MinHumidity > product.MaxHumidity)
        {
            throw new AppException(400, "Bad Request",
                "Minimum humidity cannot be greater than maximum humidity.");
        }

        if (await _productRepository.NameExistsAsync(product.ProductName, ct))
        {
            throw new ConflictException("A product with this name already exists.");
        }

        var createdProduct = await _productRepository.CreateAsync(product, ct);

        return ProductMapper.ToResponse(createdProduct);
    }
}
