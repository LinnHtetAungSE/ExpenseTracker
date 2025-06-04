using ExpenseTrackerAPI.Models;

namespace ExpenseTrackerAPI.DTO
{
    public class BudgetDTO
    {
        public Guid Id { get; set; }
        public required CategoryIncludeDTO Category { get; set; }
        public required decimal LimitAmount { get; set; }
        public required string StartDate { get; set; }
        public required string EndDate { get; set; }
        public DateTime Created { get; set; }
        public DateTime Updated { get; set; }
    }

    public class BudgetCreateDTO
    {
        public Guid UserId { get; set; }
        public Guid CategoryId { get; set; }
        public required decimal LimitAmount { get; set; }
        public required string StartDate { get; set; }
        public required string EndDate { get; set; }
    }
    
    public class BudgetUpdateDTO
    {
        public Guid? Id { get; set; }
        public Guid? UserId { get; set; }
        public Guid? CategoryId { get; set; }
        public decimal? LimitAmount { get; set; }
        public string? StartDate { get; set; }
        public string? EndDate { get; set; }
    }

}
