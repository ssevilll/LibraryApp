using System.Linq.Expressions;

namespace LibraryManagement.DataAccess.Interface
{
    public interface IRepository<T> where T : class
    {
        Task<IList<T>> GetAllAsync(params string[] include);
        Task<IList<T>> GetAllAsync(Expression<Func<T, bool>> filter);
        Task<IList<T>> GetAllAsync(Func<IQueryable<T>, IQueryable<T>>? include = null);
        Task<T?> GetByFilterAsync(Expression<Func<T, bool>> filter, Func<IQueryable<T>, IQueryable<T>>? include = null);
        Task<T?> GetByIdAsync(Guid id);
        IQueryable<T> Query();
        Task AddAsync(T entity);
        void Delete(Guid id);
        void Update(T entity);
        Task<bool> IsExistAsync(Expression<Func<T, bool>> filter);
        Task SaveChangesAsync();
        void RemoveRange(IEnumerable<T> entities);
        void Remove(T entity);
    }
}
