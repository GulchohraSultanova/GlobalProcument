using AutoMapper;
using GlobalProcurement.Application.Dtos.Products;
using GlobalProcurement.Domain.Entities;


    public class ProductProfile : Profile
    {
        public ProductProfile()
        {
            CreateMap<Product, ProductDto>()
                .ForMember(dest => dest.SubCategoryId, opt =>
                    opt.MapFrom(src => src.Category != null ? src.Category.Id.ToString() : null))

                .ForMember(dest => dest.SubCategoryName, opt =>
                    opt.MapFrom(src => src.Category != null ? src.Category.Name : null))

                .ForMember(dest => dest.CategoryId, opt =>
                    opt.MapFrom(src => src.Category != null && src.Category.ParentCategory != null
                        ? src.Category.ParentCategory.Id.ToString()
                        : null))

                .ForMember(dest => dest.CategoryName, opt =>
                    opt.MapFrom(src => src.Category != null && src.Category.ParentCategory != null
                        ? src.Category.ParentCategory.Name
                        : null))

                .ForMember(dest => dest.Images, opt =>
                    opt.MapFrom(src => src.ProductImages != null
                        ? src.ProductImages.Select(i => i.Name).ToList()
                        : new List<string>()))

                .ForMember(dest => dest.CardImage, opt => opt.MapFrom(src => src.ProductCardImage))

                .ForMember(dest => dest.Specifications, opt =>
                    opt.MapFrom(src => src.Specifications ?? new List<ProductSpecification>()))

                .ForMember(dest => dest.Measures, opt =>
                    opt.MapFrom(src => src.ProductMeasures ?? new List<ProductMeasure>()));

            CreateMap<ProductSpecificationDto, ProductSpecification>().ReverseMap();
            CreateMap<ProductMeasureDto, ProductMeasure>().ReverseMap();

            CreateMap<CreateProductDto, Product>()
                .ForMember(dest => dest.ProductImages, opt => opt.Ignore())
                .ForMember(dest => dest.ProductCardImage, opt => opt.Ignore());

            CreateMap<UpdateProductDto, Product>()
                .ForMember(dest => dest.ProductImages, opt => opt.Ignore())
                .ForMember(dest => dest.ProductCardImage, opt => opt.Ignore());
        }
    }


