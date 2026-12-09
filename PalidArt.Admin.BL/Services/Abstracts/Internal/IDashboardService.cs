using PalidArt.Admin.Application.DTOs.Dashboard;

namespace PalidArt.Admin.Application.Services;

public interface IDashboardService
{
    Task<DashboardDto> GetDashboardAsync(CancellationToken cancellationToken = default);
}
