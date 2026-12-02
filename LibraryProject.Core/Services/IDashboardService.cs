using LibraryProject.Core.DTOs;

namespace LibraryProject.Core.Interfaces.Services
{
    public interface IDashboardService
    {
        DashboardStatsDto GetDashboardStats();
        List<BorrowingChartDto> GetBorrowingChartByCategory();
        List<PopularBookDto> GetPopularBooks(int limit);
    }
}

