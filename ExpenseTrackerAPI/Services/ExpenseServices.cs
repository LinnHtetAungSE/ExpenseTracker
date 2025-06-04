using ExpenseTrackerAPI.DTO;
using ExpenseTrackerAPI.IRepositories;
using ExpenseTrackerAPI.IServices;
using ExpenseTrackerAPI.Models;

namespace ExpenseTrackerAPI.Services
{
    public class ExpenseServices : IExpenseServices
    {
        private readonly IExpenseRepository _expenseRepository;
        private readonly ICategoryRepository _categoryRepository;
        private readonly IUserRepository _userRepository;
        public ExpenseServices
            (
            IExpenseRepository expenseRepository,  
            ICategoryRepository categoryRepository,
            IUserRepository userRepository
            )
        {
            _expenseRepository = expenseRepository;
            _categoryRepository = categoryRepository;
            _userRepository = userRepository;
        }

        public IEnumerable<ExpenseDTO> GetAll()
        {
            var expenses = _expenseRepository.GetAll(e => e.Category);
            return expenses.Select(expense => new ExpenseDTO
            {
                Id = expense.Id,
                Description = expense.Description,
                Amount = expense.Amount,
                Category =  new CategoryIncludeDTO
                {
                    Id = expense.Category.Id,
                    Name = expense.Category.Name,
                    Color = expense.Category.Color
                },
                Created = expense.Created,
                Updated = expense.Updated,
            });
        }

        public ExpenseDTO GetById(Guid id)
        {
            var expense = _expenseRepository.GetById(id, e => e.Category);

            if (expense == null) throw new Exception("Expense not found.");

            return new ExpenseDTO
            {
                Id = expense.Id,
                Description = expense.Description,
                Amount = expense.Amount,
                Category = new CategoryIncludeDTO
                {
                    Id = expense.Category.Id,
                    Name = expense.Category.Name,
                    Color = expense.Category.Color,
                },
                Created = expense.Created,
                Updated = expense.Updated,
            };
        }

        public ExpenseDTO Create(ExpenseCreateDTO expenseDTO)
        {
            var user = _userRepository.GetById(expenseDTO.UserId);
            var category = _categoryRepository.GetById(expenseDTO.CategoryId);

            if (user == null) throw new ArgumentException($"User with ID '{expenseDTO.UserId}' not found.");
            if (category == null) throw new ArgumentException($"Category with ID '{expenseDTO.CategoryId}' not found.");

            Expense expense = new Expense
            {
                Description = expenseDTO.Description,
                Amount = expenseDTO.Amount,
                User = user,
                Category = category,
            };

            _expenseRepository.Create(expense);

            return new ExpenseDTO
            {
                Id = expense.Id,
                Description = expense.Description,
                Amount = expense.Amount,
                Category = new CategoryIncludeDTO
                {
                    Id = category.Id,
                    Name = category.Name,
                    Color = category.Color,
                },
                Created = expense.Created,
                Updated = expense.Updated,
            };
        }

        public ExpenseDTO Update(ExpenseUpdateDTO expenseDTO)
        {
            var expense = _expenseRepository.GetById((Guid)expenseDTO.Id!);

            if (expense == null) throw new Exception("Expense not found.");

            if(!string.IsNullOrEmpty(expenseDTO.Description)) expense.Description = expenseDTO.Description;
            if (expenseDTO.Amount.HasValue && expenseDTO.Amount > 0) expense.Amount = (decimal)expenseDTO.Amount;
            if(expenseDTO.CategoryId.HasValue)
            {
                var category = _categoryRepository.GetById((Guid)expenseDTO.CategoryId);
                if (category == null) throw new Exception("Category is not found");
                expense.Category = category;
            }

            expense.Updated = DateTime.Now;

            _expenseRepository.Update(expense);

            return new ExpenseDTO
            {
                Id = expense.Id,
                Description = expense.Description,
                Amount = expense.Amount,
                Category = new CategoryIncludeDTO
                {
                    Id = expense.Category.Id,
                    Name = expense.Category.Name,
                    Color = expense.Category.Color,
                },
                Created = expense.Created,
                Updated = expense.Updated,
            };

        }

        public void Delete(Guid id)
        {
            var expense = _expenseRepository.GetById(id);

            if (expense == null) throw new Exception("Expense not found.");

            _expenseRepository.Delete(expense);
        }

        public IEnumerable<ExpenseDTO> GetPaginated(int currentPage, int itemsPerPage)
        {
            var expenses = _expenseRepository.GetPaginated(currentPage, itemsPerPage);

            return expenses.Select(expense => new ExpenseDTO
            {
                Id = expense.Id,
                Description = expense.Description,
                Amount = expense.Amount,
                Category = new CategoryIncludeDTO
                {
                    Id = expense.Category.Id,
                    Name = expense.Category.Name,
                    Color = expense.Category.Color
                },
                Created = expense.Created,
                Updated = expense.Updated,
            });
        }

        public int GetTotalPages(int itemsPerPage)
        {
            return _categoryRepository.GetTotalPages(itemsPerPage);
        }

    }
}
