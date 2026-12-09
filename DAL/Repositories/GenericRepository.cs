using Microsoft.EntityFrameworkCore;
using Repositories.Extensions;
using System.Linq.Expressions;
namespace Repositories.Repositories
{
    public class GenericRepository<TEntity> where TEntity : class
    {
        protected readonly DbContext _dbContext;

        public GenericRepository(DbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task<TEntity?> GetAsync(
            Func<IQueryable<TEntity>, IQueryable<TEntity>>? includes = null,
            IEnumerable<Expression<Func<TEntity, bool>>>? filters = null)
        {
            IQueryable<TEntity> query = _dbContext.Set<TEntity>();

            // Include navigációs property-k
            if (includes != null)
            {
                query = includes(query);
            }

            // Filterek alkalmazása
            query = query.ApplyFilters(filters);

            return await query.FirstOrDefaultAsync();
        }
    }
}
