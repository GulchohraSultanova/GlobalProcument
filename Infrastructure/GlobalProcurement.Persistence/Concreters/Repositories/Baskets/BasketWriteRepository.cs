// BasketWriteRepository.cs
using GlobalProcurement.Application.Absrtacts.Repositories.Baskets;
using GlobalProcurement.Domain.Entities;
using GlobalProcurement.Persistence.Context;

using GlobalProcurement.Application.Abstracts.Repositories.Baskets;

namespace GlobalProcurement.Persistence.Concreters.Repositories.Baskets
{
    public class BasketWriteRepository : WriteRepository<Basket>, IBasketWriteRepository
    {
        public BasketWriteRepository(GlobalProcurementDbContext context) : base(context) { }
    }
}
