using GlobalProcurement.Application.Abstracts.Repositories.Products;
using GlobalProcurement.Domain.Entities;
using GlobalProcurement.Persistence.Concreters.Repositories;
using GlobalProcurement.Persistence.Context;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GlobalProcurement.Presentation.Concreters.Repositories.Products
{
    public class ProductReadRepository : ReadRepository<Product>, IProductReadRepository
    {
        public ProductReadRepository(GlobalProcurementDbContext GlobalProcurementDbContext) : base(GlobalProcurementDbContext)
        {
        }
    }
}
