using System.Linq.Expressions;
using BookStore.RepositoryLayer.Context;
using BookStore.RepositoryLayer.Interface;
using Microsoft.EntityFrameworkCore;

namespace BookStore.RepositoryLayer.Service
{
    public class GenericRepository<TEntity> : IGenericRepository<TEntity> where TEntity : class
    {
        private readonly BookStoreDbContext _context;
        private readonly DbSet<TEntity> _dbSet;

        public GenericRepository(BookStoreDbContext context)
        {
            _context = context;
            _dbSet = context.Set<TEntity>();
        }

        // ---------- Read ----------
        public async Task<TEntity?> GetByIdAsync(int id)
            => await _dbSet.FindAsync(id);

        public async Task<List<TEntity>> GetAllAsync()
            => await _dbSet.AsNoTracking().ToListAsync();

        public async Task<List<TEntity>> FindAsync(Expression<Func<TEntity, bool>> predicate)
            => await _dbSet.AsNoTracking().Where(predicate).ToListAsync();

        // Tracked on purpose: this is the usual "load it, change it, save it" entry point.
        public async Task<TEntity?> FirstOrDefaultAsync(Expression<Func<TEntity, bool>> predicate)
            => await _dbSet.FirstOrDefaultAsync(predicate);

        public async Task<bool> ExistsAsync(Expression<Func<TEntity, bool>> predicate)
            => await _dbSet.AnyAsync(predicate);

        public async Task<int> CountAsync(Expression<Func<TEntity, bool>>? predicate = null)
            => predicate is null
                ? await _dbSet.CountAsync()
                : await _dbSet.CountAsync(predicate);

        public IQueryable<TEntity> Query(bool asNoTracking = true)
            => asNoTracking ? _dbSet.AsNoTracking() : _dbSet;

        // ---------- Create ----------
        public async Task AddAsync(TEntity entity)
            => await _dbSet.AddAsync(entity);

        public async Task AddRangeAsync(IEnumerable<TEntity> entities)
            => await _dbSet.AddRangeAsync(entities);

        // ---------- Update ----------
        public void Update(TEntity entity)
            => _dbSet.Update(entity);

        // ---------- Delete ----------
        public void Remove(TEntity entity)
            => _dbSet.Remove(entity);

        public void RemoveRange(IEnumerable<TEntity> entities)
            => _dbSet.RemoveRange(entities);

        // ---------- Commit ----------
        public async Task<int> SaveChangesAsync()
            => await _context.SaveChangesAsync();
    }
}
