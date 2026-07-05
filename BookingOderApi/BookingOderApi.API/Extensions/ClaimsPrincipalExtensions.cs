using System.Security.Claims;
using BookingOderApi.Application.Constants;
using BookingOderApi.Application.Exceptions;

namespace BookingOderApi.API.Extensions;

public static class ClaimsPrincipalExtensions
{
    public static int GetUserId(this ClaimsPrincipal user)
    {
        var userIdValue = user.FindFirstValue(JwtClaimTypes.UserId)
            ?? user.FindFirstValue(ClaimTypes.NameIdentifier);

        if (string.IsNullOrWhiteSpace(userIdValue) || !int.TryParse(userIdValue, out var userId))
        {
            throw new UnauthorizedException("Invalid token.");
        }

        return userId;
    }

    public static string GetRole(this ClaimsPrincipal user)
    {
        return user.FindFirstValue(JwtClaimTypes.Role)
            ?? user.FindFirstValue(ClaimTypes.Role)
            ?? string.Empty;
    }
}
