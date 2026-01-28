using GlobalProcurement.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace GlobalProcurement.Persistence.Configurations
{
    public class OrderConfiguration : IEntityTypeConfiguration<Order>
    {
        public void Configure(EntityTypeBuilder<Order> builder)
        {
            builder.HasKey(o => o.Id);

            builder.Property(o => o.OrderNumber)
                   .IsRequired()
                   .HasMaxLength(50);

            builder.Property(o => o.TotalPrice)
                   .HasColumnType("decimal(18,2)");

            builder.Property(o => o.FullName)
                   .IsRequired()
                   .HasMaxLength(100);

            builder.Property(o => o.Email)
                   .IsRequired()
                   .HasMaxLength(100);

            builder.Property(o => o.Phone)
                   .IsRequired()
                   .HasMaxLength(20);

            builder.Property(o => o.PaymentMethod)
                   .IsRequired()
                   .HasMaxLength(50);

            // Relation: Order → Admin (User)
            builder.HasOne(o => o.User)
                   .WithMany(u => u.Orders)
                   .HasForeignKey(o => o.UserId)
                   .OnDelete(DeleteBehavior.Restrict);

            // Relation: Order → OrderItems
            builder.HasMany(o => o.OrderItems)
                   .WithOne(oi => oi.Order)
                   .HasForeignKey(oi => oi.OrderId);
        }
    }
}
