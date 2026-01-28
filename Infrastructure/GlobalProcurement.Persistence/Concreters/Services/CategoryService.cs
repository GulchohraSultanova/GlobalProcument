using AutoMapper;
using GlobalProcurement.Application.Absrtacts.Repositories.Categorys;
using GlobalProcurement.Application.Absrtacts.Services;
using GlobalProcurement.Application.Abstracts.Repositories.Baskets;
using GlobalProcurement.Application.Abstracts.Repositories.Products;
using GlobalProcurement.Application.Abstracts.Repositories.Wishlists;
using GlobalProcurement.Application.Abstracts.Services;
using GlobalProcurement.Application.Dtos.Categorys;
using GlobalProcurement.Application.GlobalAppException;
using GlobalProcurement.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GlobalProcurement.Persistence.Concreters.Services
{
    public class CategoryService : ICategoryService
    {
        private readonly ICategoryReadRepository _categoryReadRepo;
        private readonly ICategoryWriteRepository _categoryWriteRepo;
        private readonly IFileService _fileService;
        private readonly IMapper _mapper;
        private readonly IProductReadRepository _productReadRepo;
        private readonly IProductWriteRepository _productWriteRepo;
        private readonly IBasketItemReadRepository _basketItemReadRepo;
        private readonly IBasketItemWriteRepository _basketItemWriteRepo;
        private readonly IWishlistItemReadRepository _wishlistItemReadRepo;
        private readonly IWishlistItemWriteRepository _wishlistItemWriteRepo;


        public CategoryService(
            ICategoryReadRepository categoryReadRepo,
            ICategoryWriteRepository categoryWriteRepo,
            IFileService fileService,
            IMapper mapper,
            IProductReadRepository productReadRepo,
            IProductWriteRepository productWriteRepo,
            IBasketItemReadRepository basketItemReadRepo,
            IBasketItemWriteRepository basketItemWriteRepo,
            IWishlistItemReadRepository wishlistItemReadRepo,
            IWishlistItemWriteRepository wishlistItemWriteRepo)
        {
            _categoryReadRepo = categoryReadRepo;
            _categoryWriteRepo = categoryWriteRepo;
            _fileService = fileService;
            _mapper = mapper;
            _productReadRepo = productReadRepo;
            _productWriteRepo = productWriteRepo;
            _basketItemReadRepo = basketItemReadRepo;
            _basketItemWriteRepo = basketItemWriteRepo;
            _wishlistItemReadRepo = wishlistItemReadRepo;
            _wishlistItemWriteRepo = wishlistItemWriteRepo;
        }

        public async Task<CategoryDto> AddCategoryAsync(CreateCategoryDto dto)
        {
            var category = _mapper.Map<Category>(dto);
            if (dto.CategoryImage != null)
                category.CategoryImage = await _fileService.UploadFile(dto.CategoryImage, "category_images");

            await _categoryWriteRepo.AddAsync(category);
            await _categoryWriteRepo.CommitAsync();

            return _mapper.Map<CategoryDto>(category);
        }

        public async Task<CategoryDto?> GetCategoryAsync(string id)
        {
            if (!Guid.TryParse(id, out var gid))
                throw new GlobalAppException("Yanlış Category ID!");

            var cat = await _categoryReadRepo.GetAsync(
                c => !c.IsDeleted && c.Id == gid,
                q => q.Include(c => c.Products.Where(t => !t.IsDeleted))                      // ana kategorinin ürünleri
        .Include(c => c.SubCategories.Where(t => !t.IsDeleted))                 // alt kategoriler
            .ThenInclude(sc => sc.Products.Where(p => !p.IsDeleted))
            );
            if (cat == null) return null;

            // if this is a sub-category, clear its SubCategories list
            if (cat.ParentCategoryId != null)
                cat.SubCategories = null;


            return _mapper.Map<CategoryDto>(cat);
        }

        public async Task<List<CategoryDto>> GetAllCategorysAsync()
        {
            var roots = await _categoryReadRepo.GetAllAsync(
                c => !c.IsDeleted && c.ParentCategoryId == null,
                q => q.Include(c => c.Products.Where(t => !t.IsDeleted))                      // ana kategorinin ürünleri
        .Include(c => c.SubCategories.Where(t => !t.IsDeleted))                 // alt kategoriler
            .ThenInclude(sc => sc.Products.Where(p => !p.IsDeleted))
            );
      
            return _mapper.Map<List<CategoryDto>>(roots);
        }

        public async Task<CategoryDto> UpdateCategoryAsync(UpdateCategoryDto dto)
        {
            if (string.IsNullOrWhiteSpace(dto.Id) || !Guid.TryParse(dto.Id, out var cid))
                throw new GlobalAppException("Yanlış Category ID!");

            var category = await _categoryReadRepo.GetByIdAsync(dto.Id)
                ?? throw new GlobalAppException("Category tapılmadı!");

            _mapper.Map(dto, category);

            if (dto.CategoryImage != null)
            {
                if (!string.IsNullOrEmpty(category.CategoryImage))
                    await _fileService.DeleteFile("category_images", category.CategoryImage);

                category.CategoryImage = await _fileService.UploadFile(dto.CategoryImage, "category_images");
            }

            await _categoryWriteRepo.UpdateAsync(category);
            await _categoryWriteRepo.CommitAsync();

            return _mapper.Map<CategoryDto>(category);
        }
        public async Task DeleteCategoryAsync(string categoryId)
        {
            if (!Guid.TryParse(categoryId, out var cid))
                throw new GlobalAppException("Yanlış Category ID!");

            var category = await _categoryReadRepo.GetByIdAsync(categoryId)
                         ?? throw new GlobalAppException("Category tapılmadı!");

            if (!string.IsNullOrEmpty(category.CategoryImage))
                await _fileService.DeleteFile("category_images", category.CategoryImage);

            category.IsDeleted = true;
            await _categoryWriteRepo.UpdateAsync(category);

            // 🔽 Alt kateqoriyaları da sil
            var subCategories = await _categoryReadRepo.GetAllAsync(x => x.ParentCategoryId == cid && !x.IsDeleted);
            foreach (var sub in subCategories)
            {
                sub.IsDeleted = true;
                await _categoryWriteRepo.UpdateAsync(sub);

                // 🔄 Alt kateqoriyalara aid məhsulları da sil
                var subProducts = await _productReadRepo.GetAllAsync(p => p.CategoryId == sub.Id && !p.IsDeleted);
                foreach (var product in subProducts)
                {
                    product.IsDeleted = true;

                    var basketItems = await _basketItemReadRepo.GetAllAsync(x => x.ProductId == product.Id);
                    foreach (var item in basketItems)
                        await _basketItemWriteRepo.HardDeleteAsync(item);

                    var wishItems = await _wishlistItemReadRepo.GetAllAsync(x => x.ProductId == product.Id);
                    foreach (var item in wishItems)
                        await _wishlistItemWriteRepo.HardDeleteAsync(item);

                    await _productWriteRepo.UpdateAsync(product);
                }
            }

            // 🔼 Əsas kateqoriyaya aid məhsulları tap və sil
            var products = await _productReadRepo.GetAllAsync(p => p.CategoryId == cid && !p.IsDeleted);
            foreach (var product in products)
            {
                product.IsDeleted = true;

                var basketItems = await _basketItemReadRepo.GetAllAsync(x => x.ProductId == product.Id);
                foreach (var item in basketItems)
                    await _basketItemWriteRepo.HardDeleteAsync(item);

                var wishItems = await _wishlistItemReadRepo.GetAllAsync(x => x.ProductId == product.Id);
                foreach (var item in wishItems)
                    await _wishlistItemWriteRepo.HardDeleteAsync(item);

                await _productWriteRepo.UpdateAsync(product);
            }

            // 🔄 Commit all changes
            await _categoryWriteRepo.CommitAsync();
            await _productWriteRepo.CommitAsync();
            await _basketItemWriteRepo.CommitAsync();
            await _wishlistItemWriteRepo.CommitAsync();
        }



    }
}
