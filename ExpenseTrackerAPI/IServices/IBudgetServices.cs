using ExpenseTrackerAPI.DTO;

namespace ExpenseTrackerAPI.IServices
{
    public interface IBudgetServices
    {
        IEnumerable<BudgetDTO> GetAll();
        BudgetDTO GetById(Guid id);
        BudgetDTO Create(BudgetCreateDTO budgetDTO);
        BudgetDTO Update(BudgetUpdateDTO budgetDTO);
        void Delete(Guid id);
        IEnumerable<BudgetDTO> GetPaginated(int currentPage, int itemsPerPage);
        int GetTotalPages(int itemsPerPage);
    }
}
