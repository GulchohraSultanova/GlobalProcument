using GlobalProcurement.Domain.Entities.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GlobalProcurement.Domain.Entities
{
    public class ProductMeasure:BaseEntity
    {
        public string Key { get; set; }
        public string KeyEng { get; set; }
        public string KeyRu { get; set; }

        public string ValueEng { get; set; }
        public string Value { get; set; }

        public string ValueRu { get; set; }



        public Guid ProductId { get; set; }


        public Product Product { get; set; }
    }
}
