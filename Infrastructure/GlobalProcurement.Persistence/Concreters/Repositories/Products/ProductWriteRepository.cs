using GlobalProcurement.Persistence.Concreters.Repositories;
using GlobalProcurement.Application.Abstracts.Repositories.Products;

using GlobalProcurement.Persistence.Context;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using GlobalProcurement.Domain.Entities;


namespace GlobalProcurement.Presentation.Concreters.Repositories.Products
{
    public class ProductWriteRepository : WriteRepository<Product>, IProductWriteRepository
    {
        public ProductWriteRepository(GlobalProcurementDbContext GlobalProcurementDbContext) : base(GlobalProcurementDbContext)
        {
        }
    }
}
