namespace IdentiyMail.Web.ViewModels.AdminViewModels
{
    public class AdminDashboardViewModel
    {
        public int TotalUsers { get; set; }
        public int ActiveUsers { get; set; }
        public int InactiveUsers { get; set; }

        public int TotalMessages { get; set; }
        public int TotalDrafts { get; set; }

        public int AdminCount { get; set; }
        public int UnreadMessages { get; set; }

        public int SelectedPeriod { get; set; } = 7;

        public List<DailyMessageCountViewModel> DailyMessages { get; set; } = new();
    }
}