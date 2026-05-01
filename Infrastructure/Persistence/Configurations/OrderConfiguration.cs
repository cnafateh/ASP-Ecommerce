using Ecommerce.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Ecommerce.Infrastructure.Persistence.Configurations;

public class OrderConfiguration
    : IEntityTypeConfiguration<Order>
{
    public void Configure(EntityTypeBuilder<Order> builder)
    {
        builder.HasKey(o => o.Id);

        builder.Property(o => o.TotalPrice)
               .HasColumnType("decimal(18,2)");

        builder.Property(o => o.Status)
               .HasConversion<int>();

        builder.HasMany(o => o.OrderItems)
               .WithOne(i => i.Order)
               .HasForeignKey(i => i.OrderId);
    }
}
