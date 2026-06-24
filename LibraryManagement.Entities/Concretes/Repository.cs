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
            if (include.Length == 0)
            {
                return await query.ToListAsync();
            }
            if (include.Length != 0)
            {
                if (include.Length == 1)
                {
                    query = query.Include(include[0]);
                }
                else if (include.Length == 2)
                {
                    query = query.Include(include[0]).Include(include[1]);
                }
            }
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

        public async Task<T?> GetByFilterAsync(Expression<Func<T, bool>> filter, params string[] include)
        {
            var query = table.AsQueryable();
            if (include.Length == 0)
            {
                return await query.FirstOrDefaultAsync(filter);
            }
            if (include.Length != 0)
            {
                if (include.Length == 1)
                {
                    query = query.Include(include[0]);
                }
                else if (include.Length == 2)
                {
                    query = query.Include(include[0]).Include(include[1]);
                }
            }
            return await query.FirstOrDefaultAsync(filter);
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
    }
}
