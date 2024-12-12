using Microsoft.CodeAnalysis;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;

namespace CapstoneProjectV6.Entity
{
    public class Board
    {
        public int Id { get; set; }
        public string Title { get; set; }
        public string Background { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.Now;

        public ICollection<BoardUser>? BoardUsers { get; set; }
        public ICollection<List>? Lists { get; set; }

        [ForeignKey("Workspace")]
        public int WorkspaceId { get; set; }
        public Workspace? Workspace { get; set; }
    }
}
