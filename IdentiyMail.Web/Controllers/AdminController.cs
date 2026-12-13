using System.Security.Claims;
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

        #region Kullanıcı listesi
        [HttpGet("Users")]
        public async Task<IActionResult> Users(string? search, string role = "all", string status = "all", int page = 1)
        {
            var model = await _adminUserService.GetUsersAsync(search, role, status, page);

            return View(model);
        }
        #endregion

        #region Kullanıcı detayları

        [HttpGet("Users/{id:int}")]
        public async Task<IActionResult> UserDetails(int id)
        {
            if (!TryGetCurrentAdminId(out var currentAdminId))
                return Forbid();

            var model = await _adminUserService.GetUserDetailsAsync(
                id,
                currentAdminId);

            if (model == null)
                return NotFound();

            return View(model);
        }

        #endregion

        #region Kullanıcı işlemleri

        [HttpPost("Users/{id:int}/Role")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> UpdateUserRole(
            int id,
            string? role)
        {
            if (!TryGetCurrentAdminId(out var currentAdminId))
                return Forbid();

            var result = await _adminUserService.UpdateRoleAsync(
                id,
                role,
                currentAdminId);

            TempData[result.Succeeded ? "AdminSuccess" : "AdminError"] =
                result.Message;

            return RedirectToAction(nameof(UserDetails), new { id });
        }

        [HttpPost("Users/{id:int}/Status")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> UpdateUserStatus(
            int id,
            bool isActive)
        {
            if (!TryGetCurrentAdminId(out var currentAdminId))
                return Forbid();

            var result = await _adminUserService.UpdateActiveStatusAsync(
                id,
                isActive,
                currentAdminId);

            TempData[result.Succeeded ? "AdminSuccess" : "AdminError"] =
                result.Message;

            return RedirectToAction(nameof(UserDetails), new { id });
        }

        #endregion

        #region Yardımcı metotlar

        private bool TryGetCurrentAdminId(out int userId)
        {
            return int.TryParse(
                User.FindFirstValue(ClaimTypes.NameIdentifier),
                out userId);
        }

        #endregion
    }
}