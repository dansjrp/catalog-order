using CatalogOrder.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace CatalogOrder.Infrastructure.Data.Configurations
{
    public class CustomerConfiguration : IEntityTypeConfiguration<Customer>
    {
        public void Configure(EntityTypeBuilder<Customer> builder)
        {
            builder.ToTable("customers");
            
            builder.HasKey(c => c.Id);
            
            builder.Property(c => c.Name)
                .IsRequired()
                .HasMaxLength(100);
            
            builder.Property(c => c.Email)
                .IsRequired()
                .HasMaxLength(100);
            
            builder.Property(c => c.Document)
                .IsRequired()
                .HasMaxLength(20);
            
            builder.Property(c => c.CreatedAt)
                .IsRequired()
                .HasColumnName("created_at");
        }
    }
}
