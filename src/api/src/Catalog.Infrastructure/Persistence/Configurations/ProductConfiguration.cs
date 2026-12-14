using Catalog.Domain.Products;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Catalog.Infrastructure.Persistence.Configurations
{
    internal class ProductConfiguration : IEntityTypeConfiguration<Product>
    {
        public void Configure(EntityTypeBuilder<Product> builder)
        {

            builder.ToTable("Products"); 
            builder.HasIndex(p => p.InternalReference).IsUnique();
            builder.Property(p => p.InternalReference).IsRequired().HasMaxLength(50);
            builder.Property(p => p.Id).UseSequence("ProductIds");
            builder.Property(p =>p.Name).IsRequired().HasMaxLength(200);
            builder.Property(p => p.Price).HasPrecision(18, 2);
            builder.Property(p => p.Description).HasMaxLength(2000);
            builder.ToTable(t => t.HasCheckConstraint("CK_Products_Stock_NonNegative",  "[Stock]>=0"));
            builder.Property(p => p.Version).IsConcurrencyToken();
            

        }
    }
}
