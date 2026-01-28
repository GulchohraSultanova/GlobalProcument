using GlobalProcurement.Application.Dtos.Products;

public interface IProductService
{
    Task<ProductDto>CreateAsync(CreateProductDto dto);
    Task<List<ProductDto>> GetAllAsync();
    Task<List<ProductDto>> GetAllPopularProductAsync(); 

    Task<List<ProductDto>> GetAllGreatOfferAsync();
    Task<List<ProductDto>> GetAllNewProductAsync();

    Task<List<ProductDto>> FilterProductsAsync(ProductFilterDto filter);

    Task<List<ProductDto>> GetAllProductInNewAsync();
    Task<ProductDto> GetByIdAsync(string id);
    Task<ProductDto> UpdateAsync(UpdateProductDto dto);
    Task DeleteAsync(string id);
    Task<ProductDto> ChangeIsPopular(string id);
    Task<ProductDto> ChangeIsNew(string id);
    // Yeni metodlar:
    Task<List<string>> GetAllBrandsAsync();
    Task<List<string>> GetAllModelsAsync();

    Task<List<string>> GetBrandsByCategoryIdAsync(string categoryId);
    Task<ProductDto> ChangeIsGreatOffer(string id);
    Task<List<ProductDto>> GetAllProductInDiscountAsync();

}
