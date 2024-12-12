using System.ComponentModel.DataAnnotations.Schema;

namespace CapstoneProjectV6.Entity
{
    public class List
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public int? Order { get; set; }

        [ForeignKey("Board")]
        public int BoardId { get; set; }
        public Board? Board { get; set; }

        public ICollection<Card>? Cards { get; set; }
    }
}
