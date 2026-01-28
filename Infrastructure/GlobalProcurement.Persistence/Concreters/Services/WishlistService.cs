using AutoMapper;

using GlobalProcurement.Application.Abstracts.Repositories.Wishlists;
using GlobalProcurement.Application.Abstracts.Services;
using GlobalProcurement.Application.Dtos.Wishlist;
using GlobalProcurement.Application.Dtos.WishlistItem;
using GlobalProcurement.Application.GlobalAppException;
using GlobalProcurement.Domain.Entities;
using Microsoft.EntityFrameworkCore;

public class WishlistService : IWishlistService
{
    private readonly IWishlistReadRepository _wishlistReadRepo;
    private readonly IWishlistWriteRepository _wishlistWriteRepo;
    private readonly IWishlistItemWriteRepository _wishlistItemWriteRepo;
    private readonly IMapper _mapper;


    public WishlistService(
        IWishlistReadRepository wishlistReadRepo,
        IWishlistWriteRepository wishlistWriteRepo,
        IMapper mapper,
        IWishlistItemWriteRepository wishlistItemWriteRepo)
    {
        _wishlistReadRepo = wishlistReadRepo;
        _wishlistWriteRepo = wishlistWriteRepo;
        _mapper = mapper;
        _wishlistItemWriteRepo = wishlistItemWriteRepo;
    }

    // 1. CREATE


    // 2. GET USER WISHLIST ITEMS
    public async Task<List<WishlistItemDto>> GetUserWishlistItemsAsync(string userId)
    {
        var wishlist = await _wishlistReadRepo.GetAsync(
            w => w.UserId == userId,
            q => q.Include(x => x.Items)
                  .ThenInclude(i => i.Product).ThenInclude(i=>i.ProductMeasures).Include(x => x.Items).ThenInclude(i=>i.Product).ThenInclude(i => i.ProductImages).Include(x => x.Items).ThenInclude(i => i.Product).ThenInclude(i => i.Specifications)
        );

        if (wishlist == null) return new();

        return _mapper.Map<List<WishlistItemDto>>(wishlist.Items);
    }

    public async Task ManageWishlistItemsAsync(string userId, string? productId = null, List<CreateWishlistItemDto>? products = null)
    {
        var wishlist = await _wishlistReadRepo.GetAsync(
            w => w.UserId == userId,
            q => q.Include(w => w.Items)
        );

        // Əgər mövcud deyilsə, yarat
        if (wishlist == null)
        {
            wishlist = new Wishlist
            {
                Id = Guid.NewGuid(),
                UserId = userId,
                Items = new List<WishlistItem>()
            };

            await _wishlistWriteRepo.AddAsync(wishlist);
            await _wishlistWriteRepo.CommitAsync(); // Tracking üçün
        }

        // 1️⃣ Tək item gəlirsə: toggle
        if (!string.IsNullOrWhiteSpace(productId))
        {
            if (!Guid.TryParse(productId, out var pid))
                throw new GlobalAppException("Product ID düzgün formatda deyil.");

            var existing = wishlist.Items.FirstOrDefault(i => i.ProductId == pid);
            if (existing != null)
            {
                await _wishlistItemWriteRepo.HardDeleteAsync(existing);
            }
            else
            {
                var newItem = new WishlistItem
                {
                    Id = Guid.NewGuid(),
                    ProductId = pid,
                    WishlistId = wishlist.Id
                };
                await _wishlistItemWriteRepo.AddAsync(newItem);
            }
        }

        // 2️⃣ Çoxlu item gəlirsə: merge
        if (products is { Count: > 0 })
        {
            var existingProductIds = wishlist.Items.Select(i => i.ProductId).ToHashSet();

            foreach (var product in products)
            {
                if (Guid.TryParse(product.ProductId, out var parsedId)
                    && !existingProductIds.Contains(parsedId))
                {
                    var newItem = new WishlistItem
                    {
                        Id = Guid.NewGuid(),
                        ProductId = parsedId,
                        WishlistId = wishlist.Id
                    };

                    await _wishlistItemWriteRepo.AddAsync(newItem);
                }
            }
        }

        await _wishlistWriteRepo.CommitAsync();
    }


}
