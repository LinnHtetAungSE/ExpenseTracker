
using ExpenseTrackerAPI.Data;
using ExpenseTrackerAPI.IRepositories;
using ExpenseTrackerAPI.Models;

namespace ExpenseTrackerAPI.Repositories
{
    public class CategoryRepository: BaseRepository<Category>, ICategoryRepository
    {
        private readonly DataContext _context;
        public CategoryRepository(DataContext context): base(context)
        {
            _context = context ?? throw new ArgumentNullException(nameof(context));
        }
    }
}
