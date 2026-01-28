using GlobalProcurement.Application.Dtos.Products;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GlobalProcurement.Application.Dtos.WishlistItem
{
    public class WishlistItemDto
    {
        public string WishlistId { get; set; }
        public ProductDto ProductDto { get; set; }
    }
}
