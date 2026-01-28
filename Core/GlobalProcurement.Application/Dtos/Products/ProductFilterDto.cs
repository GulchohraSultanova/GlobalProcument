using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GlobalProcurement.Application.Dtos.Products
{
    public class ProductFilterDto
    {
        public List<string>? Brands { get; set; }
        public List<string>? Models { get; set; }
        public decimal? MinPrice { get; set; }
        public decimal? MaxPrice { get; set; }
        public List<string>? Categories { get; set; }
        public List<string>? Weights { get; set; } // ölçü dəyəri kimi məsələn "3.5 kg"
        public List<string>? Voltages { get; set; }
        public List<string>? Volumes { get; set; }
        public List<string>? Lengths { get; set; }
        public string? SearchQuery { get; set; }
        public string? OrderBy { get; set; }
    }

}
