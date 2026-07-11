using BookingOderApi.Application.Constants;
using BookingOderApi.Application.Interfaces;
using BookingOderApi.Domain.Entities;
using BookingOderApi.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace BookingOderApi.Infrastructure.Repositories;

public class ProductRepository : IProductRepository
{
    private readonly ApplicationDbContext _context;

    public ProductRepository(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<Product?> GetByIdAsync(int id, CancellationToken cancellationToken = default)
    {
        return await _context.Products
            .Include(x => x.Category)
            .FirstOrDefaultAsync(x => x.Id == id, cancellationToken);
    }

    public async Task<IReadOnlyList<Product>> GetByIdsAsync(IEnumerable<int> ids, CancellationToken cancellationToken = default)
    {
        var idList = ids.Distinct().ToList();

        return await _context.Products
            .Include(x => x.Category)
            .Where(x => idList.Contains(x.Id))
            .ToListAsync(cancellationToken);
    }

    public async Task<(IReadOnlyList<Product> Items, int TotalCount)> GetPagedAsync(
        string? search,
        int? categoryId,
        string sortBy,
        string sortDirection,
        int page,
        int pageSize,
        bool onlyAvailable = false,
        CancellationToken cancellationToken = default)
    {
        var query = _context.Products
            .Include(x => x.Category)
            .AsQueryable();

        if (onlyAvailable)
        {
            query = query.Where(x => x.IsActive
                                     && x.Quantity > 0
                                     && x.Category.IsActive);
        }

        if (!string.IsNullOrWhiteSpace(search))
        {
            var keyword = search.Trim().ToLower();
            query = query.Where(x => x.Name.ToLower().Contains(keyword));
        }

        if (categoryId.HasValue)
        {
            query = query.Where(x => x.CategoryId == categoryId.Value);
        }

        query = ApplySorting(query, sortBy, sortDirection);

        var totalCount = await query.CountAsync(cancellationToken);

        var items = await query
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync(cancellationToken);

        return (items, totalCount);
    }

    public async Task<bool> HasOrderDetailsAsync(int productId, CancellationToken cancellationToken = default)
    {
        return await _context.OrderDetails
            .AnyAsync(x => x.ProductId == productId, cancellationToken);
    }

    public async Task<Product> AddAsync(Product product, CancellationToken cancellationToken = default)
    {
        await _context.Products.AddAsync(product, cancellationToken);
        await _context.SaveChangesAsync(cancellationToken);

        return product;
    }

    public async Task UpdateAsync(Product product, CancellationToken cancellationToken = default)
    {
        _context.Products.Update(product);
        await _context.SaveChangesAsync(cancellationToken);
    }

    public async Task DeleteAsync(Product product, CancellationToken cancellationToken = default)
    {
        _context.Products.Remove(product);
        await _context.SaveChangesAsync(cancellationToken);
    }

    private static IQueryable<Product> ApplySorting(IQueryable<Product> query, string sortBy, string sortDirection)
    {
        var isDescending = sortDirection.Equals(SortDirections.Desc, StringComparison.OrdinalIgnoreCase);

        if (sortBy.Equals(ProductSortFields.Price, StringComparison.OrdinalIgnoreCase))
        {
            return isDescending
                ? query.OrderByDescending(x => x.Price).ThenBy(x => x.Name)
                : query.OrderBy(x => x.Price).ThenBy(x => x.Name);
        }

        return isDescending
            ? query.OrderByDescending(x => x.Name)
            : query.OrderBy(x => x.Name);
    }
}
