using GlobalProcurement.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace GlobalProcurement.Persistence.Configurations
{
    public class BasketConfiguration : IEntityTypeConfiguration<Basket>
    {
        public void Configure(EntityTypeBuilder<Basket> builder)
        {
            builder.HasKey(b => b.Id);

            builder.Property(b => b.UserId)
                   .IsRequired();

            builder.Property(b => b.FullName)
                   .HasMaxLength(100);

            builder.Property(b => b.Email)
                   .HasMaxLength(100);

            builder.Property(b => b.Phone)
                   .HasMaxLength(20);

            builder.Property(b => b.PaymentMethod)
                   .HasMaxLength(50);

            builder.HasOne(b => b.User)
                   .WithMany() 
                   .HasForeignKey(b => b.UserId)
                   .OnDelete(DeleteBehavior.NoAction);

            builder.HasMany(b => b.Items)
                   .WithOne(i => i.Basket)
                   .HasForeignKey(i => i.BasketId)
                   .OnDelete(DeleteBehavior.Cascade);
        }
    }
}
