using System.Linq.Expressions;
using Krznaric_AADBDT.Models;

namespace Krznaric_AADBDT.Extensions
{
    public static class QueryExtensions
    {
        public static IQueryable<Photo> WhereIf(this IQueryable<Photo> query, bool condition, Expression<Func<Photo, bool>> predicate)
        {
            return condition ? query.Where(predicate) : query;
        }
    }
}