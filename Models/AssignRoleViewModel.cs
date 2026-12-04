using Microsoft.AspNetCore.Identity;
using NewsFlow.Data;
namespace NewsFlow.Models
{
    public class AssignRoleViewModel
    {
        public List<ApplicationUser> Users { get; set; }
        public List<IdentityRole> Roles { get; set; }
        public string UserId { get; set; } = string.Empty;

        public string Email { get; set; } = string.Empty;
        public List<string> CurrentRoles { get; set; } = new();
    }
}
