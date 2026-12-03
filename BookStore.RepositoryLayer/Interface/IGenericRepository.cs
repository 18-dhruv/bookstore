using System.Linq.Expressions;

namespace BookStore.RepositoryLayer.Interface
{
    /// <summary>
    /// Common CRUD operations for every entity. Services inject IGenericRepository&lt;TEntity&gt;
    /// instead of writing a repository class per table.
    ///
    /// Write methods (Add / Update / Remove) only STAGE changes. Nothing reaches the database
    /// until SaveChangesAsync() is called. All repositories in one request share the same
    /// DbContext, so several staged changes (e.g. create order + reduce stock + clear cart)
    /// are committed together, atomically, by a single SaveChangesAsync().
    /// </summary>
    public interface IGenericRepository<TEntity> where TEntity : class
    {
        // ---------- Read ----------
        Task<TEntity?> GetByIdAsync(int id);
        Task<List<TEntity>> GetAllAsync();
        Task<List<TEntity>> FindAsync(Expression<Func<TEntity, bool>> predicate);
        Task<TEntity?> FirstOrDefaultAsync(Expression<Func<TEntity, bool>> predicate);
        Task<bool> ExistsAsync(Expression<Func<TEntity, bool>> predicate);
        Task<int> CountAsync(Expression<Func<TEntity, bool>>? predicate = null);

        /// <summary>
        /// Raw query for things the methods above can't do: Include(), sorting, paging, projections.
        /// No-tracking by default (fast, read-only). Pass false if you'll modify and save the results.
        /// </summary>
        IQueryable<TEntity> Query(bool asNoTracking = true);

        // ---------- Create ----------
        Task AddAsync(TEntity entity);
        Task AddRangeAsync(IEnumerable<TEntity> entities);

        // ---------- Update ----------
        void Update(TEntity entity);

        // ---------- Delete ----------
        void Remove(TEntity entity);
        void RemoveRange(IEnumerable<TEntity> entities);

        // ---------- Commit ----------
        /// <summary>Commits every staged change in this request. Returns rows affected.</summary>
        Task<int> SaveChangesAsync();
    }
}
