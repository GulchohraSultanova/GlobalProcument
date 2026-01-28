using AutoMapper;
using GlobalProcurement.Application.Absrtacts.Repositories.Baskets;
using GlobalProcurement.Application.Absrtacts.Services;
using GlobalProcurement.Application.Abstracts.Repositories.Baskets;
using GlobalProcurement.Application.Abstracts.Repositories.Products;
using GlobalProcurement.Application.Abstracts.Services;
using GlobalProcurement.Application.Dtos.Basket;
using GlobalProcurement.Application.GlobalAppException;
using GlobalProcurement.Domain.Entities;
using GlobalProcurement.Domain.HelperEntities;
using Microsoft.EntityFrameworkCore;

public class BasketService : IBasketService
{
    private readonly IBasketReadRepository _basketReadRepo;
    private readonly IBasketWriteRepository _basketWriteRepo;
    private readonly IBasketItemReadRepository _basketItemReadRepo;
    private readonly IBasketItemWriteRepository _basketItemWriteRepo;
    private readonly IProductReadRepository _productReadRepo;
    private readonly IMailService _mailService;
    private readonly IMapper _mapper;
    private readonly IOrderService _orderService;

    public BasketService(
        IBasketReadRepository basketReadRepo,
        IBasketWriteRepository basketWriteRepo,
        IBasketItemReadRepository basketItemReadRepo,
        IBasketItemWriteRepository basketItemWriteRepo,
        IProductReadRepository productReadRepo,
        IMailService mailService,
        IMapper mapper,
        IOrderService orderService)
    {
        _basketReadRepo = basketReadRepo;
        _basketWriteRepo = basketWriteRepo;
        _basketItemReadRepo = basketItemReadRepo;
        _basketItemWriteRepo = basketItemWriteRepo;
        _productReadRepo = productReadRepo;
        _mailService = mailService;
        _mapper = mapper;
        _orderService = orderService;
    }

    public async Task AddOrUpdateBasketItemsAsync(string userId, List<CreateBasketItemDto> itemsToAdd)
    {
        if (itemsToAdd == null || !itemsToAdd.Any())
            throw new GlobalAppException("Əlavə ediləcək məhsul yoxdur.");

        var basket = await _basketReadRepo.GetAsync(b => b.UserId == userId);
        if (basket == null)
        {
            basket = new Basket { Id = Guid.NewGuid(), UserId = userId };
            await _basketWriteRepo.AddAsync(basket);
            await _basketWriteRepo.CommitAsync();
        }

        foreach (var dto in itemsToAdd)
        {
            if (!Guid.TryParse(dto.ProductId, out var pid))
                continue; // səhv formatda olan məhsulları atla

            var item = await _basketItemReadRepo.GetAsync(i => i.BasketId == basket.Id && i.ProductId == pid);
            if (item != null)
            {
                item.Quantity += dto.Quantity;
                await _basketItemWriteRepo.UpdateAsync(item);
            }
            else
            {
                item = new BasketItem
                {
                    Id = Guid.NewGuid(),
                    BasketId = basket.Id,
                    ProductId = pid,
                    Quantity = dto.Quantity
                };
                await _basketItemWriteRepo.AddAsync(item);
            }
        }

        await _basketItemWriteRepo.CommitAsync();
    }

    public async Task RemoveBasketItemAsync(string userId, string productId)
    {
        if (!Guid.TryParse(productId, out var pid))
            throw new GlobalAppException("Product ID düzgün deyil.");

        var basket = await _basketReadRepo.GetAsync(b => b.UserId == userId);
        if (basket == null) return;

        var item = await _basketItemReadRepo.GetAsync(i => i.BasketId == basket.Id && i.ProductId == pid);
        if (item != null)
        {
            await _basketItemWriteRepo.HardDeleteAsync(item);
            await _basketItemWriteRepo.CommitAsync();
        }
    }

    public async Task<UserBasketDto> GetUserBasketAsync(string userId)
    {
        var basket = await _basketReadRepo.GetAsync(b => b.UserId == userId);
        if (basket == null) return new UserBasketDto();

        var items = await _basketItemReadRepo.GetAllAsync(i => i.BasketId == basket.Id,
            q => q.Include(i => i.Product).ThenInclude(p => p.Category));

        var itemDtos = items.Select(i =>
        {
            var price = i.Product.Price ?? 0;
            var discount = i.Product.Discount ?? 0;
            var finalUnitPrice = price;

            return new BasketItemDto
            {
                ProductId=i.ProductId.ToString(),
                ProductName = i.Product.Name,
                Price = price,
                Discount = discount,
                Quantity = i.Quantity,
                FinalPrice = finalUnitPrice
            };
        }).ToList();

        var total = itemDtos.Sum(i => i.FinalPrice * i.Quantity);

        return new UserBasketDto
        {
            Items = itemDtos,
            TotalAmount = total
        };
    }


    public async Task SetBasketItemQuantityAsync(string userId, string productId, int deltaQuantity)
    {
        if (!Guid.TryParse(productId, out var pid))
            throw new GlobalAppException("Product ID düzgün deyil.");

        var basket = await _basketReadRepo.GetAsync(b => b.UserId == userId);
        if (basket == null)
        {
            if (deltaQuantity <= 0) return;

            basket = new Basket { Id = Guid.NewGuid(), UserId = userId };
            await _basketWriteRepo.AddAsync(basket);
            await _basketWriteRepo.CommitAsync();
        }

        var item = await _basketItemReadRepo.GetAsync(i => i.BasketId == basket.Id && i.ProductId == pid);

        if (item != null)
        {
            item.Quantity += deltaQuantity;

            if (item.Quantity <= 0)
            {
                await _basketItemWriteRepo.HardDeleteAsync(item);
            }
            else
            {
                await _basketItemWriteRepo.UpdateAsync(item);
            }
        }
        else if (deltaQuantity > 0)
        {
            item = new BasketItem
            {
                Id = Guid.NewGuid(),
                BasketId = basket.Id,
                ProductId = pid,
                Quantity = deltaQuantity
            };
            await _basketItemWriteRepo.AddAsync(item);
        }

        await _basketItemWriteRepo.CommitAsync();
    }

    public async Task CheckoutAsync(string userId, BasketCheckoutDto dto)
    {
        var basket = await _basketReadRepo.GetAsync(b => b.UserId == userId);
        if (basket == null) throw new GlobalAppException("Səbət tapılmadı.");

        var items = await _basketItemReadRepo.GetAllAsync(i => i.BasketId == basket.Id,
            q => q.Include(i => i.Product));

        if (items == null || !items.Any())
            throw new GlobalAppException("Səbət boşdur.");
        

        // Total qiymət hesabla (endirim nəzərə alınmaqla)
        decimal total = (decimal)items.Sum(i =>
        {
            var price = i.Product.Price;
      
            return price * i.Quantity;
        });
        await _orderService.CreateOrderFromBasketAsync(userId, dto);
        // Email content
        string emailBody = $@"
<!DOCTYPE html>
<html lang='az'>
<head>
    <meta charset='UTF-8'>
    <title>Sifariş Məlumatları</title>
    <style>
        body {{
            font-family: Arial, sans-serif;
            background-color: #f6f6f6;
            padding: 20px;
            color: #333;
        }}
        .container {{
            background-color: #fff;
            max-width: 700px;
            margin: 0 auto;
            padding: 30px;
            border-radius: 8px;
            box-shadow: 0 2px 6px rgba(0,0,0,0.1);
        }}
        .header {{
            text-align: center;
            border-bottom: 1px solid #ddd;
            padding-bottom: 10px;
        }}
        .header img {{
            height: 70px;
        }}
        .section {{
            margin-top: 20px;
        }}
        .section h2 {{
            color: #0058FF;
        }}
        .product {{
            margin: 10px 0;
            padding: 10px;
            border-bottom: 1px solid #eee;
        }}
        .footer {{
            margin-top: 40px;
            text-align: center;
            font-size: 12px;
            color: #888;
        }}
    </style>
</head>
<body>
    <div class='container'>
        <div class='header'>
            <img src='https://i.postimg.cc/8zSJm0L6/Twitter-1-1.png alt='Logo'>
            <h2>Yeni Sifariş Məlumatları</h2>
        </div>

        <div class='section'>
            <h2>Müştəri Məlumatları</h2>
            <p><strong>Ad Soyad:</strong> {dto.FullName}</p>
            <p><strong>Telefon:</strong> {dto.Phone}</p>
            <p><strong>Email:</strong> {dto.Email}</p>
            <p><strong>Ödəniş üsulu:</strong> {dto.PaymentMethod}</p>
        </div>

        <div class='section'>
            <h2>Səbət Məhsulları</h2>
            {string.Join("", items.Select(i => $@"
                <div class='product'>
                    <p><strong>{i.Product.Name}</strong></p>
                    <p>Ədəd: {i.Quantity}</p>
                    <p>Qiymət: {(i.Product.Discount ?? 0):F2} AZN</p> 
                    <p>Endirimli qiymət: {(i.Product.Price ?? 0):F2} AZN</p>
                    <p>Endirim: {i.Product.Discount - i.Product.Price}₼</p>
                </div>
            "))}
        </div>

        <div class='section'>
            <h2>Toplam: {total:F2} AZN</h2>
        </div>

        <div class='footer'>
            Bu mesaj avtomatik göndərilmişdir. Zəhmət olmasa cavab verməyin.
        </div>
    </div>
</body>
</html>";

        await _mailService.SendEmailAsync(new MailRequest
        {
            ToEmail = "bd7bl34lt@code.edu.az",
            Subject = "Yeni Sifariş",
            Body = emailBody
        });

        // Reset basket
        foreach (var item in items)
        {
            await _basketItemWriteRepo.HardDeleteAsync(item);
        }

        await _basketItemWriteRepo.CommitAsync();
    }


}
