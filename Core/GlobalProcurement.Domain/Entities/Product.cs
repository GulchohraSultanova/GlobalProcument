using GlobalProcurement.Domain.Entities.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GlobalProcurement.Domain.Entities
{
    public class Product : BaseEntity
    {
        public string Name { get; set; }
        public string NameEng { get; set; }
        public string NameRu { get; set; }
        public string Brand { get; set; }
        public string Model { get; set; }
        public decimal? Price { get; set; }
        public decimal? Discount { get; set; }
        public Guid CategoryId { get; set; }
        public Category? Category { get; set; }
        public bool IsPopular { get; set; }=false;
        public bool IsNew { get; set; }=false ;
        public bool IsGreatOffer { get; set; }=false;

        public string? ProductCardImage { get; set; }
        public List<ProductImage>? ProductImages { get; set; }

        public List<ProductSpecification>? Specifications { get; set; } = new List<ProductSpecification>();
        public List<ProductMeasure>? ProductMeasures { get; set; } = new List<ProductMeasure>();


    }

}
