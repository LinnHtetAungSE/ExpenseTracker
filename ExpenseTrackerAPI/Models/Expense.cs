using System.ComponentModel.DataAnnotations.Schema;

namespace ExpenseTrackerAPI.Models
{
    public class Expense: BaseEntity
    {
        public User? User { get; set; }
        public required Category Category { get; set; }
        public required string Description { get; set; }
        public required decimal Amount { get; set; }
    }
}
