using Microsoft.AspNetCore.Mvc;
using Web_API_for_Contacts_2._0.Dtos;
using Web_API_for_Contacts_2._0.Services;

namespace Web_API_for_Contacts_2._0.Controllers;

[Route("api/auth")]
[ApiController]
public class AuthController(IAuthService authService) : ControllerBase
{
    private readonly IAuthService _authService = authService;

    [HttpPost("register")]
    public async Task<ActionResult<AuthResponseDto>> Register(
        [FromBody] RegisterDto input,
        CancellationToken ct)
    {
        var (response, errorMessage) = await _authService.RegisterAsync(input, ct);

        if (errorMessage is not null)
            return Conflict(new { message = errorMessage });

        return Ok(response);
    }

    [HttpPost("login")]
    public async Task<ActionResult<AuthResponseDto>> Login(
        [FromBody] LoginDto input,
        CancellationToken ct)
    {
        var response = await _authService.LoginAsync(input, ct);

        if (response is null)
            return Unauthorized(new { message = "Invalid email or password." });

        return Ok(response);
    }
}
