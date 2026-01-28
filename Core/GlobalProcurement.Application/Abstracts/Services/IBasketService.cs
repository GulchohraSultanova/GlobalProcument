using GlobalProcurement.Application.Dtos.Basket;
using System.Threading.Tasks;

namespace GlobalProcurement.Application.Abstracts.Services
{
    public interface IBasketService
    {
        Task AddOrUpdateBasketItemsAsync(string userId, List<CreateBasketItemDto> itemsToAdd);
        Task RemoveBasketItemAsync(string userId, string productId);
        Task<UserBasketDto> GetUserBasketAsync(string userId);
        Task CheckoutAsync(string userId, BasketCheckoutDto checkoutInfo);
        Task SetBasketItemQuantityAsync(string userId, string productId, int deltaQuantity);
    }
}
