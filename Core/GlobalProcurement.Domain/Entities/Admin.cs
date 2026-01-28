using Microsoft.AspNetCore.Identity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GlobalProcurement.Domain.Entities
{
    public class Admin:IdentityUser
    {
        public string Name { get; set; }
        public string Surname { get; set; }
        public string? CompanyName { get; set; }
        public Wishlist? Wishlist { get; set; }
        public List<Order> Orders { get; set; }
    }
}
