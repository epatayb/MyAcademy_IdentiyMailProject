using IdentiyMail.Web.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace IdentiyMail.Web.Controllers
{
    [Authorize(Roles = "Admin")]
    [Route("Admin")]
    public class AdminController : Controller
    {
        private readonly IAdminDashboardService _adminDashboardService;

        public AdminController(IAdminDashboardService adminDashboardService)
        {
            _adminDashboardService = adminDashboardService;
        }

        [HttpGet("")]
        public async Task<IActionResult> Index(int days = 7)
        {
            var model = await _adminDashboardService.GetDashboardAsync(days);

            return View(model);
        }

        [HttpGet("Users")]
        public IActionResult Users()
        {
            return View();
        }
    }
}