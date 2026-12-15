using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Catalog.Application.Models;
using Catalog.Domain.Products;


namespace Catalog.Application.Mapping
{
    public static class ProductMapping
    {
        public static ProductResponse ToResponse(this Product p) =>
            new(p.Id, p.InternalReference, p.Name, p.Price, p.Description,
                p.Stock, p.Version, p.CreatedAt, p.UpdatedAt);

        public static IReadOnlyList<ProductResponse> ToResponse(this IEnumerable<Product> products) => products.Select(p => p.ToResponse()).ToList();
    }
}
