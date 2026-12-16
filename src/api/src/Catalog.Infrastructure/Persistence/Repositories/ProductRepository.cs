using Catalog.Application.Enums;
using Catalog.Application.Interfaces;
using Catalog.Domain.Exceptions;
using Catalog.Domain.Products;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Immutable;


namespace Catalog.Infrastructure.Persistence.Repositories
{
    public class ProductRepository : IProductRepository
    {
        private readonly CatalogDbContext _db;
        public ProductRepository(CatalogDbContext db)
        {
            _db = db;
        }


        public async Task<Product> AddAsync(Product product, CancellationToken ct)
        {
            _db.Products.Add(product);
            try { await _db.SaveChangesAsync(ct); }
            catch (DbUpdateException ex) when (IsUniqueViolation(ex))
            {
                throw new DuplicateReferenceException(product.InternalReference);
            }

            return product;
        }

        public async Task<bool> AddToStockAsync(int id, int quantity, CancellationToken ct)
        {
            var rows = await _db.Products.Where(p => p.Id == id && p.Stock <= int.MaxValue - quantity)
                                        .ExecuteUpdateAsync(s => s.SetProperty(p => p.Stock, p => p.Stock + quantity), ct);
            return rows > 0;
        }

        public async Task<StockDecrementResult> DecrementStockAsync(int id, int quantity, CancellationToken ct)
        {
            var rows = await _db.Products.Where(p => p.Id == id && p.Stock >= quantity)
                             .ExecuteUpdateAsync(s => s.SetProperty(p => p.Stock, p => p.Stock - quantity), ct);

            if (rows > 0) return StockDecrementResult.Success;

            var exists = await _db.Products.AnyAsync(p => p.Id == id, ct);
            return exists ? StockDecrementResult.InsufficientStock : StockDecrementResult.NotFound;
        }

        public async Task<bool> DeleteAsync(int id, CancellationToken ct)
        {
            var rows = await _db.Products.Where(p => p.Id == id).ExecuteDeleteAsync(ct);

            return rows > 0;

        }

        public async Task<bool> ExistsByReferenceAsync(string reference, int? excludeProdId, CancellationToken ct)
        {
            return await _db.Products.AnyAsync(p => p.InternalReference == reference && (excludeProdId == null || p.Id != excludeProdId), ct);
        }

        public async Task<Product?> GetByIdAsync(int id, CancellationToken ct)
        {
            return await _db.Products.FirstOrDefaultAsync(p => p.Id == id, ct);
        }

        public async Task<IReadOnlyList<Product>> GetByStockLevelAsync(int minStockLevel, int maxStockLevel, CancellationToken ct)
        {
            return await _db.Products.AsNoTracking().Where(p => p.Stock <= maxStockLevel && p.Stock >= minStockLevel).OrderBy(p => p.Id).Take(100).ToListAsync(ct);
        }

        public async Task<(IReadOnlyList<Product> Items, int TotalCount)> GetListAsync(int page, int pageSize, string? sortBy, bool descending, CancellationToken ct)
        {
            IQueryable<Product> query = _db.Products.AsNoTracking();

            IOrderedQueryable<Product> orderedQuery = (sortBy?.ToLowerInvariant(), descending) switch
            {
                ("name", false) => query.OrderBy(p => p.Name),
                ("name", true) => query.OrderByDescending(p => p.Name),
                ("price", false) => query.OrderBy(p => p.Price),
                ("price", true) => query.OrderByDescending(p => p.Price),
                ("stock", false) => query.OrderBy(p => p.Stock),
                ("stock", true) => query.OrderByDescending(p => p.Stock),
                ("createdat", false) => query.OrderBy(p => p.CreatedAt),
                ("createdat", true) => query.OrderByDescending(p => p.CreatedAt),
                (_, true) => query.OrderByDescending(p => p.Id),
                _ => query.OrderBy(p => p.Id)
            };

            query = orderedQuery.ThenBy(p => p.Id);


            var total = await query.CountAsync(ct);

            var skip = (int)Math.Min((long)(page - 1) * pageSize, int.MaxValue);

            var items = await query.Skip(skip).Take(pageSize).ToListAsync(ct);

            return (items, total);
        }

        public async Task<IReadOnlyList<Product>> SearchByNameAsync(string searchName, CancellationToken ct)
        {
            return await _db.Products.AsNoTracking().Where(p => p.Name.Contains(searchName)).OrderBy(p => p.Id).Take(100).ToListAsync(ct);
        }

        public async Task UpdateAsync(Product product, Guid expectedVersion, CancellationToken ct)
        {
            _db.Entry(product).Property(p => p.Version).OriginalValue = expectedVersion;

            try
            {
                await _db.SaveChangesAsync(ct);
            }
            catch (DbUpdateConcurrencyException)
            {
                throw new ConcurrencyConflictException();
            }
            catch (DbUpdateException ex) when (IsUniqueViolation(ex))
            {
                throw new DuplicateReferenceException(product.InternalReference);
            }
        }

        private static bool IsUniqueViolation(DbUpdateException ex) =>
            ex.InnerException is Microsoft.Data.SqlClient.SqlException sql
            && (sql.Number == 2601);
    }
}
