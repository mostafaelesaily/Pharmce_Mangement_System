using Microsoft.AspNetCore.JsonPatch;
using pharmacy_management_system.Data.Models;
using pharmacy_management_system.Dtos;

namespace pharmacy_management_system.Services.IServices
{
    public interface IUserService
    {
        Task<object> GetUsersAsync(int PageNum, int PageSize);
        Task<UserDto> GetUserById (string id);
        Task<AppUser> UpdateUser(string userId , UserDto userdto);
        Task<string> DeleteUser(string id);
        Task<object> GenerateToken(AppUser appUser);
        Task<RefreshToken> GenrateRefreshToken();
        Task<object> Register(SignUpDto signUpDto);
        Task<object> Login(LoginDto loginDto);

        Task<object> changePassword(ChangePasswordDtos ChangePasswordDtos , string userId);

        Task<object> HandleRefreshToken(RefreshTokenDto refreshTokenDto);

    }
} 
