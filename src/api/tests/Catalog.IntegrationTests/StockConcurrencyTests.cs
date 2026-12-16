using Catalog.Application.Enums;
using Catalog.Application.Interfaces;
using Catalog.Domain.Products;
using Catalog.Infrastructure.Persistence;
using Catalog.Infrastructure.Persistence.Repositories;
using Microsoft.EntityFrameworkCore;
using Microsoft.VisualStudio.TestPlatform.Utilities;
using Xunit.Abstractions;


namespace Catalog.IntegrationTests
{
    public class StockConcurrencyTests : IAsyncLifetime
    {
        private readonly ITestOutputHelper _output;

        private static readonly string ConnectionString =
            Environment.GetEnvironmentVariable("CATALOG_TEST_CONNECTION")
            ?? "Server=localhost,1433;Database=CatalogDb_Tests;User Id=sa;Password=p4s5w0rd!396;TrustServerCertificate=True";
        public StockConcurrencyTests(ITestOutputHelper output) => _output = output;
        private readonly DbContextOptions<CatalogDbContext> _options =
            new DbContextOptionsBuilder<CatalogDbContext>().UseSqlServer(ConnectionString).Options;

        // runs before the test: create the test DB with the real migrations
        public async Task InitializeAsync()
        {
            await using var db = new CatalogDbContext(_options);
            await db.Database.MigrateAsync();
        }

        // runs after the test: throw the test DB away
        public async Task DisposeAsync()
        {
            await using var db = new CatalogDbContext(_options);
            await db.Database.EnsureDeletedAsync();
        }

        [Fact]
        public async Task DecrementStock_ManyParallelRequests_NeverOversells()
        {
            await using var db = new CatalogDbContext(_options);
            Product product = new Product("IntRef-007", "Prod2", 0.65m, DateTimeOffset.UtcNow, 10);
            db.Add(product);
            await db.SaveChangesAsync();
            var id = product.Id;   


            var tasks = new List<Task<StockDecrementResult>>();

            for (var i = 0; i < 20; i++)
            {
                tasks.Add(Task.Run(async () =>
                {
                    await using var db = new CatalogDbContext(_options);
                    var repo = new ProductRepository(db);
                    return await repo.DecrementStockAsync(id, 1, CancellationToken.None);
                }));
            }

            var results = await Task.WhenAll(tasks);

            //Assert.Equal(10, results.Count(r => r == StockDecrementResult.Success));
            //Assert.Equal(10, results.Count(r => r == StockDecrementResult.InsufficientStock));


            //await using var check = new CatalogDbContext(_options);
            //var final = await check.Products.AsNoTracking().SingleAsync(p => p.Id == id);
            //Assert.Equal(0, final.Stock);
            var success = results.Count(r => r == StockDecrementResult.Success);
            var refused = results.Count(r => r == StockDecrementResult.InsufficientStock);

            await using var check = new CatalogDbContext(_options);
            var final = await check.Products.AsNoTracking().SingleAsync(p => p.Id == id);

            _output.WriteLine($"success={success}, refused={refused}, finalStock={final.Stock}");

            Assert.Equal(10, success);
            Assert.Equal(10, refused);
            Assert.Equal(0, final.Stock);
        }





    }
}
