namespace IdentiyMail.Web.ViewModels.AdminViewModels
{
    public class AdminUserDetailsViewModel
    {
        public int Id { get; set; }

        public string FullName { get; set; } = string.Empty;

        public string Email { get; set; } = string.Empty;

        public string UserName { get; set; } = string.Empty;

        public bool IsActive { get; set; }

        public bool IsCurrentUser { get; set; }

        public bool IsLastAdmin { get; set; }

        public string SelectedRole { get; set; } = "User";

        public List<string> Roles { get; set; } = new();
    }
}
