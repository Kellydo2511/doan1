using BookingOderApi.Application.DTOs.Auth;

namespace BookingOderApi.Application.Interfaces;

public interface ITokenService
{
    AuthTokenDto GenerateToken(int userId, string username, string role);
}
