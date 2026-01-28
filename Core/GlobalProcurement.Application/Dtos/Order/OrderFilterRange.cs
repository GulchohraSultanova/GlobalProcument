using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GlobalProcurement.Application.Dtos.Order
{
    public class OrderFilterRange
    {
        public enum OrderDateFilter
        {
            Last30Days,
            Last6Months,
            Last1Year,
            All
        }
    }
}
