using Web_API_for_Contacts_2._0.Dtos;

namespace Web_API_for_Contacts_2._0.Services;

public interface IAuthService
{
    Task<(AuthResponseDto? Response, string? ErrorMessage)> RegisterAsync(RegisterDto input, CancellationToken ct = default);
    Task<AuthResponseDto?> LoginAsync(LoginDto input, CancellationToken ct = default);
}
