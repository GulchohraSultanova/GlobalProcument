using GlobalProcurement.Application.Abstracts.Services;
using GlobalProcurement.Application.Dtos.Order;
using GlobalProcurement.Application.GlobalAppException;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using static GlobalProcurement.Application.Dtos.Order.OrderFilterRange;

namespace GlobalProcurement.WebApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class OrdersController : ControllerBase
    {
        private readonly IOrderService _orderService;

        public OrdersController(IOrderService orderService)
        {
            _orderService = orderService;
        }

        // ✅ Tarixə görə filtrlənmiş sifarişləri gətir (authenticated user)
        [Authorize(Roles ="User")]
        [HttpGet("filtered-orders")]
        public async Task<IActionResult> GetFilteredOrders([FromQuery] OrderDateFilter filter)
        {
            try
            {
                var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
                if (string.IsNullOrWhiteSpace(userId))
                    return Unauthorized(new { StatusCode = 401, Error = "İstifadəçi tapılmadı." });

                var orders = await _orderService.GetFilteredOrdersAsync(userId, filter);
                return Ok(new { StatusCode = 200, Data = orders });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { StatusCode = 500, Error = $"Xəta baş verdi: {ex.Message}" });
            }
        }

        // ✅ Bütün sifarişləri gətir (admin/superadmin üçün)
        [Authorize(Roles = "Admin")] // Rola görə qoruma istəyə bilərsən
        [HttpGet("all-orders")]
        public async Task<IActionResult> GetAllOrders()
        {
            try
            {
                var orders = await _orderService.GetAllConfirmedOrdersAsync();
                return Ok(new { StatusCode = 200, Data = orders });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { StatusCode = 500, Error = $"Xəta baş verdi: {ex.Message}" });
            }
        }
    }
}
