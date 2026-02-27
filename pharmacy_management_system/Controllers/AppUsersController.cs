using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using pharmacy_management_system.Dtos;
using pharmacy_management_system.Services.IServices;

namespace pharmacy_management_system.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AppUsersController : ControllerBase
    {
        private readonly IUserService _userService;

        public AppUsersController(IUserService userService)
        {
            _userService = userService;
        }

        // ================= USERS =================

        [HttpGet("[action]")]
        public async Task<IActionResult> GetAllUsers(int PageNum, int PageSize)
        {
            var result = await _userService.GetUsersAsync(PageNum, PageSize);
            return Ok(result);
        }

        [HttpGet("[action]")]
        public async Task<IActionResult> GetUser(string id)
        {
            var user = await _userService.GetUserById(id);
            if (user == null) return NotFound();
            return Ok(user);
        }

        [HttpDelete("[action]")]
        public async Task<IActionResult> DeleteUser(string id)
        {
            var user = await _userService.DeleteUser(id);
            if (user == null) return NotFound();
            return Ok(user);
        }

        // ================= AUTH =================

        [HttpPost("[action]")]
        public async Task<IActionResult> Register(SignUpDto dto)
        {
            var result = await _userService.Register(dto);
            return Ok(result);
        }

        [HttpPost("[action]")]
        public async Task<IActionResult> Login(LoginDto dto)
        {
            var result = await _userService.Login(dto);
            return Ok(result);
        }

        // ================= PROFILE =================

        [Authorize]
        [HttpPut("[action]")]
        public async Task<IActionResult> UpdateUser(UserDto dto)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            var result = await _userService.UpdateUser(userId, dto);
            return Ok(result);
        }

        [Authorize]
        [HttpPost("[action]")]
        public async Task<IActionResult> ChangePassword(ChangePasswordDtos dto)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            var result = await _userService.changePassword(dto, userId);
            return Ok(result);
        }

        // ================= TOKENS =================

        [HttpPost("[action]")]
        public async Task<IActionResult> RefreshToken(RefreshTokenDto dto)
        {
            var result = await _userService.HandleRefreshToken(dto);
            return Ok(result);
        }
    }
}
