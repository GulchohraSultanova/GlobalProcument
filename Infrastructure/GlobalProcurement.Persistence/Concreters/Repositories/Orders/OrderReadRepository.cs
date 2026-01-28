using GlobalProcurement.Application.Abstracts.Repositories.Orders;
using GlobalProcurement.Domain.Entities;
using GlobalProcurement.Persistence.Context;

namespace GlobalProcurement.Persistence.Concreters.Repositories.Orders
{
    public class OrderReadRepository : ReadRepository<Order>, IOrderReadRepository
    {
        public OrderReadRepository(GlobalProcurementDbContext context) : base(context)
        {
        }
    }
}