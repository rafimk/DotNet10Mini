using DotNet10.Web.Domain.ProductAggregate;

namespace DotNet10.Web.ProductFeatures;
public record ProductDto(ProductId Id, string Name, decimal UnitPrice);
