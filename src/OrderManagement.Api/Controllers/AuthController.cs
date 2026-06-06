using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;
using OrderManagement.Api.Contracts;
using OrderManagement.Application.Abstractions.Authentication;
using OrderManagement.Infrastructure.Authentication;

namespace OrderManagement.Api.Controllers;

[ApiController]
[Route("auth")]
public sealed class AuthController : ControllerBase
{
    private const string FixedEmail = "dev@martech.com";
    private const string FixedPassword = "Senha@123";

    private readonly IJwtTokenService _jwtTokenService;
    private readonly JwtOptions _jwtOptions;

    public AuthController(IJwtTokenService jwtTokenService, IOptions<JwtOptions> jwtOptions)
    {
        _jwtTokenService = jwtTokenService;
        _jwtOptions = jwtOptions.Value;
    }

    [HttpPost("login")]
    [ProducesResponseType(typeof(LoginResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status401Unauthorized)]
    public IActionResult Login([FromBody] LoginRequest request)
    {
        if (!string.Equals(request.Email, FixedEmail, StringComparison.OrdinalIgnoreCase) || request.Password != FixedPassword)
        {
            return Unauthorized(new ErrorResponse("Invalid credentials", Array.Empty<string>()));
        }

        var token = _jwtTokenService.GenerateToken(request.Email);
        return Ok(new LoginResponse(token, "Bearer", _jwtOptions.ExpirationMinutes));
    }
}
