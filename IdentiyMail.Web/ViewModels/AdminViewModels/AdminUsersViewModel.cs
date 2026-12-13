namespace IdentiyMail.Web.ViewModels.AdminViewModels
{
    public class AdminUsersViewModel
    {
        public string? SearchTerm { get; set; }

        public string RoleFilter { get; set; } = "all";

        public string StatusFilter { get; set; } = "all";

        public int CurrentPage { get; set; } = 1;

        public int PageSize { get; set; } = 10;

        public int TotalUsers { get; set; }

        public int TotalPages { get; set; } = 1;

        public List<AdminUserListItemViewModel> Users { get; set; } = new();
    }
}
