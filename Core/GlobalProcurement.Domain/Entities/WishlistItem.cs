using GlobalProcurement.Domain.Entities.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GlobalProcurement.Domain.Entities
{
    public class WishlistItem:BaseEntity
    {
   
        public Guid WishlistId { get; set; }
        public Guid ProductId { get; set; }

        public Wishlist Wishlist { get; set; }
        public Product Product { get; set; }
    }
}
