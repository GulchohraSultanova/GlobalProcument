using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GlobalProcurement.Application.Dtos.Basket
{
    public class UserBasketDto
    {
        public List<BasketItemDto> Items { get; set; } = new();
        public decimal TotalAmount { get; set; }   // Ümumi səbət qiyməti
    }
}
