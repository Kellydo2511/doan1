using BookingOderApi.Application.DTOs.Categories;
using BookingOderApi.Application.DTOs.Common;

namespace BookingOderApi.Application.Interfaces;

public interface ICategoryService
{
    Task<CategoryDto> CreateAsync(CreateCategoryRequestDto request, CancellationToken cancellationToken = default);
    Task<CategoryDto> UpdateAsync(int id, UpdateCategoryRequestDto request, CancellationToken cancellationToken = default);
    Task DeleteAsync(int id, CancellationToken cancellationToken = default);
    Task<CategoryDto> GetByIdAsync(int id, CancellationToken cancellationToken = default);
    Task<PagedResultDto<CategoryDto>> GetAllAsync(CategoryQueryDto query, CancellationToken cancellationToken = default);
}
