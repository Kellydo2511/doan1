using BookingOderApi.Application.DTOs.Dashboard;

namespace BookingOderApi.Application.Interfaces;

public interface IDashboardService
{
    Task<DashboardDto> GetDashboardAsync(CancellationToken cancellationToken = default);
}
