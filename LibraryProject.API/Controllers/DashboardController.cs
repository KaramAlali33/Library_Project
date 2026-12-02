using LibraryProject.API.Common;
using LibraryProject.Core.Interfaces.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace LibraryProject.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize(Roles = "Admin")]
    public class DashboardController : ControllerBase
    {
        private readonly IDashboardService dashboardService;
        public DashboardController(IDashboardService _dashboardService) => dashboardService = _dashboardService;

        [HttpGet("stats")]
        public IActionResult GetStats()
            => Ok(ApiResponse<object>.Ok(dashboardService.GetDashboardStats()));

        [HttpGet("chart")]
        public IActionResult GetChart()
            => Ok(ApiResponse<object>.Ok(dashboardService.GetBorrowingChartByCategory()));

        [HttpGet("popular-books")]
        public IActionResult GetPopularBooks([FromQuery] int limit = 5)
            => Ok(ApiResponse<object>.Ok(dashboardService.GetPopularBooks(limit)));
    }
}
