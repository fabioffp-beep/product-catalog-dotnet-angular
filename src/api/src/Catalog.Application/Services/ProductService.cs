using Catalog.Application.Enums;
using Catalog.Application.Interfaces;
using Catalog.Application.Mapping;
using Catalog.Application.Models;
using Catalog.Domain.Exceptions;
using Catalog.Domain.Products;
using System;
using System.Collections.Generic;
using System.Text;

namespace Catalog.Application.Services
{
    public class ProductService : IProductService
    {
        private readonly IProductRepository _repo;
        private readonly TimeProvider _time;
        public ProductService(IProductRepository repository, TimeProvider time)
        {
            _repo = repository;
            _time = time;
        }




        public async Task<ProductResponse> CreateAsync(CreateProductRequest request, CancellationToken ct)
        {
            var reference = request.InternalReference.Trim();

            if (await _repo.ExistsByReferenceAsync(reference, null, ct))
                throw new DuplicateReferenceException(reference);

            var product = new Product(reference, request.Name, request.Price, _time.GetUtcNow(), request.Stock, request.Description);

            await _repo.AddAsync(product, ct);

            return product.ToResponse();
        }


        public async Task<ProductResponse> UpdateAsync(int id, UpdateProductRequest request, CancellationToken ct)
        {
            var product = await _repo.GetByIdAsync(id, ct) ?? throw new NotFoundException("Product", id);

            var reference = request.InternalReference.Trim();

            if (await _repo.ExistsByReferenceAsync(reference, id, ct))
                throw new DuplicateReferenceException(reference);

            product.Update(reference, request.Name, request.Price, _time.GetUtcNow(), request.Description);

            await _repo.UpdateAsync(product, request.Version!.Value, ct);

            return product.ToResponse();
        }

        public async Task<ProductResponse> AddToStockAsync(int id, int quantity, CancellationToken ct)
        {
            ValidateQuantity(quantity);

            var updated = await _repo.AddToStockAsync(id, quantity, ct);

            var product = await _repo.GetByIdAsync(id, ct) ?? throw new NotFoundException("Product", id);

            if (!updated)
            {
                throw new DomainValidationException("quantity", "Stock would exceed maximum allowed.");
            }

            return product.ToResponse();
        }


        public async Task<ProductResponse> DecrementStockAsync(int id, int quantity, CancellationToken ct)
        {
            ValidateQuantity(quantity);

            var result = await _repo.DecrementStockAsync(id, quantity, ct);

            switch (result)
            {
                case StockDecrementResult.NotFound:
                    throw new NotFoundException("Product", id);
                case StockDecrementResult.InsufficientStock:
                    throw new InsufficientStockException(id, quantity);
            }

            var product = await _repo.GetByIdAsync(id, ct) ?? throw new NotFoundException("Product", id);

            return product.ToResponse();
        }

        public async Task DeleteAsync(int id, CancellationToken ct)
        {
            var deleted = await _repo.DeleteAsync(id, ct);

            if (!deleted) throw new NotFoundException("Product", id);
        }

        public async Task<ProductResponse> GetByIdAsync(int id, CancellationToken ct)
        {
            var product = await _repo.GetByIdAsync(id, ct) ?? throw new NotFoundException("Product", id);

            return product.ToResponse();
        }

        public async Task<IReadOnlyList<ProductResponse>> GetByStockLevelAsync(int min, int max, CancellationToken ct)
        {
            if (min < 0)
                throw new DomainValidationException("min", "Minimum stock must be 0 or greater.");

            if (max < min)
                throw new DomainValidationException("max", "Maximum stock must be greater than or equal to the minimum.");

            return (await _repo.GetByStockLevelAsync(min, max, ct)).ToResponse();


        }

        public async Task<PagedResponse<ProductResponse>> GetListAsync(int page, int pageSize, string? sortBy, bool descending, CancellationToken ct)
        {
            page = Math.Max(page, 1);
            pageSize = Math.Clamp(pageSize, 1, 100);

            var (items, total) = await _repo.GetListAsync(page, pageSize, sortBy, descending, ct);

            return new PagedResponse<ProductResponse>(items.ToResponse(), page, pageSize, total);

        }

        public async Task<IReadOnlyList<ProductResponse>> SearchByNameAsync(string name, CancellationToken ct)
        {
            if (String.IsNullOrWhiteSpace(name)) throw new DomainValidationException("name", "Supplied search term is not valid");

            name = name.Trim();

            var products = await _repo.SearchByNameAsync(name, ct);

            return products.ToResponse();
        }






        private static void ValidateQuantity(int quantity)
        {
            if (quantity <= 0)
            {
                throw new DomainValidationException("quantity", "Quantity must be greater than 0.");
            }
        }
    }
}
