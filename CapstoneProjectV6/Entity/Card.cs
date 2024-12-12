using System.ComponentModel.DataAnnotations.Schema;

namespace CapstoneProjectV6.Entity
{
    public class Card
    {
        public int Id { get; set; }
        public string Title { get; set; }
        public string? Description { get; set; }
        public DateTime? DueDate { get; set; }
        public int? Order { get; set; }


        [ForeignKey("List")]
        public int ListId { get; set; }
        public List? List { get; set; }

        public ICollection<CardUser>? CardUsers { get; set; }
    }
}
