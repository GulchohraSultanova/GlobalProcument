using GlobalProcurement.Domain.Entities.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GlobalProcurement.Domain.Entities
{
    public class Wishlist:BaseEntity
    {

        public string UserId { get; set; }
        public Admin? User {  get; set; }

        public List<WishlistItem> Items { get; set; } = new List<WishlistItem>();
    }

}
