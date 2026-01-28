using AutoMapper;
using GlobalProcurement.Application.Dtos.Wishlist;
using GlobalProcurement.Application.Dtos.WishlistItem;
using GlobalProcurement.Application.Dtos.Products;
using GlobalProcurement.Domain.Entities;

namespace GlobalProcurement.Application.Profiles
{
    public class WishlistProfile : Profile
    {
        public WishlistProfile()
        {
            // Wishlist yaradılması
            CreateMap<CreateWishListDto, Wishlist>()
                .ForMember(dest => dest.Items, opt => opt.Ignore()); // Items sonradan əlavə ediləcək

            // WishlistItem yaradılması
            CreateMap<CreateWishlistItemDto, WishlistItem>()
                .ForMember(dest => dest.ProductId, opt => opt.MapFrom(src => Guid.Parse(src.ProductId)));

            // WishlistItem'dən DTO-ya (Product daxildir)
            CreateMap<WishlistItem, WishlistItemDto>()
                .ForMember(dest => dest.ProductDto, opt => opt.MapFrom(src => src.Product));

            // Wishlist-dən DTO-ya
            CreateMap<Wishlist, WishListDto>()
                .ForMember(dest => dest.WishlistItem, opt => opt.MapFrom(src => src.Items));
        }
    }
}
