using Microsoft.AspNetCore.Identity;

namespace CapstoneProjectV6.Entity
{
    public class WorkspaceUser
    {
        public int WorkspaceId { get; set; }
        public Workspace Workspace { get; set; }

        public string UserId { get; set; }
        public IdentityUser User { get; set; }
    }
}
