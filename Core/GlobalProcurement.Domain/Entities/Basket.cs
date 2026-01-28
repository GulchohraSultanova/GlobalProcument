using GlobalProcurement.Domain.Entities.Common;
using System;
using System.Collections.Generic;

namespace GlobalProcurement.Domain.Entities
{
    public class Basket : BaseEntity
    {
        public string UserId { get; set; }  // Authenticated user üçün
        public string? FullName { get; set; }
        public string? Email { get; set; }
        public string? Phone { get; set; }
        public string? PaymentMethod { get; set; }
        public Admin? User {  get; set; }

        public List<BasketItem>? Items { get; set; } = new();
    }
}
