using FastEndpoints;
using FluentValidation;
using DotNet10.Web.Infrastructure.Data;
using DotNet10.Web.Products;

namespace DotNet10.Web.ProductFeatures.List;

public sealed class CreateProductRequest
{ 
  public string Name { get; init; } = string.Empty;
  public decimal UnitPrice { get; init; }
}

// TODO: Add DbContext injection
// AppDbContext dbContext
public class CreateEndpoint() : 
  Endpoint<CreateProductRequest, ProductRecord>
{
  public override void Configure()
  {
    Post("/Products");
    AllowAnonymous();

    Tags("Products");

    Description(builder => builder
      .Accepts<CreateProductRequest>()
      .Produces<ProductRecord>(200, "application/json")
      .ProducesProblem(400));
  }

  public override async Task HandleAsync(CreateProductRequest request,
    CancellationToken cancellationToken)
  {
    // TODO: Use DbContext to create product
  }

}
