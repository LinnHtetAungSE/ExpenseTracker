namespace ExpenseTrackerAPI.Models
{
    public class Category: BaseEntity
    {
        public User? User { get; set; }
        public required string Name { get; set; }
        public required string Color { get; set; }
    }
}
