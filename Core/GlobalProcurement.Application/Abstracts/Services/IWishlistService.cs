using GlobalProcurement.Application.Dtos.Wishlist;
using GlobalProcurement.Application.Dtos.WishlistItem;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GlobalProcurement.Application.Abstracts.Services
{
    public interface IWishlistService
    {
        Task ManageWishlistItemsAsync(string userId, string? productId = null, List<CreateWishlistItemDto>? products = null);
        Task<List<WishlistItemDto>> GetUserWishlistItemsAsync(string userId);
 
    }

}
