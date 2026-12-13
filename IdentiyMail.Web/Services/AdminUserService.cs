using IdentiyMail.Web.Context;
using IdentiyMail.Web.ViewModels.AdminViewModels;
using Microsoft.EntityFrameworkCore;

namespace IdentiyMail.Web.Services
{
    public class AdminUserService : IAdminUserService
    {
        private readonly AppDbContext _context;

        public AdminUserService(AppDbContext context)
        {
            _context = context;
        }

        #region Kullanıcı listeleme

        public async Task<AdminUsersViewModel> GetUsersAsync(
            string? search,
            string? role,
            string? status,
            int page)
        {
            const int pageSize = 10;

            search = string.IsNullOrWhiteSpace(search)
                ? null
                : search.Trim();

            var roleFilter = role?.Trim().ToLowerInvariant();
            var statusFilter = status?.Trim().ToLowerInvariant();

            if (roleFilter != "admin" && roleFilter != "user")
                roleFilter = "all";

            if (statusFilter != "active" && statusFilter != "inactive")
                statusFilter = "all";

            var usersQuery = _context.Users.AsNoTracking();

            // Arama filtresi
            if (search != null)
            {
                usersQuery = usersQuery.Where(user =>
                    user.FirstName.Contains(search) ||
                    user.LastName.Contains(search) ||
                    (user.FirstName + " " + user.LastName).Contains(search) ||
                    (user.Email != null && user.Email.Contains(search)) ||
                    (user.UserName != null && user.UserName.Contains(search)));
            }

            // Rol filtresi
            if (roleFilter != "all")
            {
                var normalizedRole = roleFilter.ToUpperInvariant();

                usersQuery = usersQuery.Where(user =>
                    _context.UserRoles.Any(userRole =>
                        userRole.UserId == user.Id &&
                        _context.Roles.Any(role =>
                            role.Id == userRole.RoleId &&
                            role.NormalizedName == normalizedRole)));
            }

            // Hesap durumu filtresi
            if (statusFilter == "active")
            {
                usersQuery = usersQuery.Where(user => user.IsActive);
            }
            else if (statusFilter == "inactive")
            {
                usersQuery = usersQuery.Where(user => !user.IsActive);
            }

            // Toplam kayıt ve sayfalama
            var totalUsers = await usersQuery.CountAsync();

            var totalPages = Math.Max(
                1,
                (int)Math.Ceiling(totalUsers / (double)pageSize));

            page = Math.Clamp(page, 1, totalPages);

            var users = await usersQuery
                .OrderBy(user => user.FirstName)
                .ThenBy(user => user.LastName)
                .ThenBy(user => user.Id)
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();

            // Sayfadaki kullanıcıların rollerini tek sorguda al
            var userIds = users.Select(user => user.Id).ToList();

            var userRoles = await (
                from userRole in _context.UserRoles.AsNoTracking()
                join roleEntity in _context.Roles.AsNoTracking()
                    on userRole.RoleId equals roleEntity.Id
                where userIds.Contains(userRole.UserId)
                select new
                {
                    userRole.UserId,
                    RoleName = roleEntity.Name
                }
            ).ToListAsync();

            var roleLookup = userRoles
                .Where(x => !string.IsNullOrWhiteSpace(x.RoleName))
                .GroupBy(x => x.UserId)
                .ToDictionary(
                    group => group.Key,
                    group => group
                        .Select(x => x.RoleName!)
                        .Distinct()
                        .ToList());

            var userItems = users.Select(user =>
                new AdminUserListItemViewModel
                {
                    Id = user.Id,
                    FullName = $"{user.FirstName} {user.LastName}".Trim(),
                    Email = user.Email ?? string.Empty,
                    IsActive = user.IsActive,
                    Roles = roleLookup.TryGetValue(user.Id, out var roles)
                        ? roles
                        : new List<string>()
                })
                .ToList();

            return new AdminUsersViewModel
            {
                SearchTerm = search,
                RoleFilter = roleFilter,
                StatusFilter = statusFilter,
                CurrentPage = page,
                PageSize = pageSize,
                TotalUsers = totalUsers,
                TotalPages = totalPages,
                Users = userItems
            };
        }

        #endregion
    }
}
