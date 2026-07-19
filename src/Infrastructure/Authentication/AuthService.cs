using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;
using Application.DTOs;
using Application.Interfaces;
using Domain.Entities;
using Infrastructure.Data;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;

namespace Infrastructure.Authentication;

public class AuthService : IAuthService
{
    private readonly ApplicationDbContext _context;
    private readonly JwtSettings _settings;
    private readonly PasswordHasher<AppUser> _passwordHasher = new();

    public AuthService(ApplicationDbContext context, IOptions<JwtSettings> settings)
    {
        _context = context;
        _settings = settings.Value;
    }

    public async Task<TokenResponseDto?> LoginAsync(LoginRequestDto request)
    {
        var user = await _context.Users.FirstOrDefaultAsync(x => x.UserName == request.UserName);
        if (user == null || _passwordHasher.VerifyHashedPassword(user, user.PasswordHash, request.Password) == PasswordVerificationResult.Failed)
        {
            return null;
        }

        return await CreateTokensAsync(user);
    }

    public async Task<TokenResponseDto?> RefreshAsync(string refreshToken)
    {
        var token = await _context.RefreshTokens.Include(x => x.AppUser)
            .FirstOrDefaultAsync(x => x.Token == refreshToken && x.ExpiresOn > DateTime.UtcNow);
        if (token == null)
        {
            return null;
        }

        _context.RefreshTokens.Remove(token);
        await _context.SaveChangesAsync();
        return await CreateTokensAsync(token.AppUser);
    }

    private async Task<TokenResponseDto> CreateTokensAsync(AppUser user)
    {
        var accessTokenExpiresOn = DateTime.UtcNow.AddMinutes(_settings.AccessTokenMinutes);
        var accessToken = CreateAccessToken(user, accessTokenExpiresOn);
        var refreshToken = Convert.ToBase64String(RandomNumberGenerator.GetBytes(64));
        await _context.RefreshTokens.AddAsync(new RefreshToken
        {
            Token = refreshToken,
            AppUserId = user.Id,
            CreatedOn = DateTime.UtcNow,
            ExpiresOn = DateTime.UtcNow.AddDays(_settings.RefreshTokenDays)
        });
        await _context.SaveChangesAsync();
        return new TokenResponseDto
        {
            AccessToken = accessToken,
            RefreshToken = refreshToken,
            AccessTokenExpiresOn = accessTokenExpiresOn
        };
    }

    private string CreateAccessToken(AppUser user, DateTime expiresOn)
    {
        var claims = new[]
        {
            new Claim(ClaimTypes.Name, user.UserName),
            new Claim(ClaimTypes.Role, user.Role)
        };
        var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_settings.Key));
        var credentials = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);
        var token = new JwtSecurityToken(_settings.Issuer, _settings.Audience, claims, expires: expiresOn, signingCredentials: credentials);
        return new JwtSecurityTokenHandler().WriteToken(token);
    }
}
