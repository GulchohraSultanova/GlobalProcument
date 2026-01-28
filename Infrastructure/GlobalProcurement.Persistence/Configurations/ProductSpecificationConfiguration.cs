using GlobalProcurement.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace GlobalProcurement.Infrastructure.Persistence.Configurations
{
    public class ProductSpecificationConfiguration : IEntityTypeConfiguration<ProductSpecification>
    {
        public void Configure(EntityTypeBuilder<ProductSpecification> builder)
        {
            builder.HasKey(s => s.Id);

            builder.Property(s => s.Key).IsRequired().HasMaxLength(100);
            builder.Property(s => s.KeyEng).HasMaxLength(100);
            builder.Property(s => s.KeyRu).HasMaxLength(100);

            builder.Property(s => s.Value).IsRequired().HasMaxLength(500);
            builder.Property(s => s.ValueEng).HasMaxLength(500);
            builder.Property(s => s.ValueRu).HasMaxLength(500);

            builder.HasOne(s => s.Product)
                   .WithMany(p => p.Specifications)
                   .HasForeignKey(s => s.ProductId)
                   .OnDelete(DeleteBehavior.Cascade);
        }
    }
}
