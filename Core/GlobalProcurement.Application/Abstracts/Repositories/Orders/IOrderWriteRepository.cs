using GlobalProcurement.Application.Absrtacts.Repositories;
using GlobalProcurement.Domain.Entities;

namespace GlobalProcurement.Application.Abstracts.Repositories.Orders
{
    public interface IOrderWriteRepository : IWriteRepository<Order>
    {
    }
}