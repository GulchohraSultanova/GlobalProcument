using GlobalProcurement.Application.Absrtacts.Repositories;
using GlobalProcurement.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GlobalProcurement.Application.Abstracts.Repositories.ProductSpecifications
{
    public interface IProductSpecificationsReadRepository:IReadRepository<ProductSpecification>
    {
    }
}
