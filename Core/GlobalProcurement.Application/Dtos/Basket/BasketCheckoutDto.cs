using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GlobalProcurement.Application.Dtos.Basket
{
    public class BasketCheckoutDto
    {
      // Login olunmuş istifadəçi üçün
        public string FullName { get; set; }         // Ad Soyad
        public string Email { get; set; }            // Email
        public string Phone { get; set; }            // Telefon
        public string PaymentMethod { get; set; }    // Ödəmə üsulu (Nəğd, Kart və s.)

        public List<BasketItemDto> Items { get; set; } 
    }
}