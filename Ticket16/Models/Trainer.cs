using Ticket16.Models.Common;

namespace Ticket16.Models
{
    public class Trainer:BaseEntity
    {
        public string Name { get; set; }=string.Empty;
        public string Description { get; set; } = string.Empty;
        public string Image {  get; set; }
        public int CategoryId { get; set; }
        public Category Category { get; set; }
    }
}
