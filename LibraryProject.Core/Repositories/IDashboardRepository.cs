using LibraryProject.Core.DTOs;

namespace LibraryProject.Core.Interfaces.Repositories
{
    public interface IDashboardRepository
    {
        DashboardStatsDto GetDashboardStats();
        List<BorrowingChartDto> GetBorrowingChartByCategory();
        List<PopularBookDto> GetPopularBooks(int limit);
    }
}

