using GlobalProcurement.Application.Absrtacts.Repositories;
using GlobalProcurement.Domain.Entities;

namespace GlobalProcurement.Application.Abstracts.Repositories.Orders
{
    public interface IOrderItemWriteRepository : IWriteRepository<OrderItem>
    {
    }
}