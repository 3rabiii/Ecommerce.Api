using Domain.Entities.OrderEntities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Presistence.Data.Configrations;

public class OrderConfigration:IEntityTypeConfiguration<Order>
{
    public void Configure(EntityTypeBuilder<Order> builder)
    {
        builder.Property(o=>o.SubTotal).HasColumnType("decimal(18,3)");
        builder.HasMany(o => o.OrderItems).WithOne();
        builder.HasOne(o => o.DeliveryMethod).WithMany().OnDelete(DeleteBehavior.SetNull);
        builder.OwnsOne(o => o.Address, a => a.WithOwner());
        builder.Property(o => o.OrderPaymentStatus)
            .HasConversion(o => o.ToString(), o => Enum.Parse<OrderPaymentStatus>(o));
    }
}