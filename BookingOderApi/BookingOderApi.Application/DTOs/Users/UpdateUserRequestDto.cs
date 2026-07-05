namespace BookingOderApi.Application.DTOs.Users;

public class UpdateUserRequestDto
{
    public string FullName { get; set; } = string.Empty;
    public string Username { get; set; } = string.Empty;
    public int RoleId { get; set; }
}
