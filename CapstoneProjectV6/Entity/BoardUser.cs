using Microsoft.AspNetCore.Identity;

namespace CapstoneProjectV6.Entity
{
    public class BoardUser
    {
        public int BoardId { get; set; }
        public Board Board { get; set; }

        public string UserId { get; set; }
        public IdentityUser User { get; set; }
    }
}
