using GlobalProcurement.Application.Abstracts.Repositories.Orders;
using GlobalProcurement.Domain.Entities;
using GlobalProcurement.Persistence.Context;

namespace GlobalProcurement.Persistence.Concreters.Repositories.Orders
{
    public class OrderItemReadRepository : ReadRepository<OrderItem>, IOrderItemReadRepository
    {
        public OrderItemReadRepository(GlobalProcurementDbContext context) : base(context)
        {
        }
    }
}