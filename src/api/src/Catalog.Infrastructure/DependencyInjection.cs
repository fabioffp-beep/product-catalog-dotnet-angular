using Catalog.Infrastructure.Persistence;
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

            return services;

        }

        public static async Task InitialiseDatabaseAsync(this IServiceProvider services)
        {
            using (var scope = services.CreateScope())
            {
                var db = scope.ServiceProvider.GetRequiredService<CatalogDbContext>();
                await db.Database.MigrateAsync();
            }
        }

    }
}
