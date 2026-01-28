using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GlobalProcurement.Application.Dtos.Order
{
    public class ConfirmedOrderItemDto
    {
        public string ProductName { get; set; }
        public string ProductImage { get; set; }

        public string ProductCode { get; set; }
        public int Quantity { get; set; }
        public decimal Price { get; set; }
        public decimal Discount { get; set; }
    }

}
