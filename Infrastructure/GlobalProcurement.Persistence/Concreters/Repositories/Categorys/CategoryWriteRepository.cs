using GlobalProcurement.Persistence.Concreters.Repositories;
using GlobalProcurement.Application.Absrtacts.Repositories.Categorys;
using GlobalProcurement.Domain.Entities;
using GlobalProcurement.Persistence.Context;


namespace GlobalProcurement.Presentation.Concreters.Repositories.Categorys
{
    public class CategoryWriteRepository : WriteRepository<Category>, ICategoryWriteRepository
    {
        public CategoryWriteRepository(GlobalProcurementDbContext GlobalProcurementDbContext) : base(GlobalProcurementDbContext)
        {
        }
    }
}