namespace CapstoneProjectV6.Models
{
    public class RoleEditViewModel
    {
        public string RoleId { get; set; }
        public string RoleName { get; set; }
        public List<string> UsersInRole { get; set; }
        public List<string> UsersNotInRole { get; set; }
        public List<string> UsersToAdd { get; set; }
        public List<string> UsersToRemove { get; set; }

    }
}
