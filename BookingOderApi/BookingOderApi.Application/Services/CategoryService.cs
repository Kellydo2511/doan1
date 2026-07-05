using AutoMapper;
using BookingOderApi.Application.Common;
using BookingOderApi.Application.DTOs.Categories;
using BookingOderApi.Application.DTOs.Common;
using BookingOderApi.Application.Exceptions;
using BookingOderApi.Application.Interfaces;
using BookingOderApi.Domain.Entities;

namespace BookingOderApi.Application.Services;

public class CategoryService : ICategoryService
{
    private readonly ICategoryRepository _categoryRepository;
    private readonly IMapper _mapper;

    public CategoryService(ICategoryRepository categoryRepository, IMapper mapper)
    {
        _categoryRepository = categoryRepository;
        _mapper = mapper;
    }

    public async Task<CategoryDto> CreateAsync(CreateCategoryRequestDto request, CancellationToken cancellationToken = default)
    {
        var name = request.Name.Trim();

        if (await _categoryRepository.ExistsByNameAsync(name, cancellationToken: cancellationToken))
        {
            throw new ConflictException("Category name already exists.");
        }

        var category = new Category
        {
            Name = name,
            IsActive = request.IsActive,
            CreatedAt = DateTime.UtcNow
        };

        var createdCategory = await _categoryRepository.AddAsync(category, cancellationToken);

        return _mapper.Map<CategoryDto>(createdCategory);
    }

    public async Task<CategoryDto> UpdateAsync(int id, UpdateCategoryRequestDto request, CancellationToken cancellationToken = default)
    {
        var category = await _categoryRepository.GetByIdAsync(id, cancellationToken);

        if (category is null)
        {
            throw new NotFoundException("Category not found.");
        }

        var name = request.Name.Trim();

        if (await _categoryRepository.ExistsByNameAsync(name, id, cancellationToken))
        {
            throw new ConflictException("Category name already exists.");
        }

        category.Name = name;
        category.IsActive = request.IsActive;
        category.UpdatedAt = DateTime.UtcNow;

        await _categoryRepository.UpdateAsync(category, cancellationToken);

        return _mapper.Map<CategoryDto>(category);
    }

    public async Task DeleteAsync(int id, CancellationToken cancellationToken = default)
    {
        var category = await _categoryRepository.GetByIdAsync(id, cancellationToken);

        if (category is null)
        {
            throw new NotFoundException("Category not found.");
        }

        if (await _categoryRepository.HasProductsAsync(id, cancellationToken))
        {
            throw new ApiException("Cannot delete category because it has associated products.", 400);
        }

        await _categoryRepository.DeleteAsync(category, cancellationToken);
    }

    public async Task<CategoryDto> GetByIdAsync(int id, CancellationToken cancellationToken = default)
    {
        var category = await _categoryRepository.GetByIdAsync(id, cancellationToken);

        if (category is null)
        {
            throw new NotFoundException("Category not found.");
        }

        return _mapper.Map<CategoryDto>(category);
    }

    public async Task<PagedResultDto<CategoryDto>> GetAllAsync(CategoryQueryDto query, CancellationToken cancellationToken = default)
    {
        var (items, totalCount) = await _categoryRepository.GetPagedAsync(
            query.Search,
            query.Page,
            query.PageSize,
            cancellationToken);

        var totalPages = totalCount == 0
            ? 0
            : (int)Math.Ceiling(totalCount / (double)query.PageSize);

        return new PagedResultDto<CategoryDto>
        {
            Items = _mapper.Map<IReadOnlyList<CategoryDto>>(items),
            Page = query.Page,
            PageSize = query.PageSize,
            TotalCount = totalCount,
            TotalPages = totalPages
        };
    }
}
