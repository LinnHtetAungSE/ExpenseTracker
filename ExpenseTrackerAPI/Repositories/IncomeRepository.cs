
using ExpenseTrackerAPI.Data;
using ExpenseTrackerAPI.IRepositories;
using ExpenseTrackerAPI.Models;

namespace ExpenseTrackerAPI.Repositories
{
    public class IncomeRepository : BaseRepository<Income>, IIncomeRepository
    {
        private readonly DataContext _context;
        public IncomeRepository(DataContext context) : base(context)
        {
            _context = context ?? throw new ArgumentNullException(nameof(context));
        }
    }
}
