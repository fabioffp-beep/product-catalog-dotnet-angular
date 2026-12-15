using Catalog.Application.Services;
using Catalog.Application.Interfaces;
using Catalog.Domain.Products;
using Catalog.Infrastructure.Persistence;
using Catalog.Infrastructure.Persistence.Repositories;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using System;


namespace Catalog.Infrastructure
{
    public static class DependencyInjection
    {
        public static IServiceCollection AddInfrasctructure(this IServiceCollection services, string connectionString)
        {

            services.AddDbContext<CatalogDbContext>(options => options.UseSqlServer(connectionString));
            services.AddScoped<IProductRepository, ProductRepository>();

            return services;
        }
        public static IServiceCollection AddApplication(this IServiceCollection services)
        {
            services.AddScoped<IProductService, ProductService>();
            services.AddSingleton(TimeProvider.System);

            return services;
        }

        public static async Task InitialiseDatabaseAsync(this IServiceProvider services)
        {
            using (var scope = services.CreateScope())
            {
                var db = scope.ServiceProvider.GetRequiredService<CatalogDbContext>();
                await db.Database.MigrateAsync();

                await SeedDatabase(db);
            }
        }


        private static async Task SeedDatabase(CatalogDbContext dbContext)
        {
            var set = dbContext.Set<Product>();
            List<Product> pList = new List<Product>();
            if (!await set.AnyAsync())
            {
                var createdAt = DateTimeOffset.UtcNow;
                pList.Add(new Product("LNS-001", "Lens Cleaning Kit", 12.50m, t(1, 12, 9, 15), 127));
                pList.Add(new Product("LNS-002", "Lens Wipes (50 pack)", 8.95m, t(1, 19, 14, 40), 300));
                pList.Add(new Product("LNS-003", "Lens Cleaning Spray (50ml)", 5.74m, t(2, 3, 11, 5), 50));
                pList.Add(new Product("FRM-001", "Plastic Frame", 65.50m, t(2, 17, 10, 30), 31));
                pList.Add(new Product("FRM-002", "Plastic Frame (Kids)", 51.03m, t(3, 2, 16, 20), 40));
                pList.Add(new Product("FRM-003", "Steel Frame", 107.78m, t(3, 24, 8, 50), 53));
                pList.Add(new Product("FRM-004", "Steel Frame (Kids)", 85.52m, t(4, 8, 13, 10), 45));
                pList.Add(new Product("FRM-005", "Titanium Frame", 209.42m, t(5, 5, 15, 45), 30));
                pList.Add(new Product("FRM-006", "Titanium Frame (Kids)", 160.34m, t(5, 21, 12, 0), 12));
                pList.Add(new Product("CNT-001L", "Contact Lenses Monthly Pack (Left)", 102.50m, t(6, 9, 9, 30), 0));
                pList.Add(new Product("CNT-001R", "Contact Lenses Monthly Pack (Right)", 102.50m, t(6, 9, 9, 35), 0));

                set.AddRange(pList);
                await dbContext.SaveChangesAsync();
            }
        }

        private static DateTimeOffset t(int month, int day, int hour, int minute)
        {
            return new DateTimeOffset(2026, month, day, hour, minute, 0, TimeSpan.Zero);
        }

    }
}
