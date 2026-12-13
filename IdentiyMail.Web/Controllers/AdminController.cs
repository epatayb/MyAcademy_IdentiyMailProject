using IdentiyMail.Web.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;

namespace IdentiyMail.Web.Controllers
{
    [Authorize(Roles = "Admin")]
    [Route("Admin")]
    public class AdminController : Controller
    {
        private readonly IAdminDashboardService _adminDashboardService;
        private readonly IAdminUserService _adminUserService;

        public AdminController(IAdminDashboardService adminDashboardService, IAdminUserService adminUserService)
        {
            _adminDashboardService = adminDashboardService;
            _adminUserService = adminUserService;
        }

        #region Genel bakış
        [HttpGet("")]
        public async Task<IActionResult> Index(int days = 7)
        {
            var model = await _adminDashboardService.GetDashboardAsync(days);

            return View(model);
        }
        #endregion

        #region Kullanıcı Yönetimi
        [HttpGet("Users")]
        public async Task<IActionResult> Users(string? search, string role = "all", string status = "all", int page = 1)
        {
            var model = await _adminUserService.GetUsersAsync(search, role, status, page);

            return View(model);
        }
        #endregion
    }
}