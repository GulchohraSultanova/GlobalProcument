using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GlobalProcurement.Application.Dtos.Products
{
    public class ProductSpecificationDto
    {
        public string Key { get; set; }
        public string KeyEng { get; set; }
        public string KeyRu { get; set; }

        public string Value { get; set; }
        public string ValueEng { get; set; }
        public string ValueRu { get; set; }
    }
}
