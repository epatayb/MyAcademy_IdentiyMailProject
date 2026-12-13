using IdentiyMail.Web.ViewModels.AdminViewModels;

namespace IdentiyMail.Web.Services
{
    public interface IAdminUserService
    {
        Task<AdminUsersViewModel> GetUsersAsync(
            string? search,
            string? role,
            string? status,
            int page);
    }
}