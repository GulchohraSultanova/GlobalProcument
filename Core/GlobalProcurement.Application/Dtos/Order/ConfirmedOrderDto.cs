using GlobalProcurement.Application.Dtos.User;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GlobalProcurement.Application.Dtos.Order
{
    public class ConfirmedOrderDto
    {
        public string OrderNumber { get; set; }
        public string CreatedDate { get; set; }
        public int ProductCount { get; set; }
        public decimal TotalAmount { get; set; }
        public decimal TotalDiscount { get; set; }
        public  GetUserDto GetUser { get; set; }


        public List<ConfirmedOrderItemDto> Products { get; set; }
    }

}
