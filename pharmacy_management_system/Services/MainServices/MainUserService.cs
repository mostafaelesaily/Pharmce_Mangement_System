using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.Distributed;
using Microsoft.IdentityModel.JsonWebTokens;
using Microsoft.IdentityModel.Tokens;
using pharmacy_management_system.Data;
using pharmacy_management_system.Data.Models;
using pharmacy_management_system.Dtos;
using pharmacy_management_system.Repoes.IRepoes;
using pharmacy_management_system.Services.IServices;
namespace pharmacy_management_system.Services.MainServices
{
    public class MainUserService : IUserService
    {
        private readonly IRepo<AppUser> repo;
        private readonly IDistributedCache cache;
        private readonly AppDbContext context;
        private readonly UserManager<AppUser> userManager;
        private readonly IConfiguration configuration;
        public MainUserService(IRepo<AppUser> repo
            , IDistributedCache cache,
            AppDbContext context,
            UserManager<AppUser> userManager,
            IConfiguration configuration
            )
        {
            this.repo = repo;
            this.cache = cache;
            this.context = context;
            this.userManager = userManager;
            this.configuration = configuration;
        }



        public async Task<string> DeleteUser(string id)
        {
            var user = await userManager.FindByIdAsync(id);
            if (user == null) { return null; }
            await userManager.DeleteAsync(user);
            return "User Deleted Successfully";
        }

        public async Task<object> GenerateToken(AppUser appUser)
        {
            var claims = new List<Claim>()
            {
                new Claim(ClaimTypes.NameIdentifier , appUser.Id),
                new Claim(ClaimTypes.Email , appUser.Email),
                new Claim(ClaimTypes.Name , appUser.UserName),
                new Claim(System.IdentityModel.Tokens.Jwt.JwtRegisteredClaimNames.Jti , Guid.NewGuid().ToString())
            };
            var roles = await userManager.GetRolesAsync(appUser);
            foreach (var role in roles) 
            {
                claims.Add(new Claim(ClaimTypes.Role , role));
            }
            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(configuration["JWT:Key"]));
            var signkey = new SigningCredentials(key,SecurityAlgorithms.HmacSha256);
            var token = new JwtSecurityToken
            (
            issuer: configuration["JWT:Issuer"],
            audience : configuration["JWT:Audience"],
            claims: claims,
            expires: DateTime.UtcNow.AddHours(3),
            signingCredentials: signkey
            );     

            var _token =  new JwtSecurityTokenHandler().WriteToken(token);
            return _token;
        }

        public async Task<UserDto> GetUserById(string id)
        {
            var user = await userManager.FindByIdAsync(id);
            if (user == null) return null;
            var userDto = new UserDto
            {
                Id = user.Id,
                Name = user.UserName , 
                Email = user.Email ,
                phoneNumber = user.PhoneNumber ,
            };
            return userDto; 
        }

        public async Task<object> GetUsersAsync(int pageNum, int pageSize)
        {
            var allUsers = await context.Users.CountAsync();
            var allPages = (int)Math.Ceiling(allUsers / (double)pageSize);
            var cacheKey = $"User_Cache_PageSize{pageSize}_PageNum{pageNum}";
            var cacheData = await cache.GetStringAsync(cacheKey);

            List<UserDto> usersDto;

            if (cacheData != null)
            {
                usersDto = JsonSerializer.Deserialize<List<UserDto>>(cacheData) ?? new List<UserDto>();
            }
            else
            {
                var users = await repo.GetAllData(pageNum, pageSize);
                usersDto = users.Select(u => new UserDto
                {
                    Id = u.Id,
                    Name = u.UserName,
                    Email = u.Email,
                    phoneNumber = u.PhoneNumber
                }).ToList();

                var serializedData = JsonSerializer.Serialize(usersDto);
                var options = new DistributedCacheEntryOptions
                {
                    SlidingExpiration = TimeSpan.FromMinutes(5),
                    AbsoluteExpirationRelativeToNow = TimeSpan.FromHours(1)
                };
                await cache.SetStringAsync(cacheKey, serializedData, options);
            }

            var result = new
            {
                MetaData = new
                {
                    page = pageNum,
                    size = pageSize,
                    totalcount = allUsers,
                    hasnext = pageNum < allPages,
                    hasprev = pageNum > 1
                },
                Data = usersDto
            };

            return result;
        }

        public async Task<object> Login(LoginDto loginDto)
        {
            if (loginDto == null) { throw new ArgumentNullException(nameof(loginDto)); }
            var user = await userManager.FindByEmailAsync(loginDto.emailAddress);
            if (user == null) { throw new ArgumentNullException(nameof(loginDto.emailAddress)); }
            if (! await userManager.CheckPasswordAsync(user , loginDto.password))
            { throw new Exception("Invalid Email Or Password");  }
            var token = await GenerateToken(user);
            var RefreshToken = await GenrateRefreshToken();
            user.RefreshTokens.Add(RefreshToken);
            await userManager.UpdateAsync(user);

            return new
            {
                Token = token,
                RefreshToken = RefreshToken.Token,
                expireon = DateTime.UtcNow.AddHours(3)

            };
        }

        public Task<RefreshToken> GenrateRefreshToken()
        {
            var refreshToken =  new RefreshToken
            {
                Token = Convert.ToBase64String(RandomNumberGenerator.GetBytes(64)),
                CreatedOn = DateTime.UtcNow,
                ExpireOn = DateTime.UtcNow.AddDays(7)
            };
            return Task.FromResult(refreshToken);
        }

        public async Task<object> Register(SignUpDto signUpDto)
        {
            if (signUpDto == null) { throw new ArgumentNullException(nameof(signUpDto)); }
            var appuser = new AppUser
            {
                UserName = signUpDto.userName,
                PhoneNumber = signUpDto.phone,
                Email = signUpDto.emailAddress,

            };
            var result = await userManager.CreateAsync(appuser, signUpDto.password);
            if (!result.Succeeded)
            {
                var errors = string.Join(", ", result.Errors.Select(e => $"{e.Code}: {e.Description}"));
                throw new Exception(errors);
            }

            var AccessToken = await GenerateToken(appuser);
            var RefreshToken = await GenrateRefreshToken();
             appuser.RefreshTokens.Add(RefreshToken);
            await userManager.UpdateAsync(appuser);

            return new
            {
                Message = "User Registered Successfully",
                Accesstoken = AccessToken
                ,
                RefreshToken = RefreshToken.Token,
                ExpireOn = DateTime.UtcNow.AddHours(3)
            };
        }
        public async Task<AppUser> UpdateUser(string userId, UserDto userdto)
        {
            var user = await userManager.FindByIdAsync(userId);
            if (user == null)
                throw new Exception("User not found");

            if (user.Email != userdto.Email)
            {
                var existuser = await userManager.FindByEmailAsync(userdto.Email);
                if (existuser != null && existuser.Id != user.Id)
                    throw new Exception("Email already exists");

                user.Email = userdto.Email;
              
                user.EmailConfirmed = false;
            }
            user.UserName = userdto.Name;
            user.PhoneNumber = userdto.phoneNumber;

            var result = await userManager.UpdateAsync(user);
            if (!result.Succeeded)
                throw new Exception("Update failed");

            return user;
        }

        public async Task<object> changePassword(ChangePasswordDtos ChangePasswordDtos , string userId)
        {
           var user =  await userManager.FindByIdAsync (userId);
            if (user == null) throw new Exception("Not Authorized");
            var Result =  await userManager.ChangePasswordAsync
                (user , ChangePasswordDtos.oldPassword, ChangePasswordDtos.newPassword);
            if (!Result.Succeeded) return Result.Errors;
            return "Password Changed";
        }


        public async Task<object> HandleRefreshToken(RefreshTokenDto dto)
        {
            var user = await userManager.Users
                .Include(u => u.RefreshTokens)
                .FirstOrDefaultAsync(u =>
                    u.RefreshTokens.Any(t => t.Token == dto.Token));

            if (user == null)
                throw new Exception("Invalid refresh token");

            var oldToken = user.RefreshTokens
                .FirstOrDefault(t => t.Token == dto.Token);

            if (oldToken == null ||
                oldToken.ExpireOn < DateTime.UtcNow ||
                oldToken.RevokedOn != null)
                throw new Exception("Invalid refresh token");

            oldToken.RevokedOn = DateTime.UtcNow;

            var newAccessToken = await GenerateToken(user);
            var newRefreshToken = await GenrateRefreshToken();

            user.RefreshTokens.Add(newRefreshToken);
            await userManager.UpdateAsync(user);

            return new
            {
                AccessToken = newAccessToken,
                RefreshToken = newRefreshToken.Token
            };
        }

    }
}