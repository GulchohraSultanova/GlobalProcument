// BasketItemWriteRepository.cs
using GlobalProcurement.Application.Absrtacts.Repositories.Baskets;
using GlobalProcurement.Domain.Entities;
using GlobalProcurement.Persistence.Context;
using GlobalProcurement.Application.Abstracts.Repositories.Baskets;

namespace GlobalProcurement.Persistence.Concreters.Repositories.Baskets
{
    public class BasketItemWriteRepository : WriteRepository<BasketItem>, IBasketItemWriteRepository
    {
        public BasketItemWriteRepository(GlobalProcurementDbContext context) : base(context) { }
    }
}
