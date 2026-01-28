using GlobalProcurement.Application.Abstracts.Repositories.Orders;
using GlobalProcurement.Domain.Entities;
using GlobalProcurement.Persistence.Context;

namespace GlobalProcurement.Persistence.Concreters.Repositories.Orders
{
    public class OrderWriteRepository : WriteRepository<Order>, IOrderWriteRepository
    {
        public OrderWriteRepository(GlobalProcurementDbContext context) : base(context)
        {
        }
    }
}