using IdentiyMail.Web.Context;
using IdentiyMail.Web.Entities;
using IdentiyMail.Web.ViewModels.AdminViewModels;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Identity;

namespace IdentiyMail.Web.Services
{
    public class AdminUserService : IAdminUserService
    {
        private readonly AppDbContext _context;
        private readonly UserManager<AppUser> _userManager;

        public AdminUserService(AppDbContext context, UserManager<AppUser> userManager)
        {
            _context = context;
            _userManager = userManager;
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


        #region Kullanıcı detayları

        public async Task<AdminUserDetailsViewModel?> GetUserDetailsAsync(
            int id,
            int currentAdminId)
        {
            var user = await _userManager.FindByIdAsync(id.ToString());

            if (user == null)
                return null;

            var roles = await _userManager.GetRolesAsync(user);

            var adminUsers = await _userManager.GetUsersInRoleAsync("Admin");

            var isAdmin = roles.Contains("Admin");

            var activeAdminCount = adminUsers.Count(x => x.IsActive);

            var isLastAdmin = isAdmin &&
                (adminUsers.Count <= 1 ||
                 (user.IsActive && activeAdminCount <= 1));

            return new AdminUserDetailsViewModel
            {
                Id = user.Id,
                FullName = $"{user.FirstName} {user.LastName}".Trim(),
                Email = user.Email ?? string.Empty,
                UserName = user.UserName ?? string.Empty,
                IsActive = user.IsActive,
                IsCurrentUser = user.Id == currentAdminId,
                IsLastAdmin = isLastAdmin,
                SelectedRole = isAdmin ? "Admin" : "User",
                Roles = roles.ToList()
            };
        }

        #endregion

        #region Kullanıcı rolü değiştirme

        public async Task<AdminUserOperationResult> UpdateRoleAsync(
            int userId,
            string? role,
            int currentAdminId)
        {
            var selectedRole = role?.Trim();

            if (selectedRole != "Admin" && selectedRole != "User")
            {
                return new AdminUserOperationResult
                {
                    Succeeded = false,
                    Message = "Geçersiz kullanıcı rolü."
                };
            }

            var user = await _userManager.FindByIdAsync(userId.ToString());

            if (user == null)
            {
                return new AdminUserOperationResult
                {
                    Succeeded = false,
                    Message = "Kullanıcı bulunamadı."
                };
            }

            // Yönetici kendi hesabının rolünü düşüremez.
            if (user.Id == currentAdminId && selectedRole != "Admin")
            {
                return new AdminUserOperationResult
                {
                    Succeeded = false,
                    Message = "Kendi yönetici rolünüzü değiştiremezsiniz."
                };
            }

            var currentRoles = await _userManager.GetRolesAsync(user);

            // Son yönetici koruması
            if (selectedRole == "User" && currentRoles.Contains("Admin"))
            {
                var adminUsers = await _userManager.GetUsersInRoleAsync("Admin");

                var activeAdminCount = adminUsers.Count(x => x.IsActive);

                if (adminUsers.Count <= 1 ||
                    (user.IsActive && activeAdminCount <= 1))
                {
                    return new AdminUserOperationResult
                    {
                        Succeeded = false,
                        Message = "Sistemdeki son aktif yönetici hesabının rolü değiştirilemez."
                    };
                }
            }

            // Yalnızca uygulamanın yönettiği iki rolü değiştiriyoruz.
            var managedRoles = currentRoles
                .Where(x => x == "Admin" || x == "User")
                .ToList();

            if (managedRoles.Count == 1 && managedRoles[0] == selectedRole)
            {
                return new AdminUserOperationResult
                {
                    Succeeded = true,
                    Message = "Kullanıcının rolü zaten seçilen rol."
                };
            }

            var stampResult = await _userManager.UpdateSecurityStampAsync(user);

            if (!stampResult.Succeeded)
            {
                return new AdminUserOperationResult
                {
                    Succeeded = false,
                    Message = "Kullanıcının oturumları geçersizleştirilemedi. Rol değiştirilemedi."
                };
            }

            if (managedRoles.Any())
            {
                var removeResult = await _userManager.RemoveFromRolesAsync(
                    user,
                    managedRoles);

                if (!removeResult.Succeeded)
                {
                    return new AdminUserOperationResult
                    {
                        Succeeded = false,
                        Message = string.Join(" ", removeResult.Errors.Select(x => x.Description))
                    };
                }
            }

            var addResult = await _userManager.AddToRoleAsync(user, selectedRole);

            if (!addResult.Succeeded)
            {
                // Yeni rol atanamazsa önceki rolleri geri yüklemeyi deniyoruz.
                if (managedRoles.Any())
                {
                    var restoreResult = await _userManager.AddToRolesAsync(
                        user,
                        managedRoles);

                    if (!restoreResult.Succeeded)
                    {
                        return new AdminUserOperationResult
                        {
                            Succeeded = false,
                            Message = "Rol değiştirilemedi ve önceki roller geri yüklenemedi. Hesabı kontrol edin."
                        };
                    }
                }

                return new AdminUserOperationResult
                {
                    Succeeded = false,
                    Message = string.Join(" ", addResult.Errors.Select(x => x.Description))
                };
            }

            return new AdminUserOperationResult
            {
                Succeeded = true,
                Message = "Kullanıcı rolü başarıyla güncellendi."
            };
        }

        #endregion

        #region Hesap durumu değiştirme

        public async Task<AdminUserOperationResult> UpdateActiveStatusAsync(
            int userId,
            bool isActive,
            int currentAdminId)
        {
            var user = await _userManager.FindByIdAsync(userId.ToString());

            if (user == null)
            {
                return new AdminUserOperationResult
                {
                    Succeeded = false,
                    Message = "Kullanıcı bulunamadı."
                };
            }

            // Yönetici kendi hesabını pasifleştiremez.
            if (!isActive && user.Id == currentAdminId)
            {
                return new AdminUserOperationResult
                {
                    Succeeded = false,
                    Message = "Kendi hesabınızı pasifleştiremezsiniz."
                };
            }

            if (user.IsActive == isActive)
            {
                return new AdminUserOperationResult
                {
                    Succeeded = true,
                    Message = "Hesap durumu zaten seçilen durumda."
                };
            }

            if (!isActive)
            {
                var roles = await _userManager.GetRolesAsync(user);

                if (roles.Contains("Admin"))
                {
                    var adminUsers = await _userManager.GetUsersInRoleAsync("Admin");

                    var activeAdminCount = adminUsers.Count(x => x.IsActive);

                    if (adminUsers.Count <= 1 || activeAdminCount <= 1)
                    {
                        return new AdminUserOperationResult
                        {
                            Succeeded = false,
                            Message = "Sistemdeki son aktif yönetici hesabı pasifleştirilemez."
                        };
                    }
                }
            }

            user.IsActive = isActive;

            var updateResult = await _userManager.UpdateSecurityStampAsync(user);

            if (!updateResult.Succeeded)
            {
                return new AdminUserOperationResult
                {
                    Succeeded = false,
                    Message = string.Join(" ", updateResult.Errors.Select(x => x.Description))
                };
            }

            return new AdminUserOperationResult
            {
                Succeeded = true,
                Message = isActive
                    ? "Kullanıcı hesabı aktifleştirildi."
                    : "Kullanıcı hesabı pasifleştirildi."
            };
        }

        #endregion
    }
}
