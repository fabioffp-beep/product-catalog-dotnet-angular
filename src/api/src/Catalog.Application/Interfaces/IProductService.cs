using Catalog.Application.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace Catalog.Application.Interfaces
{
    public interface IProductService
    {

        Task<PagedResponse<ProductResponse>> GetListAsync(int page, int pageSize, string? sortBy, bool descending, CancellationToken ct);
        Task<ProductResponse> GetByIdAsync(int id, CancellationToken ct);
        Task<ProductResponse> CreateAsync(CreateProductRequest request, CancellationToken ct);
        Task<ProductResponse> UpdateAsync(int id, UpdateProductRequest request, CancellationToken ct);
        Task DeleteAsync(int id, CancellationToken ct);
        Task<ProductResponse> DecrementStockAsync(int id, int quantity, CancellationToken ct);
        Task<ProductResponse> AddToStockAsync(int id, int quantity, CancellationToken ct);
        Task<IReadOnlyList<ProductResponse>> SearchByNameAsync(string name, CancellationToken ct);
        Task<IReadOnlyList<ProductResponse>> GetByStockLevelAsync(int min, int max, CancellationToken ct);
    }
}
