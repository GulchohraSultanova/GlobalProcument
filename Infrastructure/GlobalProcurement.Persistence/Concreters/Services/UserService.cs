using AutoMapper;
using GlobalProcurement.Application.Absrtacts.Services;
using GlobalProcurement.Application.Abstracts.Services;
using GlobalProcurement.Application.Dtos.Account;
using GlobalProcurement.Application.Dtos.User;
using GlobalProcurement.Application.GlobalAppException;
using GlobalProcurement.Domain.Entities;
using GlobalProcurement.Domain.HelperEntities;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading.Tasks;

namespace GlobalProcurement.Persistence.Concreters.Services
{
    public class UserService : IUserService
    {
        private readonly UserManager<Admin> _userManager;
        private readonly SignInManager<Admin> _signInManager;
        private readonly RoleManager<IdentityRole> _roleManager;
        private readonly IMapper _mapper;
        private readonly ITokenService _tokenService;
        private readonly ILogger<UserService> _logger;
        private readonly IMailService _mailService;

        // Default dəyərlər (istəsən appsettings-dən də gətirə bilərsən)
        private const string DEFAULT_RESET_PAGE_URL = "https://globalservices.az/reset-password";
        private const string DEFAULT_LOGO_URL = "https://i.ibb.co/rK8QSYZh/logo.png";
        private const string DEFAULT_ILLUSTRATION_URL = "https://i.ibb.co/GQtkwmYn/push.png";

        public UserService(
            UserManager<Admin> userManager,
            SignInManager<Admin> signInManager,
            RoleManager<IdentityRole> roleManager,
            IMapper mapper,
            ITokenService tokenService,
            ILogger<UserService> logger,
            IMailService mailService // ❗ null qəbul etmirik
        )
        {
            _userManager = userManager;
            _signInManager = signInManager;
            _roleManager = roleManager;
            _mapper = mapper;
            _tokenService = tokenService;
            _logger = logger;
            _mailService = mailService ?? throw new ArgumentNullException(nameof(mailService));
        }

        public async Task RegisterUserAsync(CreateUserDto createUserDto)
        {
            var admin = _mapper.Map<Admin>(createUserDto);

            var existingUser = await _userManager.FindByEmailAsync(createUserDto.Email);
            if (existingUser != null)
                throw new GlobalAppException("Bu e-poçt ilə artıq bir istifadəçi mövcuddur!");

            var result = await _userManager.CreateAsync(admin, createUserDto.Password);
            if (!result.Succeeded)
                throw new GlobalAppException($"İstifadəçi yaradılmadı: {string.Join(", ", result.Errors.Select(e => e.Description))}");

            var roleExists = await _roleManager.RoleExistsAsync("User");
            if (!roleExists)
                await _roleManager.CreateAsync(new IdentityRole("User"));

            await _userManager.AddToRoleAsync(admin, "User");
        }

        public async Task<TokenResponseDto> LoginUserAsync(LoginUserDto dto)
        {
            try
            {
                var user = await _userManager.Users
                    .Where(u => u.Email == dto.Email)
                    .FirstOrDefaultAsync();

                if (user == null)
                    throw new GlobalAppException("Daxil edilən email ilə user tapılmadı.");

                var isPasswordValid = await _userManager.CheckPasswordAsync(user, dto.Password);
                if (!isPasswordValid)
                    throw new GlobalAppException("Şifrə yalnışdır.");

                var roles = await _userManager.GetRolesAsync(user);
                if (!roles.Any(r => r == "User"))
                    throw new GlobalAppException("Giriş rədd edildi! Yalnız User daxil ola bilər.");

                var userRole = roles.First();
                return _tokenService.CreateToken(user, userRole);
            }
            catch (GlobalAppException ex)
            {
                _logger.LogError(ex, ex.Message);
                throw;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "İstifadəçi daxil edilərkən bir səhv baş verdi");
                throw new GlobalAppException("İstifadəçi daxil edilərkən gözlənilməz bir səhv baş verdi", ex);
            }
        }

        public async Task<List<GetUserDto>> GetAllUserAsync()
        {
            var allUsers = await _userManager.Users.ToListAsync();
            var userDtos = new List<GetUserDto>();

            foreach (var user in allUsers)
            {
                var roles = await _userManager.GetRolesAsync(user);
                if (roles.Contains("User"))
                    userDtos.Add(_mapper.Map<GetUserDto>(user));
            }

            return userDtos;
        }

        public async Task EditUserAsync(string userId, UpdateUserDto dto)
        {
            var user = await _userManager.Users.FirstOrDefaultAsync(u => u.Id == userId)
                ?? throw new GlobalAppException("User not found.");

            var roles = await _userManager.GetRolesAsync(user);
            if (!roles.Contains("User"))
                throw new GlobalAppException("This user does not have the 'User' role.");

            user.Name = dto.Name ?? user.Name;
            user.Surname = dto.Surname ?? user.Surname;
            user.PhoneNumber = dto.PhoneNumber ?? user.PhoneNumber;

            var result = await _userManager.UpdateAsync(user);
            if (!result.Succeeded)
                throw new GlobalAppException($"User update failed: {string.Join(", ", result.Errors.Select(e => e.Description))}");
        }

        public async Task<GetUserDto> GetUserAsync(string userId)
        {
            var user = await _userManager.Users.FirstOrDefaultAsync(u => u.Id == userId)
                ?? throw new GlobalAppException("İstifadəçi tapılmadı.");

            var roles = await _userManager.GetRolesAsync(user);
            if (!roles.Contains("User"))
                throw new GlobalAppException("Bu istifadəçi 'User' roluna sahib deyil.");

            return _mapper.Map<GetUserDto>(user);
        }

        // =========================
        // ✅ ŞİFRƏ SIFIRLAMA LINKİ GÖNDƏR
        // =========================
        public async Task SendResetPasswordLinkAsync(string email, string? resetPageBaseUrl = null)
        {
            if (string.IsNullOrWhiteSpace(email))
                throw new GlobalAppException("E-poçt tələb olunur!");

            var user = await _userManager.FindByEmailAsync(email);
            if (user == null)
                throw new GlobalAppException("Daxil edilən e-poçt ilə istifadəçi tapılmadı.");

            var roles = await _userManager.GetRolesAsync(user);
            if (!roles.Contains("User"))
                throw new GlobalAppException("Bu istifadəçi 'User' roluna sahib deyil.");

            var token = await _userManager.GeneratePasswordResetTokenAsync(user);
            var encodedToken = WebUtility.UrlEncode(token);
            var encodedEmail = WebUtility.UrlEncode(email);

            var baseUrl = string.IsNullOrWhiteSpace(resetPageBaseUrl)
                ? DEFAULT_RESET_PAGE_URL
                : resetPageBaseUrl.TrimEnd('/');

            var resetLink = $"{baseUrl}?token={encodedToken}&email={encodedEmail}";

            // HTML-i doldur
            var html = BuildResetPasswordEmailHtml(
                resetLink: resetLink,
                logoUrl: DEFAULT_LOGO_URL,
                illustrationUrl: DEFAULT_ILLUSTRATION_URL
            );

            var mailRequest = new MailRequest
            {
                ToEmail = email,
                Subject = "Şifrə sıfırlama bağlantınız",
                Body = html
            };

            await _mailService.SendEmailAsync(mailRequest);
            _logger.LogInformation("Password reset link generated for {Email}", email);
        }

        // =========================
        // ✅ ŞİFRƏNİ YENİLƏ
        // =========================
        public async Task ChangePasswordAsync(string userId, ChangePasswordDto dto)
        {
            if (string.IsNullOrWhiteSpace(dto.OldPassword) || string.IsNullOrWhiteSpace(dto.NewPassword))
                throw new GlobalAppException("Köhnə və yeni şifrə tələb olunur!");

            var user = await _userManager.FindByIdAsync(userId);
            if (user == null)
                throw new GlobalAppException("İstifadəçi tapılmadı!");

            var roles = await _userManager.GetRolesAsync(user);
            if (!roles.Contains("User"))
                throw new GlobalAppException("Bu istifadəçi 'User' roluna sahib deyil!");

            var result = await _userManager.ChangePasswordAsync(user, dto.OldPassword, dto.NewPassword);

            if (!result.Succeeded)
                throw new GlobalAppException($"Şifrə dəyişdirilə bilmədi: {string.Join(", ", result.Errors.Select(e => e.Description))}");
        }

        public async Task ResetPasswordAsync(string email, string token, string newPassword)
        {
            if (string.IsNullOrWhiteSpace(email) || string.IsNullOrWhiteSpace(token))
                throw new GlobalAppException("E-poçt və token tələb olunur!");

            var user = await _userManager.FindByEmailAsync(email);
            if (user == null)
                throw new GlobalAppException("İstifadəçi tapılmadı.");

            var roles = await _userManager.GetRolesAsync(user);
            if (!roles.Contains("User"))
                throw new GlobalAppException("Bu istifadəçi 'User' roluna sahib deyil.");

            var decodedToken = WebUtility.UrlDecode(token);
            var result = await _userManager.ResetPasswordAsync(user, decodedToken, newPassword);

            if (!result.Succeeded)
                throw new GlobalAppException($"Şifrə dəyişdirilə bilmədi: {string.Join(", ", result.Errors.Select(e => e.Description))}");
        }

        // =========================
        // ✅ HTML ŞABLON – placeholder-ları doldururuq
        // =========================
        private static string BuildResetPasswordEmailHtml(string resetLink, string logoUrl, string illustrationUrl)
        {
            var template = @"<!DOCTYPE html>
<html lang=""az"">
<head>
  <meta charset=""utf-8"">
  <meta name=""x-apple-disable-message-reformatting"">
  <meta name=""viewport"" content=""width=device-width, initial-scale=1.0"">
  <title>Şifrə sıfırlama</title>
</head>
<body style=""margin:0; padding:0; background:#f5f7fb;"">
  <!-- Preheader -->
  <div style=""display:none; max-height:0; overflow:hidden; opacity:0;"">Şifrənizi yeniləmək üçün bağlantı.</div>

  <table role=""presentation"" width=""100%"" cellspacing=""0"" cellpadding=""0"">
    <tr>
      <td align=""center"" style=""padding:24px"">
        <table role=""presentation"" cellpadding=""0"" cellspacing=""0"" width=""600"" style=""max-width:600px; width:100%; background:#ffffff; border-radius:12px; overflow:hidden; border:1px solid #e6e9f2;"">
          <!-- Header -->
          <tr>
            <td style=""padding:20px 24px;"">
              <img src=""{{LOGO_URL}}"" width=""125"" alt=""Global Procurement Services"" style=""display:block; border:0; outline:none;"">
            </td>
          </tr>

          <!-- Blue divider -->
          <tr><td style=""height:6px; background:#2b5aa7;""></td></tr>

          <!-- Illustration -->
          <tr>
            <td align=""center"" style=""padding:28px 24px 8px;"">
              <img src=""{{ILLUSTRATION_URL}}"" width=""200"" alt="""" style=""display:block; width:200px; max-width:80%; height:auto; border:0; outline:none;"">
            </td>
          </tr>

          <!-- Title -->
          <tr>
            <td style=""padding:8px 24px 0; font:500 20px/1.3 -apple-system,Segoe UI,Roboto,Arial,Helvetica,sans-serif; color:#000; padding-top:24px"">
              Şifrə sıfırlama bağlantınız
            </td>
          </tr>

          <!-- Body -->
          <tr>
            <td style=""padding:12px 24px 20px; font:400 14px/1.6 -apple-system,Segoe UI,Roboto,Arial,Helvetica,sans-serif; color:#636363;"">
              Yeni şifrə təyin etmək üçün aşağıdakı düyməyə klikləyin. Əgər bu tələbi siz göndərməmisinizsə, bu e-poçtu nəzərə almayın.
            </td>
          </tr>

          <!-- Button -->
          <tr>
            <td align=""left"" style=""padding:0 24px 24px;"">
              <a href=""{{RESET_LINK}}"" target=""_blank""
                 style=""display:inline-block; text-decoration:none; background:#2b5aa7; color:#ffffff; font:600 14px/1 -apple-system,Segoe UI,Roboto,Arial,Helvetica,sans-serif; padding:14px 22px; border-radius:8px;"">
                Şifrəni yenilə
              </a>
            </td>
          </tr>

          <!-- Fallback link -->
          <tr>
            <td style=""padding:0 24px 28px; font:400 12px/1.6 -apple-system,Segoe UI,Roboto,Arial,Helvetica,sans-serif; color:#6b7280; word-break:break-word;"">
              Düymə açılmırsa, bu linki brauzerdə açın:<br>
              <a href=""{{RESET_LINK}}"" target=""_blank"" style=""color:#2b5aa7; text-decoration:underline;"">{{RESET_LINK}}</a>
            </td>
          </tr>

          <!-- Footer -->
          <tr>
            <td style=""padding:16px 24px 24px; font:400 12px/1.6 -apple-system,Segoe UI,Roboto,Arial,Helvetica,sans-serif; color:#9aa3af; border-top:1px solid #eef1f6;"">
              Bu bildiriş avtomatik yaradılıb. Suallar üçün: support@globalprocurementservices.com
            </td>
          </tr>
        </table>

        <div style=""font:400 11px/1.6 -apple-system,Segoe UI,Roboto,Arial,Helvetica,sans-serif; color:#9aa3af; padding:16px 8px;"">
          © 2025 Global Procurement Services. Bütün hüquqlar qorunur.
        </div>
      </td>
    </tr>
  </table>
</body>
</html>";

            return template
                .Replace("{{RESET_LINK}}", resetLink)
                .Replace("{{LOGO_URL}}", logoUrl)
                .Replace("{{ILLUSTRATION_URL}}", illustrationUrl);
        }
    }
}
