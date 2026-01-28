using GlobalProcurement.Application.Absrtacts.Services;
using GlobalProcurement.Application.Abstracts.Repositories.ProductImages;
using GlobalProcurement.Domain.Entities;
using Microsoft.AspNetCore.Http;

public class ProductImageService : IProductImageService
{
    private readonly IFileService _fileService;
    private readonly IProductImageWriteRepository _imageWriteRepo;
    private readonly IProductImageReadRepository _imageReadRepo;


    public ProductImageService(IFileService fileService, IProductImageWriteRepository imageWriteRepo, IProductImageReadRepository imageReadRepo)
    {
        _fileService = fileService;
        _imageWriteRepo = imageWriteRepo;
        _imageReadRepo = imageReadRepo;
    }
    public async Task<ProductImage?> GetImageByNameAsync(string name)
    {
        return await _imageReadRepo.GetAsync(i=>i.Name == name && !i.IsDeleted);
    }


    public async Task<List<ProductImage>> UploadImagesAsync(List<IFormFile> images)
    {
        var result = new List<ProductImage>();

        if (images == null || !images.Any()) return result;

        foreach (var image in images)
        {
            var name = await _fileService.UploadFile(image, "product_images");
            result.Add(new ProductImage { Name = name });
        }

        return result;
    }

    public async Task<ProductImage> UploadImageAsync(IFormFile image)
    {
        var name = await _fileService.UploadFile(image, "product_images");
        return new ProductImage { Name = name };
    }

    public async Task DeleteImagesAsync(List<ProductImage> images)
    {
        if (images == null || !images.Any()) return;

        foreach (var img in images)
        {
            await DeleteImageAsync(img); // təkrar istifadə
        }
    }

    public async Task DeleteImageAsync(ProductImage image)
    {
        if (image == null) return;

        // 1. Fiziki faylı sil
        await _fileService.DeleteFile("product_images", image.Name);

     
        
            await _imageWriteRepo.HardDeleteAsync(image);
            await _imageWriteRepo.CommitAsync();
     
    }
}
