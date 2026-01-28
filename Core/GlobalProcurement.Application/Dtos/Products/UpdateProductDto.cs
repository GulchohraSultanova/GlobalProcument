using GlobalProcurement.Domain.Entities;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;
using Microsoft.AspNetCore.Mvc.ModelBinding;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json.Linq;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GlobalProcurement.Application.Dtos.Products
{
    public class UpdateProductDto
    {
      public string Id { get; set; }
        public string? Name { get; set; }
        public string? NameEng { get; set; }
        public string? NameRu { get; set; }
        public string? Brand { get; set; }
        public string? Model { get; set; }
        public decimal? Price { get; set; }
        public decimal? Discount { get; set; }

        public string? CategoryId { get; set; }
        public IFormFile? CardImage { get; set; }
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

        public List<IFormFile>? Images { get; set; }
        public List<string>? DeleteImageNames { get; set; }
        [FromForm(Name = "specificationsJson")]
        public string? SpecificationsJson { get; set; } = "[]";

        [NotMapped]
        [BindNever]
        [ValidateNever]
        public List<ProductSpecificationDto>? Specifications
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
    }
}
