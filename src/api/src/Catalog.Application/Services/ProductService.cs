using Catalog.Application.Interfaces;
using Catalog.Application.Models;
using Catalog.Domain.Products;
using System;
using System.Collections.Generic;
using System.Text;

namespace Catalog.Application.Services
{
    internal class ProductService : IProductService
    {
        public Task<ProductResponse> AddToStockAsync(int id, int quantity, CancellationToken ct)
        {
            throw new NotImplementedException();
        }

        public Task<ProductResponse> CreateAsync(CreateProductRequest request, CancellationToken ct)
        {
            throw new NotImplementedException();
        }

        public Task<ProductResponse> DecrementStockAsync(int id, int quantity, CancellationToken ct)
        {
            throw new NotImplementedException();
        }

        public Task DeleteAsync(int id, CancellationToken ct)
        {
            throw new NotImplementedException();
        }

        public Task<ProductResponse> GetByIdAsync(int id, CancellationToken ct)
        {
            throw new NotImplementedException();
        }

        public Task<IReadOnlyList<ProductResponse>> GetByStockLevelAsync(int min, int max, CancellationToken ct)
        {
            throw new NotImplementedException();
        }

        public Task<PagedResponse<ProductResponse>> GetListAsync(int page, int pageSize, string? sortBy, bool descending, CancellationToken ct)
        {
            throw new NotImplementedException();
        }

        public Task<IReadOnlyList<ProductResponse>> SearchByNameAsync(string name, CancellationToken ct)
        {
            throw new NotImplementedException();
        }

        public Task<ProductResponse> UpdateAsync(int id, UpdateProductRequest request, CancellationToken ct)
        {
            throw new NotImplementedException();
        }
    }
}
