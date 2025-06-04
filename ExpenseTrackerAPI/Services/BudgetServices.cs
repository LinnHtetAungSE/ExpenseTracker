using ExpenseTrackerAPI.DTO;
using ExpenseTrackerAPI.IRepositories;
using ExpenseTrackerAPI.IServices;
using ExpenseTrackerAPI.Models;

namespace ExpenseTrackerAPI.Services
{
    public class BudgetServices : IBudgetServices
    {
        private readonly IBudgetRepository _budgetRepository;
        private readonly IUserRepository _userRepository;
        private readonly ICategoryRepository _categoryRepository;
        
        public BudgetServices(
            IBudgetRepository budgetRepository, 
            IUserRepository userRepository, 
            ICategoryRepository categoryRepository
            )
        {
            _budgetRepository = budgetRepository;
            _userRepository = userRepository;
            _categoryRepository = categoryRepository;
        }

        public IEnumerable<BudgetDTO> GetAll()
        {
            var budgets = _budgetRepository.GetAll( e => e.Category);

            return budgets.Select(budget => new BudgetDTO
            {
                Id = budget.Id,
                LimitAmount = budget.LimitAmount,
                StartDate = Convertor.ConvertDateOnlyToString(budget.StartDate),
                EndDate = Convertor.ConvertDateOnlyToString(budget.EndDate),
                Category = new CategoryIncludeDTO
                {
                    Id = budget.Category.Id,
                    Name = budget.Category.Name,
                    Color = budget.Category.Color
                },
                Created = budget.Created,
                Updated = budget.Updated
            });
        }

        public BudgetDTO GetById(Guid id)
        {
            var budget = _budgetRepository.GetById(id, e => e.Category);

            if (budget == null) throw new Exception("Budget is not found.");

            return new BudgetDTO
            {
                Id = budget.Id,
                LimitAmount = budget.LimitAmount,
                StartDate = Convertor.ConvertDateOnlyToString(budget.StartDate),
                EndDate = Convertor.ConvertDateOnlyToString(budget.EndDate),
                Category = new CategoryIncludeDTO
                {
                    Id = budget.Category.Id,
                    Name = budget.Category.Name,
                    Color = budget.Category.Color
                },
                Created = budget.Created,
                Updated = budget.Updated
            };
        }

        public BudgetDTO Create(BudgetCreateDTO budgetDTO)
        {
            var user = _userRepository.GetById(budgetDTO.UserId);
            if (user == null) throw new ArgumentException("Created user not found.");

            var category = _categoryRepository.GetById(budgetDTO.CategoryId);
            if (category == null) throw new ArgumentException("Category not found.");

            Budget budget = new Budget
            {
                User = user,
                Category = category,
                LimitAmount = budgetDTO.LimitAmount,
                StartDate = Convertor.ConvertStringToDateOnly(budgetDTO.StartDate),
                EndDate = Convertor.ConvertStringToDateOnly(budgetDTO.EndDate)
            };

            var isSuccess = _budgetRepository.Create(budget);
            if(!isSuccess) throw new Exception("Failed to create budget.");

            var createdBudget = _budgetRepository.GetById(budget.Id, e => e.Category);
            if (createdBudget == null) throw new Exception("Created budget is not found.");

            return new BudgetDTO
            {
                Id = createdBudget.Id,
                LimitAmount = createdBudget.LimitAmount,
                StartDate = Convertor.ConvertDateOnlyToString(createdBudget.StartDate),
                EndDate =  Convertor.ConvertDateOnlyToString(createdBudget.EndDate),
                Category = new CategoryIncludeDTO
                {
                    Id = createdBudget.Category.Id,
                    Name = createdBudget.Category.Name,
                    Color = createdBudget.Category.Color
                },
                Created = createdBudget.Created,
                Updated = createdBudget.Updated
            };
        }

        public BudgetDTO Update(BudgetUpdateDTO budgetDTO)
        {
            var budget = _budgetRepository.GetById((Guid)budgetDTO.Id!);

            if (budget == null) throw new Exception("Created user not found.");

            if (budgetDTO.LimitAmount.HasValue) budget.LimitAmount = (decimal)budgetDTO.LimitAmount;
            if (!string.IsNullOrEmpty(budgetDTO.StartDate)) 
                budget.StartDate = Convertor.ConvertStringToDateOnly(budgetDTO.StartDate);
            if (!string.IsNullOrEmpty(budgetDTO.EndDate)) 
                budget.EndDate = Convertor.ConvertStringToDateOnly(budgetDTO.EndDate);
            if (budgetDTO.CategoryId.HasValue)
            {
                var category = _categoryRepository.GetById((Guid)budgetDTO.CategoryId);
                if (category == null) throw new Exception("Category not found.");
                budget.Category = category;
            }

            budget.Updated = DateTime.Now;

            var isSuccess = _budgetRepository.Update(budget);
            if(!isSuccess) throw new Exception("Failed to update budget");

            var updatedBudget = _budgetRepository.GetById(budget.Id);
            if(updatedBudget == null) throw new Exception("Updated budget is not found.");

            return new BudgetDTO 
            {
                Id = updatedBudget.Id,
                LimitAmount = updatedBudget.LimitAmount,
                StartDate = Convertor.ConvertDateOnlyToString(updatedBudget.StartDate),
                EndDate = Convertor.ConvertDateOnlyToString(updatedBudget.EndDate),
                Category = new CategoryIncludeDTO
                {
                    Id = updatedBudget.Category.Id,
                    Name = updatedBudget.Category.Name,
                    Color = updatedBudget.Category.Color
                },
                Created = updatedBudget.Created,
                Updated = updatedBudget.Updated
            };
        }

        public void Delete(Guid id)
        {
            var budget =_budgetRepository.GetById(id);

            if (budget == null) throw new Exception("Budget not found.");

            _budgetRepository.Delete(budget);
        }

        public IEnumerable<BudgetDTO> GetPaginated(int currentPage, int itemsPerPage)
        {
            var budgets = _budgetRepository.GetPaginated(currentPage, itemsPerPage);

            return budgets.Select(budget => new BudgetDTO
            {
                Id = budget.Id,
                LimitAmount = budget.LimitAmount,
                StartDate = Convertor.ConvertDateOnlyToString(budget.StartDate),
                EndDate = Convertor.ConvertDateOnlyToString(budget.EndDate),
                Category = new CategoryIncludeDTO
                {
                    Id = budget.Category.Id,
                    Name = budget.Category.Name,
                    Color = budget.Category.Color
                }
            });
        }

        public int GetTotalPages(int itemsPerPage)
        {
            return _budgetRepository.GetTotalPages(itemsPerPage);
        }

    }
}
