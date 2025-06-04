using ExpenseTrackerAPI.DTO;

namespace ExpenseTrackerAPI.IServices
{
    public interface ICategoryServices
    {
        IEnumerable<CategoryDTO> GetAll();
        CategoryDTO GetById(Guid id);
        CategoryDTO Create(CategoryCreateDTO categoryDTO);
        CategoryDTO Update(CategoryUpdateDTO categoryDTO);
        void Delete(Guid id);
        IEnumerable<CategoryDTO> GetPaginated(int currentPage, int itemsPerPage);
        int GetTotalPages(int itemsPerPage);
    }
}
