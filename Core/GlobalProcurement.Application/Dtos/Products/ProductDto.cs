using GlobalProcurement.Domain.Entities;
using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GlobalProcurement.Application.Dtos.Products
{
    public class ProductDto
    {
        public string Id { get; set; }
        public string Name { get; set; }
        public string NameEng { get; set; }
        public string NameRu { get; set; }
        public string Brand { get; set; }
        public string Model { get; set; }
        public decimal? Price { get; set; }
        public decimal? Discount { get; set; }
        public bool IsPopular { get; set; }
        public bool IsNew { get; set; }
 

        public bool IsGreatOffer { get; set; }
        public string CategoryName { get; set; }
        public string SubCategoryName { get; set; }
        public string CategoryId { get; set; }
        public string SubCategoryId { get; set; }
        public string CardImage { get; set; }


        public List<ProductSpecificationDto> Specifications { get; set; }
        public List<ProductMeasureDto> Measures { get; set; }
        public List<string> Images { get; set; }

    }
}
