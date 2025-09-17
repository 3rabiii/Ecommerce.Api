using Domain.Entities.OrderEntities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Presistence.Data.Configrations;

public class OrderItemConfigration: IEntityTypeConfiguration<OrderItem>
{
    public void Configure(EntityTypeBuilder<OrderItem> builder)
    {
        builder.Property(o=>o.Price).HasColumnType("decimal(18,3)");
        builder.OwnsOne(o => o.ProductInOrderItem, p => p.WithOwner());
    } 
}