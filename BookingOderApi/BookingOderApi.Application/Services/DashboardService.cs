using BookingOderApi.Application.DTOs.Dashboard;
using BookingOderApi.Application.Interfaces;

namespace BookingOderApi.Application.Services;

public class DashboardService : IDashboardService
{
    private readonly IDashboardRepository _dashboardRepository;

    public DashboardService(IDashboardRepository dashboardRepository)
    {
        _dashboardRepository = dashboardRepository;
    }

    public Task<DashboardDto> GetDashboardAsync(CancellationToken cancellationToken = default)
    {
        return _dashboardRepository.GetDashboardAsync(cancellationToken);
    }
}
