using CapstoneProjectV6.Entity;
namespace CapstoneProjectV6.Models

{
    public class User
    {
        public string FullName { get; set; }
        public string Username { get; set; }
        public ICollection<WorkspaceUser> WorkspaceUsers { get; set; }
        public ICollection<CardUser> CardUsers { get; set; }
    }
}
