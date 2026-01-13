using Ticket16.Models.Common;

namespace Ticket16.Models
{
    public class Category:BaseEntity
    {
        public string Name { get; set; }
        public ICollection<Trainer> Trainers { get; set; }
    }
}
