
using ExpenseTrackerAPI.Models;
using System.Runtime.InteropServices;

namespace ExpenseTrackerAPI.DTO
{
    public class IncomeDTO
    {
        public Guid Id { get; set; }
        public required string Source { get; set; }
        public required decimal Amount { get; set; }
        public DateTime Created { get; set; }
        public DateTime Updated { get; set; }
    }

    public class IncomeCreateDTO
    {
        public Guid UserId { get; set; }
        public required string Source { get; set; }
        public required decimal Amount { get; set; }
    }

    public class IncomeUpdateDTO
    {
        public Guid Id { get; set; }
        public string? Source { get; set; }
        public decimal? Amount { get; set; }
    }
}
