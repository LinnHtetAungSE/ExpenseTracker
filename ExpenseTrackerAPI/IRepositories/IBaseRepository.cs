using System.Linq.Expressions;

namespace ExpenseTrackerAPI.IRepositories
{
    public interface IBaseRepository<T>
    {
        IEnumerable<T> GetAll(params Expression<Func<T, object>>[] includes);
        T? GetById(Guid id, params Expression<Func<T, object>>[] includes);
        bool Create(T data);
        bool Update(T data);
        bool Delete(T data);
        IEnumerable<T> GetPaginated(int currentPage, int itemPerPage);
        int GetTotalPages(int itemPerPage);
    }
}
