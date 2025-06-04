using ExpenseTrackerAPI.Data;
using ExpenseTrackerAPI.IRepositories;
using ExpenseTrackerAPI.Models;

namespace ExpenseTrackerAPI.Repositories
{
    public class BudgetRepository: BaseRepository<Budget>, IBudgetRepository
    {
        private readonly DataContext _context;
        public BudgetRepository(DataContext context): base(context)
        {
            _context = context ?? throw new ArgumentNullException(nameof(context));
        }
    }
}
