using ExpenseTrackerAPI.DTO;

namespace ExpenseTrackerAPI.IServices
{
    public interface IExpenseServices
    {
        IEnumerable<ExpenseDTO> GetAll();
        ExpenseDTO GetById(Guid id);
        ExpenseDTO Create(ExpenseCreateDTO expenseDTO);
        ExpenseDTO Update(ExpenseUpdateDTO expenseDTO);
        void Delete(Guid id);
        IEnumerable<ExpenseDTO> GetPaginated(int currentPage, int itemsPerPage);
        int GetTotalPages(int itemsPerPage);
    }
}
