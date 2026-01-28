// BasketItemReadRepository.cs
using GlobalProcurement.Application.Absrtacts.Repositories.Baskets;
using GlobalProcurement.Domain.Entities;
using GlobalProcurement.Persistence.Context;
using GlobalProcurement.Application.Abstracts.Repositories.Baskets;

namespace GlobalProcurement.Persistence.Concreters.Repositories.Baskets
{
    public class BasketItemReadRepository : ReadRepository<BasketItem>, IBasketItemReadRepository
    {
        public BasketItemReadRepository(GlobalProcurementDbContext context) : base(context) { }
    }
}
