using CatalogOrder.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace CatalogOrder.Infrastructure.Data.Configurations
{
    public class OrderItemConfiguration : IEntityTypeConfiguration<OrderItem>
    {
        public void Configure(EntityTypeBuilder<OrderItem> builder)
        {
            builder.ToTable("order_items");
            
            builder.HasKey(oi => oi.Id);
            
            builder.Property(oi => oi.OrderId)
                .IsRequired()
                .HasColumnName("order_id");
            
            builder.Property(oi => oi.ProductId)
                .IsRequired()
                .HasColumnName("product_id");
            
            builder.Property(oi => oi.UnitPrice)
                .IsRequired()
                .HasColumnName("unit_price")
                .HasColumnType("decimal(18,2)");
            
            builder.Property(oi => oi.Quantity)
                .IsRequired();
            
            builder.Property(oi => oi.LineTotal)
                .IsRequired()
                .HasColumnName("line_total")
                .HasColumnType("decimal(18,2)");

            builder.HasOne(oi => oi.Order)
                .WithMany(o => o.Items)
                .HasForeignKey(oi => oi.OrderId)
                .OnDelete(DeleteBehavior.Cascade);

            builder.HasOne(oi => oi.Product)
                .WithMany(p => p.OrderItems)
                .HasForeignKey(oi => oi.ProductId)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }
}
