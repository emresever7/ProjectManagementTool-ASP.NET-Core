
namespace CapstoneProjectV6.Entity
{
    public class Workspace
    {
        public required int Id { get; set; }
        public required string Name { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.Now;
        public string? Description { get; set; }

        public ICollection<Board>? Boards { get; set; }
        public required ICollection<WorkspaceUser>? WorkspaceUsers { get; set; }
    }
}
