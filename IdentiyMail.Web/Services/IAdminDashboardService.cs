using IdentiyMail.Web.ViewModels.AdminViewModels;

namespace IdentiyMail.Web.Services
{
    public interface IAdminDashboardService
    {
        Task<AdminDashboardViewModel> GetDashboardAsync(int days);
    }
}