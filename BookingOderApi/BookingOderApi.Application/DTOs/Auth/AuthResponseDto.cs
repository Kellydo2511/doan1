namespace BookingOderApi.Application.DTOs.Auth;

public class AuthResponseDto
{
    public AuthTokenDto Auth { get; set; } = new();
    public UserDto User { get; set; } = new();
}
