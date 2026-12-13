namespace IdentiyMail.Web.ViewModels.AdminViewModels
{
    public class AdminUserListItemViewModel
    {
        public int Id { get; set; }

        public string FullName { get; set; } = string.Empty;

        public string Email { get; set; } = string.Empty;

        public List<string> Roles { get; set; } = new();

        public bool IsActive { get; set; }
    }
}
