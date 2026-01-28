using GlobalProcurement.Application.Dtos.Products;
using GlobalProcurement.Application.GlobalAppException;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace GlobalProcurement.WebApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ProductsController : ControllerBase
    {
        private readonly IProductService _productService;

        public ProductsController(IProductService productService)
        {
            _productService = productService;
        }

        [Authorize(Roles = "Admin")]
        [HttpPost]
        public async Task<IActionResult> CreateProduct([FromForm] CreateProductDto dto)
        {
            try
            {
                var product = await _productService.CreateAsync(dto);
                return StatusCode(StatusCodes.Status201Created, new { StatusCode = 201, Data = product });
            }
            catch (GlobalAppException ex)
            {
                return BadRequest(new { StatusCode = 400, Error = ex.Message });
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, new { StatusCode = 500, Error = $"Xəta baş verdi: {ex.Message}" });
            }
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetProductById(string id)
        {
            try
            {
                var product = await _productService.GetByIdAsync(id);
                return Ok(new { StatusCode = 200, Data = product });
            }
            catch (GlobalAppException ex)
            {
                return BadRequest(new { StatusCode = 400, Error = ex.Message });
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, new { StatusCode = 500, Error = $"Xəta baş verdi: {ex.Message}" });
            }

        }

        [Authorize(Roles = "Admin")]
        [HttpPut("change-popular/{id}")]
        public async Task<IActionResult> ChangeIsPopularById(string id)
        {
            try
            {
                var product = await _productService.ChangeIsPopular(id);
                return Ok(new { StatusCode = 200, Data = product });
            }
            catch (GlobalAppException ex)
            {
                return BadRequest(new { StatusCode = 400, Error = ex.Message });
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, new { StatusCode = 500, Error = $"Xəta baş verdi: {ex.Message}" });
            }
        }

        [Authorize(Roles = "Admin")]
        [HttpPut("change-great-offer/{id}")]
        public async Task<IActionResult> ChangeIsGreatOfferById(string id)
        {
            try
            {
                var product = await _productService.ChangeIsGreatOffer(id);
                return Ok(new { StatusCode = 200, Data = product });
            }
            catch (GlobalAppException ex)
            {
                return BadRequest(new { StatusCode = 400, Error = ex.Message });
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, new { StatusCode = 500, Error = $"Xəta baş verdi: {ex.Message}" });
            }
        }

        [Authorize(Roles = "Admin")]
        [HttpPut("change-new/{id}")]
        public async Task<IActionResult> ChangeNewById(string id)
        {
            try
            { 
                var product = await _productService.ChangeIsNew(id);
                return Ok(new { StatusCode = 200, Data = product });
            }
            catch (GlobalAppException ex)
            {
                return BadRequest(new { StatusCode = 400, Error = ex.Message });
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, new { StatusCode = 500, Error = $"Xəta baş verdi: {ex.Message}" });
            }
        }
 
        [HttpGet]
        public async Task<IActionResult> GetAllProducts()
        {
            try
            {
                var list = await _productService.GetAllAsync();
                return Ok(new { StatusCode = 200, Data = list });
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, new { StatusCode = 500, Error = $"Xəta baş verdi: {ex.Message}" });
            }

        }
        [HttpGet("great-offer")]
        public async Task<IActionResult> GetAllGreatOffer()
        {
            try
            {
                var list = await _productService.GetAllGreatOfferAsync();
                return Ok(new { StatusCode = 200, Data = list });
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, new { StatusCode = 500, Error = $"Xəta baş verdi: {ex.Message}" });
            }
        }
        [HttpGet("popular")]
        public async Task<IActionResult> GetAllPopularProduct()
        {
            try
            {
                var list = await _productService.GetAllPopularProductAsync();
                return Ok(new { StatusCode = 200, Data = list });
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, new { StatusCode = 500, Error = $"Xəta baş verdi: {ex.Message}" });
            }
        }
        [HttpGet("in-discount")]
        public async Task<IActionResult> GetAllProductInDiscount()
        {
            try
            {
                var list = await _productService.GetAllProductInDiscountAsync();
                return Ok(new { StatusCode = 200, Data = list });
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, new { StatusCode = 500, Error = $"Xəta baş verdi: {ex.Message}" });
            }
        }
        [HttpGet("in-new")]
        public async Task<IActionResult> GetAllProductInNew()
        {
            try
            {
                var list = await _productService.GetAllProductInNewAsync();
                return Ok(new { StatusCode = 200, Data = list });
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, new { StatusCode = 500, Error = $"Xəta baş verdi: {ex.Message}" });
            }
        }

        [HttpPost("filter")]
        public async Task<IActionResult> FilterProducts([FromBody] ProductFilterDto filter)
        {
            try
            {
                var result = await _productService.FilterProductsAsync(filter);
                return Ok(new { StatusCode = 200, Data = result });
            }
            catch (GlobalAppException ex)
            {
                return BadRequest(new { StatusCode = 400, Error = ex.Message });
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, new { StatusCode = 500, Error = $"Xəta baş verdi: {ex.Message}" });
            }
        }


        [Authorize(Roles = "Admin")]
        [HttpPut]
        public async Task<IActionResult> UpdateProduct([FromForm] UpdateProductDto dto)
        {
            try
            {
                var updated = await _productService.UpdateAsync(dto);
                return Ok(new { StatusCode = 200, Data = updated });
            }
            catch (GlobalAppException ex)
            {
                return BadRequest(new { StatusCode = 400, Error = ex.Message });
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, new { StatusCode = 500, Error = $"Xəta baş verdi: {ex.Message}" });
            }
        }
        [HttpGet("brands")]
        public async Task<IActionResult> GetAllBrands()
        {
            try
            {
                var brands = await _productService.GetAllBrandsAsync();
                return Ok(new { StatusCode = 200, Data = brands });
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, new
                {
                    StatusCode = 500,
                    Error = $"Xəta baş verdi: {ex.Message}"
                });
            }
        }


        [HttpGet("models")]
        public async Task<IActionResult> GetAllModels()
        {
            try
            {
                var brands = await _productService.GetAllModelsAsync();
                return Ok(new { StatusCode = 200, Data = brands });
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, new
                {
                    StatusCode = 500,
                    Error = $"Xəta baş verdi: {ex.Message}"
                });
            }
        }
        [HttpGet("brands/by-category/{categoryId}")]
        public async Task<IActionResult> GetBrandsByCategory(string categoryId)
        {
            try
            {
                var brands = await _productService.GetBrandsByCategoryIdAsync(categoryId);
                return Ok(new { StatusCode = 200, Data = brands });
            }
            catch (GlobalAppException ex)
            {
                return BadRequest(new { StatusCode = 400, Error = ex.Message });
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, new
                {
                    StatusCode = 500,
                    Error = $"Xəta baş verdi: {ex.Message}"
                });
            }
        }



        [Authorize(Roles = "Admin")]
        [HttpDelete]
        public async Task<IActionResult> DeleteProduct(string id)
        {
            try
            {
                await _productService.DeleteAsync(id);
                return Ok(new { StatusCode = 200, Message = "Product uğurla silindi!" });
            }
            catch (GlobalAppException ex)
            {
                return BadRequest(new { StatusCode = 400, Error = ex.Message });
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, new { StatusCode = 500, Error = $"Xəta baş verdi: {ex.Message}" });
            }
        }

   
    }
}
