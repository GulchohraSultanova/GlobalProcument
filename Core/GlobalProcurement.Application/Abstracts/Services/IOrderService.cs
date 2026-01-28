using GlobalProcurement.Application.Dtos.Basket;
using GlobalProcurement.Application.Dtos.Order;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static GlobalProcurement.Application.Dtos.Order.OrderFilterRange;

namespace GlobalProcurement.Application.Abstracts.Services
{
    public interface IOrderService
    {
        Task CreateOrderFromBasketAsync(string userId, BasketCheckoutDto dto);
        Task<List<ConfirmedOrderDto>> GetFilteredOrdersAsync(string userId, OrderDateFilter filter);
        Task<List<ConfirmedOrderDto>> GetAllConfirmedOrdersAsync();
    }
}
