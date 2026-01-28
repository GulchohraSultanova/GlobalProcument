using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ModelBinding;
using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;

namespace GlobalProcurement.Application.Dtos.Products
{
    public class CreateProductDto
    {
        public string Name { get; set; }
        public string NameEng { get; set; }
        public string NameRu { get; set; }
        public string Brand { get; set; }
        public string Model { get; set; }
        public decimal? Price { get; set; }
        public decimal? Discount { get; set; }
        public string CategoryId { get; set; }
        public string IsPopular { get; set; }
        public string IsNew { get; set; }
        public string IsGreatOffer { get; set; }
        public IFormFile CardImage { get; set; }

        public List<IFormFile>? Images { get; set; }

        // JSON olaraq gələcək
        [FromForm(Name = "specificationsJson")]
        public string? SpecificationsJson { get; set; } = "[]";

        [NotMapped]
        [BindNever]
        [ValidateNever]
        public List<ProductSpecificationDto> Specifications
        {
            get
            {
                try
                {
                    var token = JToken.Parse(SpecificationsJson);
                    if (token.Type == JTokenType.Array)
                        return token.ToObject<List<ProductSpecificationDto>>();
                    if (token.Type == JTokenType.Object)
                        return new List<ProductSpecificationDto> { token.ToObject<ProductSpecificationDto>() };
                }
                catch
                {
                    // JSON parse alınmazsa boş siyahı
                }
                return new List<ProductSpecificationDto>();
            }
        }
        [FromForm(Name = "meausuresJson")]
        public string? MeeasuresJson { get; set; } = "[]";

        [NotMapped]
        [BindNever]
        [ValidateNever]
        public List<ProductMeasureDto>? Measures
        {
            get
            {
                try
                {
                    var token = JToken.Parse(MeeasuresJson);
                    if (token.Type == JTokenType.Array)
                        return token.ToObject<List<ProductMeasureDto>>();
                    if (token.Type == JTokenType.Object)
                        return new List<ProductMeasureDto> { token.ToObject<ProductMeasureDto>() };
                }
                catch
                {
                    // JSON parse alınmazsa boş siyahı
                }
                return new List<ProductMeasureDto>();
            }
        }
    }
}
