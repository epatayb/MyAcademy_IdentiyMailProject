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

        Task<AdminUserDetailsViewModel?> GetUserDetailsAsync(
            int id,
            int currentAdminId);

        Task<AdminUserOperationResult> UpdateRoleAsync(
            int userId,
            string? role,
            int currentAdminId);

        Task<AdminUserOperationResult> UpdateActiveStatusAsync(
            int userId,
            bool isActive,
            int currentAdminId);
    }
}