using Microsoft.AspNetCore.Identity;

namespace IdentiyMail.Web.Entities
{
    public class AppUser : IdentityUser<int>
    {
        public string FirstName { get; set; } = string.Empty;
        public string LastName { get; set; } = string.Empty;
        public string? ProfileImageUrl { get; set; }
        public bool IsActive { get; set; } = true;

        public List<UserMessage> SentMessages { get; set; } = new();
        public List<UserMessage> ReceivedMessages { get; set; } = new();
        public List<DraftMessage> DraftMessages { get; set; } = new();
        public List<Category> Categories { get; set; } = new();
        public List<MessageCategoryAssignment> CategoryAssignments { get; set; } = new();
    }
}
