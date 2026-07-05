using BookingOderApi.Application.DTOs.Common;
using BookingOderApi.Application.DTOs.Users;

namespace BookingOderApi.Application.Interfaces;

public interface IUserManagementService
{
    Task<PagedResultDto<UserManagementDto>> GetAllAsync(UserQueryDto query, CancellationToken cancellationToken = default);
    Task<UserManagementDto> GetByIdAsync(int id, CancellationToken cancellationToken = default);
    Task<UserManagementDto> UpdateAsync(int id, UpdateUserRequestDto request, CancellationToken cancellationToken = default);
    Task DeleteAsync(int id, int currentUserId, CancellationToken cancellationToken = default);
    Task LockAsync(int id, CancellationToken cancellationToken = default);
    Task UnlockAsync(int id, CancellationToken cancellationToken = default);
}
