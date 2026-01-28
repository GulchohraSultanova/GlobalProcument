using AutoMapper;
using GlobalProcurement.Application.Absrtacts.Services;
using GlobalProcurement.Application.Abstracts.Repositories.Baskets;
using GlobalProcurement.Application.Abstracts.Repositories.ProductMeasures;
using GlobalProcurement.Application.Abstracts.Repositories.Products;
using GlobalProcurement.Application.Abstracts.Repositories.ProductSpecifications;
using GlobalProcurement.Application.Abstracts.Repositories.Wishlists;
using GlobalProcurement.Application.Dtos.Products;
using GlobalProcurement.Application.GlobalAppException;
using GlobalProcurement.Domain.Entities;
using GlobalProcurement.Persistence.Context;
using Microsoft.EntityFrameworkCore;

public class ProductService : IProductService
{
    private readonly IProductReadRepository _readRepo;
    private readonly IProductWriteRepository _writeRepo;
    private readonly IFileService _fileService;
    private readonly IMapper _mapper;
    private readonly IProductImageService _productImageService;
    private readonly IProductMeasureWriteRepository _productMeasureWriteRepository;
    private readonly IProductSpecificationsWriteRepository _productSpecificationsWriteRepository;
    private readonly IBasketItemReadRepository _basketItemReadRepo;
    private readonly IBasketItemWriteRepository _basketItemWriteRepo;

    private readonly IWishlistItemReadRepository _wishlistItemReadRepo;
    private readonly IWishlistItemWriteRepository _wishlistItemWriteRepo;




    public ProductService(
        IProductReadRepository readRepo,
        IProductWriteRepository writeRepo,
        IFileService fileService,
        IMapper mapper,
        IProductImageService productImageService,
        IProductMeasureWriteRepository productMeasureWriteRepository,
        IProductSpecificationsWriteRepository productSpecificationsWriteRepository,
        IBasketItemReadRepository basketItemReadRepo,
        IBasketItemWriteRepository basketItemWriteRepo,
        IWishlistItemReadRepository wishlistItemReadRepo,
        IWishlistItemWriteRepository wishlistItemWriteRepo)
    {
        _readRepo = readRepo;
        _writeRepo = writeRepo;
        _fileService = fileService;
        _mapper = mapper;
        _productImageService = productImageService;
        _productMeasureWriteRepository = productMeasureWriteRepository;
        _productSpecificationsWriteRepository = productSpecificationsWriteRepository;
        _basketItemReadRepo = basketItemReadRepo;
        _basketItemWriteRepo = basketItemWriteRepo;
        _wishlistItemReadRepo = wishlistItemReadRepo;
        _wishlistItemWriteRepo = wishlistItemWriteRepo;
    }

    public async Task<List<ProductDto>> FilterProductsAsync(ProductFilterDto filter)
    {
        var products = await _readRepo.GetAllAsync(
            p => !p.IsDeleted,
            q => q.Include(p => p.ProductMeasures)
                  .Include(p => p.Category)
                  .Include(p => p.Specifications)
                  .Include(p => p.ProductImages)
        );

        var filtered = products.AsQueryable();

        // 🆕 Əgər SearchQuery varsa — yalnız adına görə filtrasiya et
        if (!string.IsNullOrWhiteSpace(filter.SearchQuery))
        {
            var query = filter.SearchQuery.Trim().ToLower();
            filtered = filtered.Where(p =>
                (!string.IsNullOrEmpty(p.Name) && p.Name.ToLower().Contains(query)) ||
                (!string.IsNullOrEmpty(p.NameEng) && p.NameEng.ToLower().Contains(query)) ||
                (!string.IsNullOrEmpty(p.NameRu) && p.NameRu.ToLower().Contains(query)));
        }
        else
        {
            // Qalan bütün filterlər
            if (filter.Brands != null && filter.Brands.Any())
                filtered = filtered.Where(p => filter.Brands.Contains(p.Brand));

            if (filter.Models != null && filter.Models.Any())
                filtered = filtered.Where(p => filter.Models.Contains(p.Model));

            if (filter.MinPrice.HasValue)
                filtered = filtered.Where(p => p.Price >= filter.MinPrice);

            if (filter.MaxPrice.HasValue)
                filtered = filtered.Where(p => p.Price <= filter.MaxPrice);

            if (filter.Categories != null && filter.Categories.Any())
                filtered = filtered.Where(p => filter.Categories.Contains(p.CategoryId.ToString()));

            if (filter.Weights != null && filter.Weights.Any())
                filtered = filtered.Where(p =>
                    p.ProductMeasures.Any(m =>
                        m.Key.ToLower().Contains("weight") &&
                        filter.Weights.Contains(m.Value)));

            if (filter.Volumes != null && filter.Volumes.Any())
                filtered = filtered.Where(p =>
                    p.ProductMeasures.Any(m =>
                        m.Key.ToLower().Contains("volume") &&
                        filter.Volumes.Contains(m.Value)));

            if (filter.Lengths != null && filter.Lengths.Any())
                filtered = filtered.Where(p =>
                    p.ProductMeasures.Any(m =>
                        m.Key.ToLower().Contains("length") &&
                        filter.Lengths.Contains(m.Value)));

            if (filter.Voltages != null && filter.Voltages.Any())
                filtered = filtered.Where(p =>
                    p.ProductMeasures.Any(m =>
                        m.Key.ToLower().Contains("voltage") &&
                        filter.Voltages.Contains(m.Value)));
        }

        if (!string.IsNullOrEmpty(filter.OrderBy))
        {
            switch (filter.OrderBy.ToLower())
            {
                case "enyeniler":
                    filtered = filtered.OrderByDescending(p => p.CreatedDate);
                    break;
                case "bahadanducuza":
                    filtered = filtered.OrderByDescending(p => p.Price);
                    break;
                case "ucuzdanbahaya":
                    filtered = filtered.OrderBy(p => p.Price);
                    break;
            }
        }

        return _mapper.Map<List<ProductDto>>(filtered.ToList());
    }


    public async Task<ProductDto> CreateAsync(CreateProductDto dto)
    {
        var product = _mapper.Map<Product>(dto);
        product.Specifications = _mapper.Map<List<ProductSpecification>>(dto.Specifications ?? new());
        product.ProductMeasures = _mapper.Map<List<ProductMeasure>>(dto.Measures ?? new());

        product.ProductImages = new List<ProductImage>();
        product.IsGreatOffer = bool.TryParse(dto.IsGreatOffer, out var isGreat) && isGreat;
        product.IsNew = bool.TryParse(dto.IsNew, out var isNew) && isNew;
        product.IsPopular = bool.TryParse(dto.IsPopular, out var isPopular) && isPopular;


        if (dto.CardImage != null)
            product.ProductCardImage = (await _productImageService.UploadImageAsync(dto.CardImage)).Name;


        if (dto.Images != null)
        {
            product.ProductImages = await _productImageService.UploadImagesAsync(dto.Images);
        }

        await _writeRepo.AddAsync(product);
        await _writeRepo.CommitAsync();

        return _mapper.Map<ProductDto>(product);
    }


    public async Task<List<ProductDto>> GetAllAsync()
    {
        var products = await _readRepo.GetAllAsync(
            p => !p.IsDeleted && !p.Category.IsDeleted,
            q => q.Include(p => p.ProductImages)
                  .Include(p => p.Specifications)
                  .Include(p => p.Category)
                       .ThenInclude(c => c.ParentCategory)
         
                  .Include(p => p.ProductMeasures)
        );

        return _mapper.Map<List<ProductDto>>(products);
    }
    public async Task<List<ProductDto>> GetAllPopularProductAsync()
    {
        var products = await _readRepo.GetAllAsync(
            p => !p.IsDeleted && p.IsPopular && !p.Category.IsDeleted,
            q => q.Include(p => p.ProductImages)
                  .Include(p => p.Specifications)
                  .Include(p => p.Category)
                  .ThenInclude(c => c.ParentCategory)

                  .Include(p=>p.ProductMeasures)
        );

        return _mapper.Map<List<ProductDto>>(products);
    }
    public async Task<List<ProductDto>> GetAllNewProductAsync()
    {
        var products = await _readRepo.GetAllAsync(
            p => !p.IsDeleted && p.IsNew && !p.Category.IsDeleted,
            q => q.Include(p => p.ProductImages)
                  .Include(p => p.Specifications)
                  .Include(p => p.Category)
                  .ThenInclude(c => c.ParentCategory)

                  .Include(p=>p.ProductMeasures)
        );

        return _mapper.Map<List<ProductDto>>(products);
    }
    public async Task<List<ProductDto>> GetAllProductInDiscountAsync()
    {
        var products = await _readRepo.GetAllAsync(
            p => !p.IsDeleted && (p.Discount!=0 && p.Discount!=null) && !p.Category.IsDeleted,
            q => q.Include(p => p.ProductImages)
                  .Include(p => p.Specifications)
                  .Include(p => p.Category)
                  .ThenInclude(c => c.ParentCategory)

                  .Include(p => p.ProductMeasures)
        );

        return _mapper.Map<List<ProductDto>>(products);
    }
    public async Task<List<ProductDto>> GetAllGreatOfferAsync()
    {
        var products = await _readRepo.GetAllAsync(
            p => !p.IsDeleted && p.IsGreatOffer && !p.Category.IsDeleted,
            q => q.Include(p => p.ProductImages)
                  .Include(p => p.Specifications)
                  .Include(p => p.Category)
                  .ThenInclude(c => c.ParentCategory)

                   .Include(p => p.ProductMeasures)
        );

        return _mapper.Map<List<ProductDto>>(products);
    }
    public async Task<List<ProductDto>> GetAllProductInNewAsync()
    {
        var products = await _readRepo.GetAllAsync(
            p => !p.IsDeleted && p.IsNew && !p.Category.IsDeleted,
            q => q.Include(p => p.ProductImages)
                  .Include(p => p.Specifications)
                  .Include(p => p.Category)
                  .ThenInclude(c => c.ParentCategory)

                   .Include(p => p.ProductMeasures)
        );

        return _mapper.Map<List<ProductDto>>(products);
    }


    public async Task<ProductDto> GetByIdAsync(string id)
    {
        if (!Guid.TryParse(id, out var gid))
            throw new GlobalAppException("Yanlış ID formatı!");

        var product = await _readRepo.GetAsync(
            p => p.Id == gid && !p.IsDeleted && !p.Category.IsDeleted,
            q => q.Include(p => p.ProductImages)
                  .Include(p => p.Specifications)
                  .Include(p => p.Category)
                  .ThenInclude(c => c.ParentCategory)

                  .Include(p => p.ProductMeasures)
        );

        if (product == null)
            throw new GlobalAppException("Məhsul tapılmadı!");

        return _mapper.Map<ProductDto>(product);
    }
    public async Task<ProductDto> ChangeIsPopular(string id)
    {
        if (!Guid.TryParse(id, out var gid))
            throw new GlobalAppException("Yanlış ID formatı!");

        var product = await _readRepo.GetAsync(
            p => p.Id == gid && !p.IsDeleted,
            q => q.Include(p => p.ProductImages)
                  .Include(p => p.Specifications)
                  .Include(p => p.Category)
                  .ThenInclude(c => c.ParentCategory)

                  .Include(p => p.ProductMeasures)
        );

        if (product == null)
            throw new GlobalAppException("Məhsul tapılmadı!");
        product.IsPopular = !product.IsPopular;
        await _writeRepo.UpdateAsync(product);
        await _writeRepo.CommitAsync();

        return _mapper.Map<ProductDto>(product);
    }
    public async Task<ProductDto> ChangeIsNew(string id)
    {
        if (!Guid.TryParse(id, out var gid))
            throw new GlobalAppException("Yanlış ID formatı!");

        var product = await _readRepo.GetAsync(
            p => p.Id == gid && !p.IsDeleted,
            q => q.Include(p => p.ProductImages)
                  .Include(p => p.Specifications)
                  .Include(p => p.Category)
                  .ThenInclude(c => c.ParentCategory)

                  .Include(p => p.ProductMeasures)
        );

        if (product == null)
            throw new GlobalAppException("Məhsul tapılmadı!");
        product.IsNew = !product.IsNew;
        await _writeRepo.UpdateAsync(product);
        await _writeRepo.CommitAsync();

        return _mapper.Map<ProductDto>(product);
    }

    public async Task<ProductDto> ChangeIsGreatOffer(string id)
    {
        if (!Guid.TryParse(id, out var gid))
            throw new GlobalAppException("Yanlış ID formatı!");

        var product = await _readRepo.GetAsync(
            p => p.Id == gid && !p.IsDeleted,
            q => q.Include(p => p.ProductImages)
                  .Include(p => p.Specifications)
                  .Include(p => p.Category)
                  .ThenInclude(c => c.ParentCategory)

                  .Include(p => p.ProductMeasures)
        );

        if (product == null)
            throw new GlobalAppException("Məhsul tapılmadı!");
        product.IsGreatOffer = !product.IsGreatOffer;
        await _writeRepo.UpdateAsync(product);
        await _writeRepo.CommitAsync();

        return _mapper.Map<ProductDto>(product);
    }

    public async Task<ProductDto> UpdateAsync(UpdateProductDto dto)
    {
        if (!Guid.TryParse(dto.Id, out var pid))
            throw new GlobalAppException("Yanlış Product ID!");

        var product = await _readRepo.GetAsync(
            x => x.Id == pid && !x.IsDeleted,
            q => q.Include(p => p.Specifications)
                      .Include(p => p.Category)
                  .ThenInclude(c => c.ParentCategory)
                  .Include(p => p.ProductMeasures)
                  .Include(p => p.ProductImages)
        ) ?? throw new GlobalAppException("Product tapılmadı!");

        // Sadə dəyərlər
        product.Name = dto.Name ?? product.Name;
        product.NameEng = dto.NameEng ?? product.NameEng;
        product.NameRu = dto.NameRu ?? product.NameRu;
        product.Brand = dto.Brand ?? product.Brand;
        product.Model = dto.Model ?? product.Model;
        product.Price = dto.Price ?? product.Price;
        product.Discount = dto.Discount ?? product.Discount;

        if (!string.IsNullOrWhiteSpace(dto.CategoryId))
            product.CategoryId = Guid.Parse(dto.CategoryId);

        // ----- SPECIFICATIONS Hard Delete -----
        var existingSpecs = product.Specifications?.ToList() ?? new();
        foreach (var spec in existingSpecs)
        {
            await _productSpecificationsWriteRepository.HardDeleteAsync(spec);
        }

        // Yeni specification-lar əlavə et
        if (dto.Specifications != null)
            product.Specifications = _mapper.Map<List<ProductSpecification>>(dto.Specifications);

        // ----- MEASURES Hard Delete -----
        var existingMeasures = product.ProductMeasures?.ToList() ?? new();
        foreach (var measure in existingMeasures)
        {
            await _productMeasureWriteRepository.HardDeleteAsync(measure);
        }

        // Yeni measure-lar əlavə et
        if (dto.Measures != null)
            product.ProductMeasures = _mapper.Map<List<ProductMeasure>>(dto.Measures);

        // ----- Şəkil silmək -----
        if (dto.DeleteImageNames != null)
        {
            foreach (var name in dto.DeleteImageNames.Where(n => !string.IsNullOrWhiteSpace(n)))
            {
                var image = await _productImageService.GetImageByNameAsync(name);
                if (image != null)
                    await _productImageService.DeleteImageAsync(image);
            }
        }

        // Yeni şəkilləri əlavə etmək
        if (dto.CardImage != null)
            product.ProductCardImage = (await _productImageService.UploadImageAsync(dto.CardImage)).Name;

        if (dto.Images != null)
            product.ProductImages = await _productImageService.UploadImagesAsync(dto.Images);

        await _writeRepo.UpdateAsync(product);
        await _writeRepo.CommitAsync();

        return _mapper.Map<ProductDto>(product);
    }
    public async Task<List<string>> GetAllBrandsAsync()
    {
        var products = await _readRepo.GetAllAsync(p => !p.IsDeleted);
        var brands = products
            .Where(p => !string.IsNullOrWhiteSpace(p.Brand))
            .Select(p => p.Brand.Trim())
            .Distinct(StringComparer.OrdinalIgnoreCase)
            .ToList();
        return brands;
    }
    public async Task<List<string>> GetAllModelsAsync()
    {
        var products = await _readRepo.GetAllAsync(p => !p.IsDeleted);
        var models = products
            .Where(p => !string.IsNullOrWhiteSpace(p.Model))
            .Select(p => p.Model.Trim())
            .Distinct(StringComparer.OrdinalIgnoreCase)
            .ToList();
        return models;
    }
    public async Task<List<string>> GetBrandsByCategoryIdAsync(string categoryId)
    {
        if (!Guid.TryParse(categoryId, out var cid))
            throw new GlobalAppException("Yanlış Category ID!");

        var products = await _readRepo.GetAllAsync(
            p => !p.IsDeleted && p.CategoryId == cid && !p.Category.IsDeleted,
            q => q.Include(p => p.Category)
        );

        var brands = products
            .Where(p => !string.IsNullOrWhiteSpace(p.Brand))
            .Select(p => p.Brand.Trim())
            .Distinct(StringComparer.OrdinalIgnoreCase)
            .OrderBy(b => b) // istəsən silə bilərsən
            .ToList();

        return brands;
    }



    public async Task DeleteAsync(string id)
    {
        if (!Guid.TryParse(id, out var gid))
            throw new GlobalAppException("Yanlış ID!");

        var product = await _readRepo.GetAsync(x => x.Id == gid)
            ?? throw new GlobalAppException("Məhsul tapılmadı!");

        product.IsDeleted = true;
        await _writeRepo.UpdateAsync(product);

        // ➕ 1. Basket-lərdən sil
        var basketItems = await _basketItemReadRepo.GetAllAsync(x => x.ProductId == gid);
        foreach (var item in basketItems)
            await _basketItemWriteRepo.HardDeleteAsync(item);

        // ➕ 2. Wishlist-lərdən sil
        var wishItems = await _wishlistItemReadRepo.GetAllAsync(x => x.ProductId == gid);
        foreach (var item in wishItems)
            await _wishlistItemWriteRepo.HardDeleteAsync(item);

        // Commit bütün dəyişiklikləri
        await _writeRepo.CommitAsync();
        await _basketItemWriteRepo.CommitAsync();
        await _wishlistItemWriteRepo.CommitAsync();
    }

}
