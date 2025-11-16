using DotNet10.Web.Domain.CartAggregate;
using DotNet10.Web.Domain.GuestUserAggregate;
using DotNet10.Web.Domain.OrderAggregate;
using DotNet10.Web.Domain.ProductAggregate;
using Vogen;

namespace DotNet10.Web.Infrastructure.Data.Config;

[EfCoreConverter<ProductId>]
[EfCoreConverter<CartId>]
[EfCoreConverter<CartItemId>]
[EfCoreConverter<GuestUserId>]
[EfCoreConverter<OrderId>]
[EfCoreConverter<OrderItemId>]
[EfCoreConverter<Quantity>]
[EfCoreConverter<Price>]
internal partial class VogenEfCoreConverters;
