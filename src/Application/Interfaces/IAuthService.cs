using Application.DTOs;

namespace Application.Interfaces;

public interface IAuthService
{
    Task<TokenResponseDto?> LoginAsync(LoginRequestDto request);
    Task<TokenResponseDto?> RefreshAsync(string refreshToken);
}
