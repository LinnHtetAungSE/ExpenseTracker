using ExpenseTrackerAPI.Models;
using Microsoft.AspNetCore.Http.HttpResults;

namespace ExpenseTrackerAPI.DTO
{
    public class ExpenseDTO
    {
        public Guid Id { get; set; }
        public required string Description { get; set; }
        public required decimal Amount { get; set; }
        public required CategoryIncludeDTO Category { get; set; }
        public DateTime Created {  get; set; }
        public DateTime Updated { get; set; }
    }

    public class ExpenseCreateDTO
    {
        public Guid UserId { get; set; }
        public Guid CategoryId { get; set; }
        public required string Description { get; set; }
        public required decimal Amount { get; set;}
    }

    public class ExpenseUpdateDTO
    {
        public Guid? Id { get; set; }
        public Guid? UserId { get; set; }
        public Guid? CategoryId { get; set; }
        public string? Description { get; set; }
        public decimal? Amount { get; set; }
    }
}
