using GlobalProcurement.Application.Absrtacts.Repositories;
using GlobalProcurement.Domain.Entities;
using GlobalProcurement.Persistence.Concreters.Repositories;
using GlobalProcurement.Persistence.Context;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GlobalProcurement.Application.Abstracts.Repositories.Wishlists
{
    public class WishlistItemWriteRepository : WriteRepository<WishlistItem>, IWishlistItemWriteRepository
    {
        public WishlistItemWriteRepository(GlobalProcurementDbContext GlobalProcurementDbContext) : base(GlobalProcurementDbContext)
        {
        }
    }
}
