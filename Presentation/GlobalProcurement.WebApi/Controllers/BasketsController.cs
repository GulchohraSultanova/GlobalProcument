using GlobalProcurement.Application.Absrtacts.Services;
using GlobalProcurement.Application.Abstracts.Services;
using GlobalProcurement.Application.Dtos.Basket;
using GlobalProcurement.Application.GlobalAppException;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace GlobalProcurement.WebApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class BasketsController : ControllerBase
    {
        private readonly IBasketService _basketService;

        public BasketsController(IBasketService basketService)
        {
            _basketService = basketService;
        }

        // 🛒 Səbətə məhsul əlavə et və ya miqdarını artır
        [Authorize]
        [HttpPost("add-multiple")]
        public async Task<IActionResult> AddMultipleToBasket([FromBody] List<CreateBasketItemDto> items)
        {
            try
            {
                var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
                if (string.IsNullOrWhiteSpace(userId))
                    return Unauthorized(new { StatusCode = 401, Error = "İstifadəçi tapılmadı." });

                if (items == null || !items.Any())
                    return BadRequest(new { StatusCode = 400, Error = "Əlavə ediləcək məhsul yoxdur." });

                await _basketService.AddOrUpdateBasketItemsAsync(userId, items);

                return Ok(new { StatusCode = 200, Message = "Məhsullar səbətə əlavə olundu." });
            }
            catch (GlobalAppException ex)
            {
                return BadRequest(new { StatusCode = 400, Error = ex.Message });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { StatusCode = 500, Error = $"Xəta baş verdi: {ex.Message}" });
            }
        }



        [Authorize]
        [HttpDelete("remove")]
        public async Task<IActionResult> RemoveFromBasket(string productId)
        {
            try
            {
                var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
                await _basketService.RemoveBasketItemAsync(userId, productId);
                return Ok(new { StatusCode = 200, Message = "Məhsul səbətdən silindi." });
            }
            catch (GlobalAppException ex)
            {
                return BadRequest(new { StatusCode = 400, Error = ex.Message });
            }
        }

        // 📦 Səbətdəki bütün məhsulları gətir
        [Authorize]
        [HttpGet("user")]
        public async Task<IActionResult> GetUserBasket()
        {
            try
            {
                var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
                var basketItems = await _basketService.GetUserBasketAsync(userId);
                return Ok(new { StatusCode = 200, Data = basketItems });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { StatusCode = 500, Error = $"Xəta baş verdi: {ex.Message}" });
            }
        }
        [HttpPost("set-quantity")]
        public async Task<IActionResult> SetQuantity([FromBody] CreateBasketItemDto dto)
        {
            try
            {
                var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
                if (userId == null)
                    return Unauthorized(new { StatusCode = 401, Error = "İstifadəçi tapılmadı." });

                await _basketService.SetBasketItemQuantityAsync(userId, dto.ProductId, dto.Quantity);

                return Ok(new { StatusCode = 200, Message = "Səbət yeniləndi." });
            }
            catch (GlobalAppException ex)
            {
                return BadRequest(new { StatusCode = 400, Error = ex.Message });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { StatusCode = 500, Error = ex.Message });
            }
        }
    

        // ✅ Checkout və adminə email göndər
        [Authorize]
        [HttpPost("checkout")]
        public async Task<IActionResult> Checkout([FromBody] BasketCheckoutDto dto)
        {
            try
            {
                var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
                await _basketService.CheckoutAsync(userId, dto);
                return Ok(new { StatusCode = 200, Message = "Sifariş tamamlandı və adminə məlumat göndərildi." });
            }
            catch (GlobalAppException ex)
            {
                return BadRequest(new { StatusCode = 400, Error = ex.Message });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { StatusCode = 500, Error = $"Xəta baş verdi: {ex.Message}" });
            }
        }
    }
}
