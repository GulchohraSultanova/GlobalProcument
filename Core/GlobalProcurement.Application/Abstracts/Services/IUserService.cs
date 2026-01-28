using GlobalProcurement.Application.Dtos.Account;
using GlobalProcurement.Application.Dtos.User;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GlobalProcurement.Application.Abstracts.Services
{
    public interface IUserService
    {
        Task RegisterUserAsync(CreateUserDto createUserDto);
        Task<TokenResponseDto> LoginUserAsync(LoginUserDto loginDto);

        Task<GetUserDto> GetUserAsync(string userId);
        Task ChangePasswordAsync(string userId, ChangePasswordDto dto);
        Task<List<GetUserDto>> GetAllUserAsync();
        Task EditUserAsync(string userId, UpdateUserDto dto);
        Task ResetPasswordAsync(string email, string token, string newPassword);
        Task SendResetPasswordLinkAsync(string email, string? resetPageBaseUrl = null);
    }
}
