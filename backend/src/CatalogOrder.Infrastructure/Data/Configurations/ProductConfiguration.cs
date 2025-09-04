using CatalogOrder.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace CatalogOrder.Infrastructure.Data.Configurations
{
    public class ProductConfiguration : IEntityTypeConfiguration<Product>
    {
        public void Configure(EntityTypeBuilder<Product> builder)
        {
            builder.ToTable("products");
            
            builder.HasKey(p => p.Id);
            
            builder.Property(p => p.Name)
                .IsRequired()
                .HasMaxLength(100);
            
            builder.Property(p => p.Sku)
                .IsRequired()
                .HasMaxLength(50);
            
            builder.Property(p => p.Price)
                .IsRequired()
                .HasColumnType("decimal(18,2)");
            
            builder.Property(p => p.StockQuantity)
                .IsRequired()
                .HasColumnName("stock_qty");
            
            builder.Property(p => p.IsActive)
                .IsRequired()
                .HasColumnName("is_active");
            
            builder.Property(p => p.CreatedAt)
                .IsRequired()
                .HasColumnName("created_at");
        }
    }
}
