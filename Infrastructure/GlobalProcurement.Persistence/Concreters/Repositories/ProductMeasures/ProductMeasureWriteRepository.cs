using GlobalProcurement.Application.Absrtacts.Repositories;
using GlobalProcurement.Domain.Entities;
using GlobalProcurement.Persistence.Concreters.Repositories;
using GlobalProcurement.Persistence.Context;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GlobalProcurement.Application.Abstracts.Repositories.ProductMeasures
{
    public class ProductMeasureWriteRepository : WriteRepository<ProductMeasure>,IProductMeasureWriteRepository
    {
        public ProductMeasureWriteRepository(GlobalProcurementDbContext GlobalProcurementDbContext) : base(GlobalProcurementDbContext)
        {
        }
    }
}
