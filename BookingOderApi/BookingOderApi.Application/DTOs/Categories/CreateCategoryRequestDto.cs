namespace BookingOderApi.Application.DTOs.Categories;

public class CreateCategoryRequestDto
{
    public string Name { get; set; } = string.Empty;
    public bool IsActive { get; set; } = true;
}
