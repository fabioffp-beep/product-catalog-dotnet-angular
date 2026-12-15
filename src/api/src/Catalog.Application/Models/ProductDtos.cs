using System;
using System.ComponentModel.DataAnnotations;


namespace Catalog.Application.Models
{
    public record CreateProductRequest(
        [Required, MaxLength(50)] string InternalReference,
        [Required, MaxLength(200)] string Name,
        [Range(0.01, 1_000_000)] decimal Price,
        [MaxLength(2000)] string? Description,
        [Range(0, int.MaxValue)] int Stock = 0);

    public record UpdateProductRequest(
        [Required, MaxLength(50)] string InternalReference,
        [Required, MaxLength(200)] string Name,
        [Range(0.01, 1_000_000)] decimal Price,
        [MaxLength(2000)] string? Description,
        [Required] Guid? Version);


    public record ProductResponse(
        int Id, string InternalReference, string Name, decimal Price, string? Description, int Stock, Guid Version, DateTimeOffset CreatedAt, DateTimeOffset? UpdatedAt);

    public record PagedResponse<T>(IReadOnlyList<T> Items, int Page, int PageSize, int TotalCount);

}
