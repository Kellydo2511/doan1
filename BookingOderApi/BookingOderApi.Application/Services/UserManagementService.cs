using AutoMapper;
using BookingOderApi.Application.Common;
using BookingOderApi.Application.DTOs.Common;
using BookingOderApi.Application.DTOs.Users;
using BookingOderApi.Application.Exceptions;
using BookingOderApi.Application.Interfaces;

namespace BookingOderApi.Application.Services;

public class UserManagementService : IUserManagementService
{
    private readonly IUserRepository _userRepository;
    private readonly IRoleRepository _roleRepository;
    private readonly IMapper _mapper;

    public UserManagementService(
        IUserRepository userRepository,
        IRoleRepository roleRepository,
        IMapper mapper)
    {
        _userRepository = userRepository;
        _roleRepository = roleRepository;
        _mapper = mapper;
    }

    public async Task<PagedResultDto<UserManagementDto>> GetAllAsync(UserQueryDto query, CancellationToken cancellationToken = default)
    {
        var (items, totalCount) = await _userRepository.GetPagedAsync(
            query.Search,
            query.Page,
            query.PageSize,
            cancellationToken);

        var totalPages = totalCount == 0
            ? 0
            : (int)Math.Ceiling(totalCount / (double)query.PageSize);

        return new PagedResultDto<UserManagementDto>
        {
            Items = _mapper.Map<IReadOnlyList<UserManagementDto>>(items),
            Page = query.Page,
            PageSize = query.PageSize,
            TotalCount = totalCount,
            TotalPages = totalPages
        };
    }

    public async Task<UserManagementDto> GetByIdAsync(int id, CancellationToken cancellationToken = default)
    {
        var user = await _userRepository.GetByIdAsync(id, cancellationToken);

        if (user is null)
        {
            throw new NotFoundException("User not found.");
        }

        return _mapper.Map<UserManagementDto>(user);
    }

    public async Task<UserManagementDto> UpdateAsync(int id, UpdateUserRequestDto request, CancellationToken cancellationToken = default)
    {
        var user = await _userRepository.GetByIdAsync(id, cancellationToken);

        if (user is null)
        {
            throw new NotFoundException("User not found.");
        }

        var username = request.Username.Trim().ToLowerInvariant();

        if (await _userRepository.ExistsByUsernameAsync(username, id, cancellationToken))
        {
            throw new ConflictException("Username already exists.");
        }

        var role = await _roleRepository.GetByIdAsync(request.RoleId, cancellationToken);

        if (role is null)
        {
            throw new NotFoundException("Role not found.");
        }

        user.FullName = request.FullName.Trim();
        user.Username = username;
        user.RoleId = request.RoleId;
        user.UpdatedAt = DateTime.UtcNow;

        await _userRepository.UpdateAsync(user, cancellationToken);

        var updatedUser = await _userRepository.GetByIdAsync(id, cancellationToken);

        return _mapper.Map<UserManagementDto>(updatedUser!);
    }

    public async Task DeleteAsync(int id, int currentUserId, CancellationToken cancellationToken = default)
    {
        if (id == currentUserId)
        {
            throw new ForbiddenException("Cannot delete your own account.");
        }

        var user = await _userRepository.GetByIdAsync(id, cancellationToken);

        if (user is null)
        {
            throw new NotFoundException("User not found.");
        }

        await _userRepository.DeleteAsync(user, cancellationToken);
    }

    public async Task LockAsync(int id, CancellationToken cancellationToken = default)
    {
        var user = await _userRepository.GetByIdAsync(id, cancellationToken);

        if (user is null)
        {
            throw new NotFoundException("User not found.");
        }

        if (!user.IsActive)
        {
            throw new ApiException("User account is already locked.", 400);
        }

        user.IsActive = false;
        user.UpdatedAt = DateTime.UtcNow;

        await _userRepository.UpdateAsync(user, cancellationToken);
    }

    public async Task UnlockAsync(int id, CancellationToken cancellationToken = default)
    {
        var user = await _userRepository.GetByIdAsync(id, cancellationToken);

        if (user is null)
        {
            throw new NotFoundException("User not found.");
        }

        if (user.IsActive)
        {
            throw new ApiException("User account is already active.", 400);
        }

        user.IsActive = true;
        user.UpdatedAt = DateTime.UtcNow;

        await _userRepository.UpdateAsync(user, cancellationToken);
    }
}
