namespace BookingOderApi.Application.Constants;

public static class AppRoles
{
    public const string Admin = "Admin";
    public const string Manager = "Manager";
    public const string Staff = "Staff";
}

public static class JwtClaimTypes
{
    public const string UserId = "UserId";
    public const string Username = "Username";
    public const string Role = "Role";
}
