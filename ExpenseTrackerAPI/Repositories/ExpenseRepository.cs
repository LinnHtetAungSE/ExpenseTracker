using ExpenseTrackerAPI.Data;
using ExpenseTrackerAPI.IRepositories;
using ExpenseTrackerAPI.Models;
using Microsoft.EntityFrameworkCore;

namespace ExpenseTrackerAPI.Repositories
{
    public class ExpenseRepository: BaseRepository<Expense>, IExpenseRepository
    {
        private readonly DataContext _context;
        public ExpenseRepository(DataContext context): base(context)
        {
            _context = context ?? throw new ArgumentNullException(nameof(context));
        }

    }
}
