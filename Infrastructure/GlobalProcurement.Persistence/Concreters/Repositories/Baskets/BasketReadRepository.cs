// BasketReadRepository.cs
using GlobalProcurement.Application.Absrtacts.Repositories.Baskets;
using GlobalProcurement.Domain.Entities;
using GlobalProcurement.Persistence.Context;


namespace GlobalProcurement.Persistence.Concreters.Repositories.Baskets
{
    public class BasketReadRepository : ReadRepository<Basket>, IBasketReadRepository
    {
        public BasketReadRepository(GlobalProcurementDbContext context) : base(context) { }
    }
}
