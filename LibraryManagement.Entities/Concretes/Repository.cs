using LibraryManagement.DataAccess.Data;
using LibraryManagement.DataAccess.Interface;
using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;

namespace LibraryManagement.DataAccess.Concretes
{
    public class Repository<T> : IRepository<T> where T : class
    {
        private readonly LibraryManagementDbContext _context;
        private readonly DbSet<T> table;

        public Repository(LibraryManagementDbContext context)
        {
            _context = context;
            table = context.Set<T>();
        }

        public async Task AddAsync(T entity)
        {
            await table.AddAsync(entity);
        }


        public void Delete(Guid id)
        {
            table.Remove(table.Find(id)!);
        }

        public async Task<IList<T>> GetAllAsync(params string[] include)
        {
            var query = table.AsQueryable();

            foreach (var item in include)
            {
                query = query.Include(item);
            }

            return await query.ToListAsync();
        }

        public async Task<IList<T>> GetAllAsync(Func<IQueryable<T>, IQueryable<T>>? include = null)
        {
            IQueryable<T> query = table;

            if (include != null)
                query = include(query);

            return await query.ToListAsync();
        }

        public async Task<IList<T>> GetAllAsync(Expression<Func<T, bool>> filter)
        {
            var query = table.AsQueryable();
            if (filter != null)
            {
                query = query.Where(filter);
            }
            return await query.ToListAsync();
        }

        public async Task<T?> GetByIdAsync(Guid id)
        {
            return await table.FindAsync(id);
        }

        public async Task<T?> GetByFilterAsync(Expression<Func<T, bool>> filter, Func<IQueryable<T>, IQueryable<T>>? include = null)
        {
            IQueryable<T> query = table;

            if (include != null)
                query = include(query);

            return await query.FirstOrDefaultAsync(filter);
        }

        public IQueryable<T> Query()
        {
            return table.AsQueryable();
        }

        public void Update(T entity)
        {
            table.Update(entity);
        }

        public async Task SaveChangesAsync()
        {
            await _context.SaveChangesAsync();
        }

        public async Task<bool> IsExistAsync(Expression<Func<T, bool>> filter)
        {
            return await table.AnyAsync(filter);
        }

        public void RemoveRange(IEnumerable<T> entities)
        {
            table.RemoveRange(entities);
        }

        public void Remove(T entity)
        {
            table.Remove(entity);
        }
    }
}
