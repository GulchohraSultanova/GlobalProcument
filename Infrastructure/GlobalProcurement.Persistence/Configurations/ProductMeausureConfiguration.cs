using GlobalProcurement.Domain.Entities;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GlobalProcurement.Persistence.Configurations
{
    public class ProductMeausureConfiguration
    {
        public void Configure(EntityTypeBuilder<ProductMeasure> builder)
        {
            builder.HasKey(s => s.Id);

            builder.Property(s => s.Key).IsRequired().HasMaxLength(100);
            builder.Property(s => s.KeyEng).HasMaxLength(100);
            builder.Property(s => s.KeyRu).HasMaxLength(100);

            builder.Property(s => s.Value).IsRequired().HasMaxLength(500);
            builder.Property(s => s.ValueEng).HasMaxLength(500);
            builder.Property(s => s.ValueRu).HasMaxLength(500);

            builder.HasOne(s => s.Product)
                   .WithMany(p => p.ProductMeasures)
                   .HasForeignKey(s => s.ProductId)
                   .OnDelete(DeleteBehavior.Cascade);
        }
    }
}
