using System.Collections.Generic;

namespace GlobalProcurement.Application.Dtos.Basket
{
    public class CreateBasketDto
    {
        public string FullName { get; set; }
        public string Email { get; set; }
        public string Phone { get; set; }
        public string PaymentMethod { get; set; }

        public List<CreateBasketItemDto> Items { get; set; }
    }
}
