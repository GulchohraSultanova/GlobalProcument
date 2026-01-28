using System.Collections.Generic;

namespace GlobalProcurement.Application.Dtos.Basket
{
    public class BasketDto
    {
        public string Id { get; set; }
        public string UserId { get; set; }
        public string FullName { get; set; }
        public string Email { get; set; }
        public string Phone { get; set; }
        public string PaymentMethod { get; set; }

        public List<BasketItemDto> Items { get; set; } = new();
    }
}
