using GlobalProcurement.Application.Abstracts.Repositories.ProductImages;
using GlobalProcurement.Domain.Entities;
using GlobalProcurement.Persistence.Context;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GlobalProcurement.Persistence.Concreters.Repositories.ProductImages
{
    public class ProductImageReadRepository : ReadRepository<ProductImage>,IProductImageReadRepository
    {
        public ProductImageReadRepository(GlobalProcurementDbContext GlobalProcurementDbContext) : base(GlobalProcurementDbContext)
        {
        }
    }
}
