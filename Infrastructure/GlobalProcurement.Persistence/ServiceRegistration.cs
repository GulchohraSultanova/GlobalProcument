using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

using GlobalProcurement.Application.Absrtacts.Services;
using GlobalProcurement.Persistence.Concreters.Services;
using GlobalProcurement.Application.Abstracts.Services;
using GlobalProcurement.Infrastructure.Concreters.Services;
using GlobalProcurement.Application.Absrtacts.Repositories.Categorys;
using GlobalProcurement.Application.Abstracts.Repositories.Products;
using GlobalProcurement.Presentation.Concreters.Repositories.Categorys;
using GlobalProcurement.Presentation.Concreters.Repositories.Products;
using GlobalProcurement.Application.Abstracts.Repositories.ProductImages;
using GlobalProcurement.Persistence.Concreters.Repositories.ProductImages;
using GlobalProcurement.Application.Abstracts.Repositories.ProductMeasures;
using GlobalProcurement.Application.Abstracts.Repositories.ProductSpecifications;
using GlobalProcurement.Application.Abstracts.Repositories.Wishlists;
using GlobalProcurement.Application.Absrtacts.Repositories.Contacts;
using GlobalProcurement.Persistence.Concreters.Repositories.Contacts;
using GlobalProcurement.Application.Absrtacts.Repositories.Baskets;
using GlobalProcurement.Persistence.Concreters.Repositories.Baskets;
using GlobalProcurement.Application.Abstracts.Repositories.Baskets;
using GlobalProcurement.Application.Abstracts.Repositories.Orders;
using GlobalProcurement.Persistence.Concreters.Repositories.Orders;




namespace GlobalProcurement.Persistence
{
    public static class ServiceRegistration
    {
        public static void AddServices(this IServiceCollection services, IConfiguration configuration)
        {
            services.AddScoped<IAdminService, AdminService>();
            services.AddScoped<ITokenService, TokenService>();
            services.AddScoped<IUserService, UserService>();
            services.AddScoped<IFileService, FileService>();
            services.AddScoped<IProductReadRepository, ProductReadRepository>();
            services.AddScoped<IProductWriteRepository, ProductWriteRepository>();
            services.AddScoped<IProductImageWriteRepository, ProductImageWriteRepository>();
            services.AddScoped<IWishlistItemReadRepository, WishlistItemReadRepository>();
            services.AddScoped<IWishlistItemWriteRepository, WishlistItemWriteRepository>();
            services.AddScoped<IWishlistWriteRepository, WishlistWriteRepository>();
            services.AddScoped<IWishlistReadRepository, WishlistReadRepository>();
            services.AddScoped<IWishlistService, WishlistService>();
            services.AddScoped<IBasketReadRepository, BasketReadRepository>();
            services.AddScoped<IBasketWriteRepository, BasketWriteRepository>();
            services.AddScoped<IBasketItemReadRepository, BasketItemReadRepository>();
            services.AddScoped<IBasketItemWriteRepository, BasketItemWriteRepository>();

            services.AddScoped<ICategoryReadRepository, CategoryReadRepository>();
            services.AddScoped<ICategoryWriteRepository, CategoryWriteRepository>();
            services.AddScoped<IProductService, ProductService>();
            services.AddScoped<IProductImageService, ProductImageService>();
            services.AddScoped<IContactService, ContactService>();

            services.AddScoped<ICategoryService, CategoryService>();
            services.AddScoped<IMailService, MailService>();
            services.AddScoped<IBasketService, BasketService>();

            services.AddScoped<IProductImageReadRepository, ProductImageReadRepository>();
            services.AddScoped<IProductMeasureWriteRepository, ProductMeasureWriteRepository>();
            services.AddScoped<IProductSpecificationsWriteRepository, ProductSpecificationsWriteRepository>();

            services.AddScoped<IContactReadRepository, ContactReadRepository>();

            services.AddScoped<IOrderService,OrderService>();
            services.AddScoped<IContactWriteRepository, ContactWriteRepository>();
            // Orders
            services.AddScoped<IOrderReadRepository, OrderReadRepository>();
            services.AddScoped<IOrderWriteRepository, OrderWriteRepository>();
            services.AddScoped<IOrderItemReadRepository, OrderItemReadRepository>();
            services.AddScoped<IOrderItemWriteRepository, OrderItemWriteRepository>();



        }
    }
}
