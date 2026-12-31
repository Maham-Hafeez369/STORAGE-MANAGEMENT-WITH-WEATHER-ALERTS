using CompleteWebApi.Dtos.RequestDtos;
using CompleteWebApi.Dtos.ResponseDtos;
using CompleteWebApi.Models;

namespace CompleteWebApi.Mapping;

public static class ProductMapper
{
    public static Product ToModel(CreateProductRequest request) => new()
    {
        ProductName = request.ProductName.Trim(),
        UnitWeightKg = request.UnitWeightKg!.Value,
        UnitVolumeM3 = request.UnitVolumeM3!.Value,
        MinTemperature = request.MinTemperature!.Value,
        MaxTemperature = request.MaxTemperature!.Value,
        MinHumidity = request.MinHumidity!.Value,
        MaxHumidity = request.MaxHumidity!.Value,
        IsActive = true
    };

    public static ProductResponse ToResponse(Product product) => new()
    {
        ProductId = product.ProductId,
        ProductName = product.ProductName,
        UnitWeightKg = product.UnitWeightKg,
        UnitVolumeM3 = product.UnitVolumeM3,
        MinTemperature = product.MinTemperature,
        MaxTemperature = product.MaxTemperature,
        MinHumidity = product.MinHumidity,
        MaxHumidity = product.MaxHumidity,
        IsActive = product.IsActive
    };
}
