using BookingOderApi.Application.DTOs.Common;
using BookingOderApi.Application.DTOs.Products;

namespace BookingOderApi.Application.Interfaces;

public interface IProductService
{
    Task<ProductDto> CreateAsync(CreateProductRequestDto request, CancellationToken cancellationToken = default);
    Task<ProductDto> UpdateAsync(int id, UpdateProductRequestDto request, CancellationToken cancellationToken = default);
    Task DeleteAsync(int id, CancellationToken cancellationToken = default);
    Task<ProductDto> GetByIdAsync(int id, CancellationToken cancellationToken = default);
    Task<PagedResultDto<ProductDto>> GetAllAsync(ProductQueryDto query, CancellationToken cancellationToken = default);
}
