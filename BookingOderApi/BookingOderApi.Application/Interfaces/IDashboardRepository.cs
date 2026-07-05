using BookingOderApi.Application.DTOs.Dashboard;

namespace BookingOderApi.Application.Interfaces;

public interface IDashboardRepository
{
    Task<DashboardDto> GetDashboardAsync(CancellationToken cancellationToken = default);
}
