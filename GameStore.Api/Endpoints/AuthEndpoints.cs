using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using GameStore.Api.Data;
using GameStore.Api.Dtos;
using GameStore.Api.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;

namespace GameStore.Api.Endpoints;

public static class AuthEndpoints
{
    public static void MapAuthEndpoints(this WebApplication app)
    {
        app.MapPost("/login", async (UserDto user, GameStoreContext dbContext,IConfiguration config) => 
        {
            var dbUser = await dbContext.Users.FirstOrDefaultAsync(u => u.Username == user.Username);

            if(dbUser is null || !BCrypt.Net.BCrypt.Verify(user.Password, dbUser.PasswordHash))
            {
                return Results.Unauthorized();
            }

            var claims = new[]
            {
                new Claim(ClaimTypes.Name,dbUser.Username),
                new Claim(ClaimTypes.Role,dbUser.Role)
            };

            var secretKey = config["Authentication:SecretKey"];
            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(secretKey!));
            var creds = new SigningCredentials(key,SecurityAlgorithms.HmacSha256);

            var token = new JwtSecurityToken(
                claims : claims,
                expires: DateTime.Now.AddHours(1),
                signingCredentials: creds
            );

            return Results.Ok(new {token = new JwtSecurityTokenHandler().WriteToken(token)});
        });

        app.MapPost("/register",async (UserRegistrationDto registration,GameStoreContext dbContext) =>
        {
            if(await dbContext.Users.AnyAsync(u => u.Username == registration.Username)){
                return Results.BadRequest("User already exist");
            }

            var user = new User
            {
                Username = registration.Username,
                Email = registration.Email,
                PasswordHash = BCrypt.Net.BCrypt.HashPassword(registration.Password),
                Role = "User"
            };

            dbContext.Users.Add(user);
            await dbContext.SaveChangesAsync();

            return Results.Ok("User Registered Successfuly");
        });
    }
}