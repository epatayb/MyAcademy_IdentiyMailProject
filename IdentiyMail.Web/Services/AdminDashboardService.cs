using IdentiyMail.Web.Context;
using IdentiyMail.Web.Entities;
using IdentiyMail.Web.ViewModels.AdminViewModels;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace IdentiyMail.Web.Services
{
    public class AdminDashboardService : IAdminDashboardService
    {
        private readonly AppDbContext _context;
        private readonly UserManager<AppUser> _userManager;

        public AdminDashboardService(
            AppDbContext context,
            UserManager<AppUser> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

        public async Task<AdminDashboardViewModel> GetDashboardAsync(int days)
        {
            days = days == 30 ? 30 : 7;

            var today = DateTime.Today;
            var startDate = today.AddDays(-(days - 1));
            var endDate = today.AddDays(1);

            // #region Kullanıcı istatistikleri

            var totalUsers = await _context.Users
                .AsNoTracking()
                .CountAsync();

            var activeUsers = await _context.Users
                .AsNoTracking()
                .CountAsync(x => x.IsActive);

            var inactiveUsers = totalUsers - activeUsers;

            var adminUsers = await _userManager.GetUsersInRoleAsync("Admin");

            // #endregion

            // #region Mesaj ve taslak istatistikleri

            var totalMessages = await _context.UserMessages
                .AsNoTracking()
                .CountAsync();

            var totalDrafts = await _context.DraftMessages
                .AsNoTracking()
                .CountAsync();

            var unreadMessages = await _context.UserMessages
                .AsNoTracking()
                .CountAsync(x =>
                    !x.IsRead &&
                    !x.IsDeletedByReceiver &&
                    !x.IsPermanentlyDeletedByReceiver);

            // #endregion

            // #region Günlük mesaj grafiği

            var messageCounts = await _context.UserMessages
                .AsNoTracking()
                .Where(x => x.SendDate >= startDate && x.SendDate < endDate)
                .GroupBy(x => x.SendDate.Date)
                .Select(group => new
                {
                    Date = group.Key,
                    Count = group.Count()
                })
                .ToListAsync();

            var countByDate = messageCounts.ToDictionary(
                x => x.Date.Date,
                x => x.Count
            );

            var dailyMessages = Enumerable.Range(0, days)
                .Select(offset =>
                {
                    var date = startDate.AddDays(offset);

                    return new DailyMessageCountViewModel
                    {
                        Date = date,
                        Count = countByDate.TryGetValue(date, out var count)
                            ? count
                            : 0
                    };
                })
                .ToList();

            // #endregion

            return new AdminDashboardViewModel
            {
                TotalUsers = totalUsers,
                ActiveUsers = activeUsers,
                InactiveUsers = inactiveUsers,

                TotalMessages = totalMessages,
                TotalDrafts = totalDrafts,

                AdminCount = adminUsers.Count,
                UnreadMessages = unreadMessages,

                SelectedPeriod = days,
                DailyMessages = dailyMessages
            };
        }
    }
}