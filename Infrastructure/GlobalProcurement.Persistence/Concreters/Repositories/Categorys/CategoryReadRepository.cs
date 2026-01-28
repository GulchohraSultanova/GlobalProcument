
using GlobalProcurement.Application.Absrtacts.Repositories.Categorys;
using GlobalProcurement.Domain.Entities;
using GlobalProcurement.Persistence.Concreters.Repositories;
using GlobalProcurement.Persistence.Context;



namespace GlobalProcurement.Presentation.Concreters.Repositories.Categorys
{
    public class CategoryReadRepository : ReadRepository<Category>, ICategoryReadRepository
    {
        public CategoryReadRepository(GlobalProcurementDbContext GlobalProcurementDbContext) : base(GlobalProcurementDbContext)
        {
        }
    }
}