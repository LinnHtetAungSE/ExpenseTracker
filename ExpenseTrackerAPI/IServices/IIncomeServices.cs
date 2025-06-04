
using ExpenseTrackerAPI.DTO;

namespace ExpenseTrackerAPI.IServices
{
    public interface IIncomeServices
    {
        IEnumerable<IncomeDTO> GetAll();
        IncomeDTO GetById(Guid id);
        IncomeDTO Create(IncomeCreateDTO incomeDTO);
        IncomeDTO Update(IncomeUpdateDTO incomeDTO);
        void Delete(Guid id);
        IEnumerable<IncomeDTO> GetPaginated(int currentPage, int itemsPerPage);
        int GetTotalPages(int itemsPerPage);
    }
}
