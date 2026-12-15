using Catalog.Application.Enums;
using Catalog.Domain.Products;
using System;


namespace Catalog.Application.Interfaces
{
    public interface IProductRepository
    {
        Task<Product?> GetByIdAsync(int id, CancellationToken ct);

        Task<IReadOnlyList<Product>> SearchByNameAsync(string searchName, CancellationToken ct);

        Task<(IReadOnlyList<Product> Items, int TotalCount)> GetListAsync(int page, int pageSize, string? sortBy, bool descending, CancellationToken ct);
        Task<IReadOnlyList<Product>> GetByStockLevelAsync(int minStockLevel, int maxStockLevel, CancellationToken ct);

        Task<bool> ExistsByReferenceAsync(string reference, int? excludeProdId, CancellationToken ct);

        Task<Product> AddAsync(Product product, CancellationToken ct);

        Task UpdateAsync(Product product, Guid expectedVersion, CancellationToken ct);

        Task<bool> DeleteAsync(int id, CancellationToken ct);

        Task<StockDecrementResult> DecrementStockAsync(int id, int quantity, CancellationToken ct);

        Task<bool> AddToStockAsync(int id, int quantity, CancellationToken ct);

    }
}
