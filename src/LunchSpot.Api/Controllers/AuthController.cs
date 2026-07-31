
using LunchSpot.Core.DTOs.AuthDto;
using LunchSpot.Core.DTOs.Common;
using LunchSpot.Core.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace LunchSpot.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AuthController(IAuthService authService) : ControllerBase
{
  [AllowAnonymous]
  [HttpPost("login")]
  public async Task<IActionResult> Login(LoginRequestDto request, CancellationToken cancellationToken)
  {
    ApiResponseDto<AuthResultDto> result = await authService.LoginAsync(request.Email, request.Password, cancellationToken);
    
    if (!result.Success)
    {
      return BadRequest(result);
    }
    
    return Ok(result);
  }

  [AllowAnonymous]
  [HttpPost("logout")]
  public async Task<IActionResult> Logout(LogoutRequestDto request, CancellationToken cancellationToken)
  {
    ApiResponseDto<string> result = await authService.LogoutAsync(request.RefreshToken, cancellationToken);
    
    if (!result.Success)
    {
      return BadRequest(result);
    }
    
    return Ok(result);
  }
}
