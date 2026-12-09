using System.Linq.Expressions;

namespace Repositories.Extensions
{
    public static class QueryableExtensions
    {
        public static IQueryable<TEntity> ApplyFilters<TEntity>(
            this IQueryable<TEntity> query,
            IEnumerable<Expression<Func<TEntity, bool>>>? filters)
        {
            if (filters == null)
                return query;

            foreach (var filter in filters)
            {
                query = query.Where(filter);
            }

            return query;
        }
    }
}
