
using EStore.Entities;
using EStore.Interfaces;
using EStore.Models;
using LinqToDB;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using EStore.Utility;

namespace EStore.Services;

public class AuthRepository : IAuthRepository
{

    private readonly IAltDataContext _dataContext;
    private readonly IConfiguration _configuration;
    private readonly ILogRepository _logger;
    public AuthRepository(IAltDataContext dataContext, IConfiguration configuration, ILogRepository logger)
    {
        _dataContext = dataContext;
        _configuration = configuration;
        _logger = logger;
    }

    public async Task<Response> Login(string email, string password)
    {
        var user = _dataContext.Users.FirstOrDefault(u => u.Email == email);
        if (user == null)
        {
            return new Response { Success = false, Error = "User is null" };
        }
        if (Helper.VerifyPassword(password, user.Password))
        {
            return new Response { Success = true, Data = await GenerateJwtToken(user) };
        }
        return new Response { Success = false, Error = "Invalid Credentials" };

    }

    public async Task<Response> SignUp(string username, string email, string password, string confirmPassword)
    {

        if (password != confirmPassword)
        {
            return new Response { Success = false, Error = "Passwords do not match" };
        }

        var userExists = await _dataContext.Users.FirstOrDefaultAsync(m => m.Email == email);

        if (userExists != null)
        {
            return new Response { Success = false, Error = "User with that email already exists" };
        }

        UserEntity userEntity = new UserEntity();

        userEntity.SignUp(username, email, password);
        userEntity.SignUpDate = DateTime.UtcNow;

        var customerRole = await _dataContext.Roles.FirstOrDefaultAsync(m => m.Role == "Customer");
        Console.WriteLine("Role for cusotmer in db : ",customerRole);
        userEntity.RoleId = customerRole?.Id;

        try
        {
            await _dataContext.InsertAsync(userEntity);
        }
        catch (Exception ex)
        {
            return new Response { Success = false, Error = ex.Message };
        }

        return new Response { Success = true };

    }
    public async Task SeedRolesAsync()
    {
         await EnsureRoleExists();
    }
    private async Task EnsureRoleExists()
    {
        // Check if the role exists in the database
        var roleCount = await _dataContext.Roles.CountAsync();

        if (roleCount != 2)
        {
            var rolesToInsert = new List<RoleEntity>
              {
                  new RoleEntity { Role = "Customer" },
                  new RoleEntity { Role = "Admin" }
              };
            Console.WriteLine("Adding Roles");

            await _dataContext.BulkCopyAsync(rolesToInsert);
            Console.WriteLine("Added Roles");

        }

    }

    public string GetRole(string email)
    {
        var user = _dataContext.Users.FirstOrDefault(m => m.Email == email);
        if (user == null)
        {
            return "";
        }
        var role = _dataContext.Roles.FirstOrDefault(m => m.Id == user.RoleId);
        return role.Role ?? "";
    }
    public async Task<string> GenerateJwtToken(object user)
    {
        if (user is UserEntity appUser)
        {
            var userClaims = new List<Claim>
            {
        new Claim("userId", appUser.Id.ToString()),
        new Claim("userName", appUser.UserName),
        new Claim("email", appUser.Email),
        new Claim(ClaimTypes.Email, appUser.Id.ToString()),
        };


            var role = GetRole(appUser.Email);

            if (role != null)
            {
                userClaims.Add(new Claim("role", role));
                userClaims.Add(new Claim(ClaimTypes.Role, role));
            }

            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_configuration["ApiResponse:SecretKey"]));
            var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

            var token = new JwtSecurityToken(
                claims: userClaims,
                expires: DateTime.UtcNow.AddHours(3),
                signingCredentials: creds);

            return new JwtSecurityTokenHandler().WriteToken(token);
        }
        else
        {
            return "";
        }

    }

    public async Task<Response> ResetPassword(string email, string password)
    {
        try
        {

            var user = _dataContext.Users.FirstOrDefault(u => u.Email == email);
            if (user == null)
            {
                return new Response { Success = false, Error = "No Account Registered With That Email" };
            }
            if (string.IsNullOrEmpty(password) || password.Length < 8)
            {
                return new Response { Success = false, Error = "Password should be at least 8 characters long.\nPassword should contain a number" };
            }
            user.HashPassword(password);
            await _dataContext.UpdateAsync(user);
            return new Response();
        }
        catch (Exception ex)
        {
            await _logger.LogAsync(ex.ToString());
            return new Response { Error = ex.Message, Success = false };
        }
    }

    public async Task<bool> UserExists(string email)
    {
        return await _dataContext.Users.AnyAsync(u => u.Email == email);
    }
}
