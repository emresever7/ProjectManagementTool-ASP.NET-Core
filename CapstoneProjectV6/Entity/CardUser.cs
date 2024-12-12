using Microsoft.AspNetCore.Identity;

namespace CapstoneProjectV6.Entity
{
    public class CardUser
    {
        public int CardId { get; set; }
        public Card Card { get; set; }

        public string UserId { get; set; }
        public IdentityUser User { get; set; }
    }
}
