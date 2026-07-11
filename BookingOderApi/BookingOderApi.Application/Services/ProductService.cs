using AutoMapper;
using BookingOderApi.Application.Common;
using BookingOderApi.Application.DTOs.Common;
using BookingOderApi.Application.DTOs.Products;
using BookingOderApi.Application.Exceptions;
using BookingOderApi.Application.Interfaces;
using BookingOderApi.Domain.Entities;

namespace BookingOderApi.Application.Services;

public class ProductService : IProductService
{
    private readonly IProductRepository _productRepository;
    private readonly ICategoryRepository _categoryRepository;
    private readonly IMapper _mapper;

    public ProductService(
        IProductRepository productRepository,
        ICategoryRepository categoryRepository,
        IMapper mapper)
    {
        _productRepository = productRepository;
        _categoryRepository = categoryRepository;
        _mapper = mapper;
    }

    public async Task<ProductDto> CreateAsync(CreateProductRequestDto request, CancellationToken cancellationToken = default)
    {
        await EnsureCategoryExistsAsync(request.CategoryId, cancellationToken);

        var product = new Product
        {
            Name = request.Name.Trim(),
            Price = request.Price,
            Description = request.Description?.Trim(),
            Image = request.ImageUrl?.Trim(),
            Quantity = request.Stock,
            CategoryId = request.CategoryId,
            IsActive = request.IsActive,
            CreatedAt = DateTime.UtcNow
        };

        var createdProduct = await _productRepository.AddAsync(product, cancellationToken);
        var result = await _productRepository.GetByIdAsync(createdProduct.Id, cancellationToken);

        return _mapper.Map<ProductDto>(result!);
    }

    public async Task<ProductDto> UpdateAsync(int id, UpdateProductRequestDto request, CancellationToken cancellationToken = default)
    {
        var product = await _productRepository.GetByIdAsync(id, cancellationToken);

        if (product is null)
        {
            throw new NotFoundException("Product not found.");
        }

        await EnsureCategoryExistsAsync(request.CategoryId, cancellationToken);

        product.Name = request.Name.Trim();
        product.Price = request.Price;
        product.Description = request.Description?.Trim();
        product.Image = request.ImageUrl?.Trim();
        product.Quantity = request.Stock;
        product.CategoryId = request.CategoryId;
        product.IsActive = request.IsActive;
        product.UpdatedAt = DateTime.UtcNow;

        await _productRepository.UpdateAsync(product, cancellationToken);

        var updatedProduct = await _productRepository.GetByIdAsync(id, cancellationToken);

        return _mapper.Map<ProductDto>(updatedProduct!);
    }

    public async Task DeleteAsync(int id, CancellationToken cancellationToken = default)
    {
        var product = await _productRepository.GetByIdAsync(id, cancellationToken);

        if (product is null)
        {
            throw new NotFoundException("Product not found.");
        }

        if (await _productRepository.HasOrderDetailsAsync(id, cancellationToken))
        {
            throw new ApiException("Cannot delete product because it has associated orders.", 400);
        }

        await _productRepository.DeleteAsync(product, cancellationToken);
    }

    public async Task<ProductDto> GetByIdAsync(int id, CancellationToken cancellationToken = default)
    {
        var product = await _productRepository.GetByIdAsync(id, cancellationToken);

        if (product is null)
        {
            throw new NotFoundException("Product not found.");
        }

        return _mapper.Map<ProductDto>(product);
    }

    public async Task<PagedResultDto<ProductDto>> GetAllAsync(ProductQueryDto query, CancellationToken cancellationToken = default)
    {
        if (query.CategoryId.HasValue)
        {
            await EnsureCategoryExistsAsync(query.CategoryId.Value, cancellationToken);
        }

        var (items, totalCount) = await _productRepository.GetPagedAsync(
            query.Search,
            query.CategoryId,
            query.SortBy,
            query.SortDirection,
            query.Page,
            query.PageSize,
            query.OnlyAvailable,
            cancellationToken);

        var totalPages = totalCount == 0
            ? 0
            : (int)Math.Ceiling(totalCount / (double)query.PageSize);

        var mappedItems = _mapper.Map<IReadOnlyList<ProductDto>>(items);

        foreach (var product in mappedItems)
        {
            SanitizeProductForList(product);
        }

        return new PagedResultDto<ProductDto>
        {
            Items = mappedItems,
            Page = query.Page,
            PageSize = query.PageSize,
            TotalCount = totalCount,
            TotalPages = totalPages
        };
    }

    private static void SanitizeProductForList(ProductDto product)
    {
        if (string.IsNullOrWhiteSpace(product.ImageUrl))
        {
            product.HasImage = false;
            return;
        }

        product.HasImage = true;

        if (product.ImageUrl.StartsWith("data:image/", StringComparison.OrdinalIgnoreCase))
        {
            product.ImageUrl = null;
        }
    }

    private async Task EnsureCategoryExistsAsync(int categoryId, CancellationToken cancellationToken)
    {
        var category = await _categoryRepository.GetByIdAsync(categoryId, cancellationToken);

        if (category is null)
        {
            throw new NotFoundException("Category not found.");
        }
    }
}
