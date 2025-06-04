namespace ExpenseTrackerAPI.Models
{
    public class Budget: BaseEntity
    {
        public User? User { get; set; }
        public required Category Category { get; set; }
        public required decimal LimitAmount { get; set; }
        public required DateOnly StartDate { get; set; }
        public required DateOnly EndDate { get; set; }
    }
}
