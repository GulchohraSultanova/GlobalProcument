using AutoMapper;
using GlobalProcurement.Application.Absrtacts.Repositories.Baskets;
using GlobalProcurement.Application.Abstracts.Repositories.Baskets;
using GlobalProcurement.Application.Abstracts.Repositories.Orders;
using GlobalProcurement.Application.Abstracts.Repositories.Products;
using GlobalProcurement.Application.Abstracts.Services;
using GlobalProcurement.Application.Dtos.Basket;
using GlobalProcurement.Application.Dtos.Order;
using GlobalProcurement.Application.Dtos.User;
using GlobalProcurement.Application.GlobalAppException;
using GlobalProcurement.Domain.Entities;
using GlobalProcurement.Persistence.Concreters.Repositories.Orders;
using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;
using static GlobalProcurement.Application.Dtos.Order.OrderFilterRange;

public class OrderService : IOrderService
{
    private readonly IOrderWriteRepository _orderWriteRepository;
    private readonly IOrderReadRepository _orderReadRepository; 

    private readonly IOrderItemWriteRepository _orderItemWriteRepository;
    private readonly IBasketReadRepository _basketReadRepository;
    private readonly IBasketItemReadRepository _basketItemReadRepository;
    private readonly IProductReadRepository _productReadRepository;

    public OrderService(
        IOrderWriteRepository orderWriteRepository,
        IOrderItemWriteRepository orderItemWriteRepository,
        IBasketReadRepository basketReadRepository,
        IBasketItemReadRepository basketItemReadRepository,
        IProductReadRepository productReadRepository,
        IOrderReadRepository orderReadRepository)
    {
        _orderWriteRepository = orderWriteRepository;
        _orderItemWriteRepository = orderItemWriteRepository;
        _basketReadRepository = basketReadRepository;
        _basketItemReadRepository = basketItemReadRepository;
        _productReadRepository = productReadRepository;
        _orderReadRepository = orderReadRepository;
    }

    public async Task CreateOrderFromBasketAsync(string userId, BasketCheckoutDto dto)
    {
        var basket = await _basketReadRepository.GetAsync(b => b.UserId == userId);
        if (basket == null)
            throw new GlobalAppException("Səbət tapılmadı.");

        var basketItems = await _basketItemReadRepository.GetAllAsync(
            i => i.BasketId == basket.Id,
            include => include.Include(i => i.Product));

        if (!basketItems.Any())
            throw new GlobalAppException("Səbət boşdur.");

        decimal total = basketItems.Sum(i => (i.Product.Price ?? 0) * i.Quantity);

        var order = new Order
        {
            Id = Guid.NewGuid(),
            UserId = userId,
            OrderNumber = Guid.NewGuid().ToString("N").Substring(0, 10),
            CreatedDate = DateTime.UtcNow,
            FullName = dto.FullName,
            Email = dto.Email,
            Phone = dto.Phone,
            PaymentMethod = dto.PaymentMethod,
            TotalPrice = total,
            OrderItems = new List<OrderItem>()
        };

        await _orderWriteRepository.AddAsync(order);
        await _orderWriteRepository.CommitAsync();

        foreach (var basketItem in basketItems)
        {
            var orderItem = new OrderItem
            {
                Id = Guid.NewGuid(),
                OrderId = order.Id,
                ProductId = basketItem.ProductId,
                Quantity = basketItem.Quantity,
                Price = basketItem.Product.Price ?? 0
            };

            await _orderItemWriteRepository.AddAsync(orderItem);
        }

        await _orderItemWriteRepository.CommitAsync();
    }
    public async Task<List<ConfirmedOrderDto>> GetAllConfirmedOrdersAsync()
    {
        var orders = await _orderReadRepository.GetAllAsync(
            o => true,
            include: q => q.Include(o => o.OrderItems)
                           .ThenInclude(oi => oi.Product)
                           .ThenInclude(p => p.ProductImages)
                           .Include(o => o.User),
            orderBy: q => q.OrderByDescending(o => o.CreatedDate)
        );

        return orders.Select(order => new ConfirmedOrderDto
        {
            OrderNumber = order.OrderNumber,
            CreatedDate = TimeZoneInfo.ConvertTimeFromUtc(order.CreatedDate, TimeZoneInfo.FindSystemTimeZoneById("Azerbaijan Standard Time"))
                                       .ToString("dd.MM.yyyy"),
            TotalAmount = order.TotalPrice,
            ProductCount = order.OrderItems.Count,
            TotalDiscount = order.OrderItems.Sum(i => i.Product.Discount * i.Quantity ?? 0),
            GetUser = new GetUserDto
            {
                Id = order.User?.Id,
                Name = order.User?.Name,
                Surname = order.User?.Surname,
                Email = order.User?.Email,
                PhoneNumber = order.User?.PhoneNumber
            },
            Products = order.OrderItems.Select(item => new ConfirmedOrderItemDto
            {
                ProductName = item.Product.Name,
                ProductImage = item.Product.ProductCardImage,
                ProductCode = item.Product.Model,
                Quantity = item.Quantity,
                Price = item.Price,
                Discount = item.Product.Discount ?? 0
            }).ToList()
        }).ToList();
    }

    public async Task<List<ConfirmedOrderDto>> GetFilteredOrdersAsync(string userId, OrderDateFilter filter)
    {
        DateTime now = DateTime.UtcNow;
        DateTime? startDate = filter switch
        {
            OrderDateFilter.Last30Days => now.AddDays(-30),
            OrderDateFilter.Last6Months => now.AddMonths(-6),
            OrderDateFilter.Last1Year => now.AddYears(-1),
            _ => null
        };

        Expression<Func<Order, bool>> filterExpr = o =>
            o.UserId == userId &&
            (startDate == null || o.CreatedDate >= startDate);

        var orders = await _orderReadRepository.GetAllAsync(
            func: filterExpr,
            include: q => q.Include(o => o.OrderItems)
                           .ThenInclude(oi => oi.Product)
                           .ThenInclude(p => p.ProductImages)
                           .Include(o => o.User), // 🆕 burası
            orderBy: q => q.OrderByDescending(o => o.CreatedDate)
        );

        return orders.Select(order => new ConfirmedOrderDto
        {
            OrderNumber = order.OrderNumber,
            CreatedDate = TimeZoneInfo.ConvertTimeFromUtc(order.CreatedDate, TimeZoneInfo.FindSystemTimeZoneById("Azerbaijan Standard Time"))
                                       .ToString("dd.MM.yyyy"),
            TotalAmount = order.TotalPrice,
            ProductCount = order.OrderItems.Count,
            TotalDiscount = order.OrderItems.Sum(i => i.Product.Discount * i.Quantity ?? 0),
            GetUser = new GetUserDto
            {
                Id = order.User?.Id,
                Name = order.User?.Name,
                Surname=order.User?.Surname,
                Email = order.User?.Email,
                PhoneNumber = order.User?.PhoneNumber
            },
            Products = order.OrderItems.Select(item => new ConfirmedOrderItemDto
            {
                ProductName = item.Product.Name,
                ProductImage = item.Product.ProductCardImage,
                ProductCode = item.Product.Model,
                Quantity = item.Quantity,
                Price = item.Price,
                Discount = item.Product.Discount ?? 0
            }).ToList()
        }).ToList();
    }



}
