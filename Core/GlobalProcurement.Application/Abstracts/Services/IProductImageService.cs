using Microsoft.AspNetCore.Http;
using GlobalProcurement.Domain.Entities;

public interface IProductImageService
{
    Task<List<ProductImage>> UploadImagesAsync(List<IFormFile> images);
    Task<ProductImage> UploadImageAsync(IFormFile image);
    Task DeleteImagesAsync(List<ProductImage> images);
    Task DeleteImageAsync(ProductImage image);
    Task<ProductImage?> GetImageByNameAsync(string name);
}
