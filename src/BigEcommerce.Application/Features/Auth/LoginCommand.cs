using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using BigEcommerce.Infrastructure;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;
using JwtRegisteredClaimNames = Microsoft.IdentityModel.JsonWebTokens.JwtRegisteredClaimNames;

namespace BigEcommerce.Application.Features.Auth;

public sealed record LoginCommand(string Email, string Password) : IRequest<LoginResult>;

public sealed record LoginResult(string Token, string Role);

public sealed class LoginHandler(AppDbContext db, IConfiguration config) : IRequestHandler<LoginCommand, LoginResult>
{
    public async Task<LoginResult> Handle(LoginCommand request, CancellationToken ct)
    {
        var user = await db.Users.FirstOrDefaultAsync(u => u.Email == request.Email && u.Password == request.Password,
            ct);
        if (user is null) throw new UnauthorizedAccessException();

        var key = config["Jwt:Key"] ?? "dev-secret-key-change-me";
        var creds = new SigningCredentials(new SymmetricSecurityKey(Encoding.UTF8.GetBytes(key)),
            SecurityAlgorithms.HmacSha256);

        var claims = new[]
        {
            new Claim(JwtRegisteredClaimNames.Sub, user.Email),
            new Claim(ClaimTypes.Role, user.Role.ToString()),
            new Claim("uid", user.Id.ToString())
        };

        var token = new JwtSecurityToken(claims: claims, expires: DateTime.UtcNow.AddHours(2),
            signingCredentials: creds);
        var jwt = new JwtSecurityTokenHandler().WriteToken(token);
        return new LoginResult(jwt, user.Role.ToString());
    }
}