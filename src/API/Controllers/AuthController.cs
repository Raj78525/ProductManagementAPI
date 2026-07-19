using API.Models;
using Application.DTOs;
using Application.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace API.Controllers;

[ApiController]
[Route("api/auth")]
public class AuthController : ControllerBase
{
    private readonly IAuthService _authService;

    public AuthController(IAuthService authService)
    {
        _authService = authService;
    }

    [AllowAnonymous]
    [HttpPost("login")]
    public async Task<ActionResult<TokenResponseDto>> Login(LoginRequestDto request)
    {
        var token = await _authService.LoginAsync(request);
        if (token == null)
        {
            return Unauthorized(new ErrorResponse { Status = 401, Message = "Invalid username or password" });
        }

        return Ok(token);
    }

    [AllowAnonymous]
    [HttpPost("refresh")]
    public async Task<ActionResult<TokenResponseDto>> Refresh(RefreshTokenRequestDto request)
    {
        var token = await _authService.RefreshAsync(request.RefreshToken);
        if (token == null)
        {
            return Unauthorized(new ErrorResponse { Status = 401, Message = "Invalid or expired refresh token" });
        }

        return Ok(token);
    }
}
