using System;
using System.ComponentModel.DataAnnotations;


namespace Catalog.Application.Models
{
    public record CreateProductRequest(
        [property: Required, MaxLength(50)] string InternalReference,
        [property: Required, MaxLength(200)] string Name,
        [property: Range(0.01, 1_000_000)] decimal Price,
        [property: MaxLength(2000)] string? Description,
        [property: Range(0, int.MaxValue)] int Stock = 0);

    public record UpdateProductRequest(
        [property: Required, MaxLength(50)] string InternalReference,
        [property: Required, MaxLength(200)] string Name,
        [property: Range(0.01, 1_000_000)] decimal Price,
        [property: MaxLength(2000)] string? Description,
        [property: Required] Guid? Version);


    public record ProductResponse(
        int Id, string InternalReference, string Name, decimal Price, string? Description, int Stock, Guid Version, DateTimeOffset CreatedAt, DateTimeOffset? UpdatedAt);

    public record PagedResponse<T>(IReadOnlyList<T> Items, int Page, int PageSize, int TotalCount);

}
