namespace ExpenseTrackerAPI.Models
{
    public class Income: BaseEntity
    {
        public User? User { get; set; }
        public required string Source { get; set; }
        public required decimal Amount { get; set; }
    }
}
