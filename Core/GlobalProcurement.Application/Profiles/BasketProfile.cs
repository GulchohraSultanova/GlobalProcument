using AutoMapper;
using GlobalProcurement.Application.Dtos.Basket;
using GlobalProcurement.Domain.Entities;

namespace GlobalProcurement.Application.Profiles
{
    public class BasketProfile : Profile
    {
        public BasketProfile()
        {
            CreateMap<Basket, BasketDto>();
            CreateMap<BasketItem, BasketItemDto>()
                .ForMember(dest => dest.ProductName, opt => opt.MapFrom(src => src.Product.Name))
                .ForMember(dest => dest.Price, opt => opt.MapFrom(src => src.Product.Price))
                .ForMember(dest => dest.Discount, opt => opt.MapFrom(src => src.Product.Discount));

            CreateMap<CreateBasketItemDto, BasketItem>()
                .ForMember(dest => dest.ProductId, opt => opt.MapFrom(src => Guid.Parse(src.ProductId)));

            
        }
    }
}
