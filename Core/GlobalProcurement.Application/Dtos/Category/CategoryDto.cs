

using GlobalProcurement.Application.Dtos.Products;
using GlobalProcurement.Domain.Entities;

namespace GlobalProcurement.Application.Dtos.Categorys
{
    public class CategoryDto
    {
        public string Id { get; set; }
        public string Name { get; set; }
        public string NameEng { get; set; }
        public string NameRu { get; set; }

        public string? CategoryImage { get; set; }
        public List<ProductDto>? Products { get; set; }
        // Child categories
        public List<CategoryDto>? SubCategories { get; set; }


    }
}