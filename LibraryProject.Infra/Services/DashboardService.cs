using LibraryProject.Core.DTOs;
using LibraryProject.Core.Interfaces.Repositories;
using LibraryProject.Core.Interfaces.Services;

namespace LibraryProject.Core.Services
{
    public class DashboardService : IDashboardService
    {
        private readonly IDashboardRepository dashboardRepository;

        public DashboardService(IDashboardRepository _dashboardRepository)
        {
            dashboardRepository = _dashboardRepository;
        }

        public DashboardStatsDto GetDashboardStats() => dashboardRepository.GetDashboardStats();

        public List<BorrowingChartDto> GetBorrowingChartByCategory() =>
            dashboardRepository.GetBorrowingChartByCategory();

        public List<PopularBookDto> GetPopularBooks(int limit) =>
            dashboardRepository.GetPopularBooks(limit);
    }
}

