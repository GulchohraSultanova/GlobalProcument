using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using GlobalProcurement.Application.Abstracts.Services;
using GlobalProcurement.Application.Dtos.Account;
using GlobalProcurement.Application.Dtos.User;
using GlobalProcurement.Application.GlobalAppException;
using Microsoft.AspNetCore.Authorization;
using System.Security.Claims;

namespace GlobalProcurement.WebApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class UsersController : ControllerBase
    {
        private readonly IUserService _userService;
        private readonly ILogger<UsersController> _logger;

        public UsersController(IUserService userService, ILogger<UsersController> logger)
        {
            _userService = userService;
            _logger = logger;
        }

        /// <summary>
        /// Yeni user qeydiyyatı
        /// </summary>
 
        [HttpPost("register")]
        public async Task<IActionResult> Register([FromBody] CreateUserDto dto)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(new
                {
                    StatusCode = StatusCodes.Status400BadRequest,
                    Error = "Yanlış daxiletmə məlumatı!"
                });
            }

            try
            {
                await _userService.RegisterUserAsync(dto);
                return StatusCode(StatusCodes.Status201Created, new
                {
                    StatusCode = StatusCodes.Status201Created,
                    Message = "İstifadəçi uğurla yaradıldı!"
                });
            }
            catch (GlobalAppException ex)
            {
                _logger.LogError(ex, "İstifadəçi qeydiyyatı zamanı xəta baş verdi!");
                return BadRequest(new
                {
                    StatusCode = StatusCodes.Status400BadRequest,
                    Error = ex.Message
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "İstifadəçi qeydiyyatı zamanı gözlənilməz xəta baş verdi!");
                return StatusCode(StatusCodes.Status500InternalServerError, new
                {
                    StatusCode = StatusCodes.Status500InternalServerError,
                    Error = "Gözlənilməz xəta baş verdi. Zəhmət olmasa, yenidən cəhd edin!"
                });
            }
        }

        /// <summary>
        /// User login
        /// </summary>
        [HttpPost("login")]
        public async Task<IActionResult> Login([FromBody] LoginUserDto dto)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(new
                {
                    StatusCode = StatusCodes.Status400BadRequest,
                    Error = "Yanlış daxiletmə məlumatı!"
                });
            }

            try
            {
                var result = await _userService.LoginUserAsync(dto);
                return Ok(new
                {
                    StatusCode = StatusCodes.Status200OK,
                    Data = result
                });
            }
            catch (GlobalAppException ex)
            {
                _logger.LogError(ex, "User daxil olarkən xəta baş verdi!");
                return BadRequest(new
                {
                    StatusCode = StatusCodes.Status400BadRequest,
                    Error = ex.Message
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "User daxil olarkən gözlənilməz xəta baş verdi!");
                return StatusCode(StatusCodes.Status500InternalServerError, new
                {
                    StatusCode = StatusCodes.Status500InternalServerError,
                    Error = "Gözlənilməz xəta baş verdi. Zəhmət olmasa, yenidən cəhd edin!"
                });
            }
        }

        /// <summary>
        /// Bütün 'User' rolundakı istifadəçiləri gətirir
        /// </summary>
        [Authorize(Roles = "Admin")]
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            try
            {
                var users = await _userService.GetAllUserAsync();
                return Ok(new
                {
                    StatusCode = StatusCodes.Status200OK,
                    Data = users
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "İstifadəçilər gətirilərkən xəta baş verdi!");
                return StatusCode(StatusCodes.Status500InternalServerError, new
                {
                    StatusCode = StatusCodes.Status500InternalServerError,
                    Error = "İstifadəçilər gətirilərkən gözlənilməz xəta baş verdi!"
                });
            }
        }

        /// <summary>
        /// İD ilə 'User' rolundakı istifadəçini gətirir
        /// </summary>
        /// 
        [Authorize(Roles = "User")]
        [HttpGet("my-profile")]
        public async Task<IActionResult> GetMyProfile()
        {
            try
            {
                var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
                var user = await _userService.GetUserAsync(userId);
                return Ok(new
                {
                    StatusCode = StatusCodes.Status200OK,
                    Data = user
                });
            }
            catch (GlobalAppException ex)
            {
                _logger.LogError(ex, "İstifadəçi tapılmadı və ya uyğun rol yoxdur.");
                return NotFound(new
                {
                    StatusCode = StatusCodes.Status404NotFound,
                    Error = ex.Message
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "İstifadəçi gətirilərkən gözlənilməz xəta baş verdi.");
                return StatusCode(StatusCodes.Status500InternalServerError, new
                {
                    StatusCode = StatusCodes.Status500InternalServerError,
                    Error = "İstifadəçi gətirilərkən gözlənilməz xəta baş verdi!"
                });
            }
        }/// <summary>
         /// İstifadəçi öz profil məlumatlarını yeniləyir
         /// </summary>
        [Authorize(Roles = "User")]
        [HttpPut("edit-my-profile")]
        public async Task<IActionResult> EditMyProfile([FromBody] UpdateUserDto dto)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(new
                {
                    StatusCode = StatusCodes.Status400BadRequest,
                    Error = "Yanlış məlumat daxil edilib!"
                });
            }

            try
            {
                var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
                await _userService.EditUserAsync(userId, dto);

                return Ok(new
                {
                    StatusCode = StatusCodes.Status200OK,
                    Message = "Profil məlumatları uğurla yeniləndi."
                });
            }
            catch (GlobalAppException ex)
            {
                _logger.LogError(ex, "Profil yenilənərkən xəta baş verdi.");
                return BadRequest(new
                {
                    StatusCode = StatusCodes.Status400BadRequest,
                    Error = ex.Message
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Profil yenilənərkən gözlənilməz xəta baş verdi.");
                return StatusCode(StatusCodes.Status500InternalServerError, new
                {
                    StatusCode = StatusCodes.Status500InternalServerError,
                    Error = "Profil yenilənərkən gözlənilməz xəta baş verdi."
                });
            }
        }
        /// </summary>
        [AllowAnonymous]
        [HttpPost("forgot-password")]
        public async Task<IActionResult> ForgotPassword([FromBody] ForgotPasswordRequestDto dto)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(new
                {
                    StatusCode = StatusCodes.Status400BadRequest,
                    Error = "Yanlış daxiletmə məlumatı!"
                });
            }

            try
            {
                await _userService.SendResetPasswordLinkAsync(dto.Email);
                _logger.LogInformation("Password reset link requested for {Email}", dto.Email);

                return Ok(new
                {
                    StatusCode = StatusCodes.Status200OK,
                    Message = "Sıfırlama linki e-poçtunuza göndərildi."
                });
            }
            catch (GlobalAppException ex)
            {
                _logger.LogError(ex, "Şifrə sıfırlama linki göndərilərkən xəta baş verdi!");
                return BadRequest(new
                {
                    StatusCode = StatusCodes.Status400BadRequest,
                    Error = ex.Message
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Şifrə sıfırlama linki göndərilərkən gözlənilməz xəta baş verdi!");
                return StatusCode(StatusCodes.Status500InternalServerError, new
                {
                    StatusCode = StatusCodes.Status500InternalServerError,
                    Error = "Gözlənilməz xəta baş verdi. Zəhmət olmasa, yenidən cəhd edin!"
                });
            }
        }

        /// <summary>
        /// Maildən gələn linklə şifrəni yeniləyir
        /// </summary>
        [AllowAnonymous]
        [HttpPost("reset-password")]
        public async Task<IActionResult> ResetPassword([FromBody] ResetPasswordRequestDto dto)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(new
                {
                    StatusCode = StatusCodes.Status400BadRequest,
                    Error = "Yanlış daxiletmə məlumatı!"
                });
            }

            try
            {
                await _userService.ResetPasswordAsync(dto.Email, dto.Token, dto.NewPassword);

                return Ok(new
                {
                    StatusCode = StatusCodes.Status200OK,
                    Message = "Şifrə uğurla yeniləndi."
                });
            }
            catch (GlobalAppException ex)
            {
                _logger.LogError(ex, "Şifrə yenilənərkən xəta baş verdi!");
                return BadRequest(new
                {
                    StatusCode = StatusCodes.Status400BadRequest,
                    Error = ex.Message
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Şifrə yenilənərkən gözlənilməz xəta baş verdi!");
                return StatusCode(StatusCodes.Status500InternalServerError, new
                {
                    StatusCode = StatusCodes.Status500InternalServerError,
                    Error = "Gözlənilməz xəta baş verdi. Zəhmət olmasa, yenidən cəhd edin!"
                });
            }
        }/// <summary>
         /// İstifadəçi parolunu dəyişir
         /// </summary>
        [Authorize(Roles = "User")]
        [HttpPut("change-password")]
        public async Task<IActionResult> ChangePassword([FromBody] ChangePasswordDto dto)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(new
                {
                    StatusCode = StatusCodes.Status400BadRequest,
                    Error = "Yanlış məlumat daxil edilib!"
                });
            }

            try
            {
                var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
                await _userService.ChangePasswordAsync(userId, dto);

                return Ok(new
                {
                    StatusCode = StatusCodes.Status200OK,
                    Message = "Şifrə uğurla dəyişdirildi."
                });
            }
            catch (GlobalAppException ex)
            {
                _logger.LogError(ex, "Şifrə dəyişdirilərkən xəta baş verdi.");
                return BadRequest(new
                {
                    StatusCode = StatusCodes.Status400BadRequest,
                    Error = ex.Message
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Şifrə dəyişdirilərkən gözlənilməz xəta baş verdi.");
                return StatusCode(StatusCodes.Status500InternalServerError, new
                {
                    StatusCode = StatusCodes.Status500InternalServerError,
                    Error = "Gözlənilməz xəta baş verdi. Zəhmət olmasa, yenidən cəhd edin!"
                });
            }
        }



        [Authorize(Roles = "Admin")]
        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(string id)
        {
            try
            {
                var user = await _userService.GetUserAsync(id);
                return Ok(new
                {
                    StatusCode = StatusCodes.Status200OK,
                    Data = user
                });
            }
            catch (GlobalAppException ex)
            {
                _logger.LogError(ex, "İstifadəçi tapılmadı və ya uyğun rol yoxdur.");
                return NotFound(new
                {
                    StatusCode = StatusCodes.Status404NotFound,
                    Error = ex.Message
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "İstifadəçi gətirilərkən gözlənilməz xəta baş verdi.");
                return StatusCode(StatusCodes.Status500InternalServerError, new
                {
                    StatusCode = StatusCodes.Status500InternalServerError,
                    Error = "İstifadəçi gətirilərkən gözlənilməz xəta baş verdi!"
                });
            }
        }
    }
}
