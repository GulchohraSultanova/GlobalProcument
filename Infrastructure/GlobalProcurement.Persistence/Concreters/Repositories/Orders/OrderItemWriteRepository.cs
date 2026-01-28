using GlobalProcurement.Application.Abstracts.Repositories.Orders;
using GlobalProcurement.Domain.Entities;
using GlobalProcurement.Persistence.Context;

namespace GlobalProcurement.Persistence.Concreters.Repositories.Orders
{
    public class OrderItemWriteRepository : WriteRepository<OrderItem>, IOrderItemWriteRepository
    {
        public OrderItemWriteRepository(GlobalProcurementDbContext context) : base(context)
        {
        }
    }
}