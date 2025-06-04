
using ExpenseTrackerAPI.Data;
using ExpenseTrackerAPI.IRepositories;
using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;

namespace ExpenseTrackerAPI.Repositories
{
    public class BaseRepository<T> : IBaseRepository<T> where T : class
    {
        private readonly DataContext _context;
        private readonly DbSet<T> _dbSet;

        public BaseRepository(DataContext context)
        {
            _context = context;
            _dbSet = context.Set<T>();
        }

        public IEnumerable<T> GetAll(params Expression<Func<T, object>>[] includes)
        {
            IQueryable<T> query = _dbSet;

            foreach (var include in includes)
            {
                query = query.Include(include);
            }

            return query.AsNoTracking().ToList();
        }

        public T? GetById(Guid id, params Expression<Func<T, object>>[] includes)
        {
            if (includes == null || includes.Length == 0)
            {
                return _dbSet.Find(id);
            }

            IQueryable<T> query = _dbSet;

            foreach (var include in includes)
            {
                query = query.Include(include);
            }

            return query.AsNoTracking().FirstOrDefault(entity => EF.Property<Guid>(entity, "Id") == id);
        }


        public bool Create(T entity)
        {
            _dbSet.Add(entity);
            return SaveChanges();
        }

        public bool Delete(T entity)
        {
            _dbSet.Remove(entity);
            return SaveChanges();
        }

        public IEnumerable<T> GetPaginated(int currentPage, int itemPerPage)
        {
            return _dbSet.AsNoTracking()
                         .Skip((currentPage - 1) * itemPerPage)
                         .Take(itemPerPage)
                         .ToList();
        }

        public int GetTotalPages(int itemPerPage)
        {
            var rowCount = _dbSet.Count();
            return (int)Math.Ceiling((double)rowCount / itemPerPage);
        }

        public bool Update(T entity)
        {
            _dbSet.Update(entity);
            return SaveChanges();
        }

        private bool SaveChanges()
        {
            try
            {
                return _context.SaveChanges() > 0;
            }
            catch (Exception)
            {
                return false;
            }
        }
    }
}