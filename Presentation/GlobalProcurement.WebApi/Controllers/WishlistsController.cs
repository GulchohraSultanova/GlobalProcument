using GlobalProcurement.Application.Abstracts.Services;
using GlobalProcurement.Application.Dtos.Wishlist;
using GlobalProcurement.Application.Dtos.WishlistItem;
using GlobalProcurement.Application.GlobalAppException;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace GlobalProcurement.WebApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class WishlistController : ControllerBase
    {
        private readonly IWishlistService _wishlistService;

        public WishlistController(IWishlistService wishlistService)
        {
            _wishlistService = wishlistService;
        }

        [Authorize(Roles = "User")]

        [HttpPost("manage")]
        public async Task<IActionResult> ManageWishlist([FromBody] List<CreateWishlistItemDto>? products)
        {
            try
            {
                var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
                if (string.IsNullOrWhiteSpace(userId))
                    return Unauthorized(new { StatusCode = 401, Error = "İstifadəçi identifikasiyası tapılmadı!" });

                if (products == null || !products.Any())
                    return BadRequest(new { StatusCode = 400, Error = "Məhsul siyahısı boşdur!" });

                if (products.Count == 1)
                {
                    // Tək məhsul üçün toggle
                    await _wishlistService.ManageWishlistItemsAsync(userId, productId: products[0].ProductId);
                }
                else
                {
                    // Çox məhsul üçün merge
                    await _wishlistService.ManageWishlistItemsAsync(userId, products: products);
                }

                return Ok(new { StatusCode = 200, Message = "Wishlist güncəlləndi." });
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

        [Authorize(Roles = "User")]

        [HttpGet]
        public async Task<IActionResult> GetUserWishlist()
        {
            try
            {
                var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
                var items = await _wishlistService.GetUserWishlistItemsAsync(userId);
                return Ok(new { StatusCode = 200, Data = items });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { StatusCode = 500, Error = $"Xəta baş verdi: {ex.Message}" });
            }
        }

  
       
    }
}
