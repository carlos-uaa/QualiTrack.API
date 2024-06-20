using DocumentFormat.OpenXml.Office.CoverPageProps;
using System.Linq.Expressions;

namespace DigitalPIR.Server.Services.Extensions
{
    public static class QueryExtensions
    {
        public static IOrderedQueryable<TSource> OrderByDynamic<TSource, TKey>(
            this IQueryable<TSource> source,
            Expression<Func<TSource, TKey>> keySelector,
            int? order)
        {
            switch (order)
            {
                case 1:
                    return source.OrderBy(keySelector);
                case 2:
                    return source.OrderByDescending(keySelector);
                default:
                    return (IOrderedQueryable<TSource>)source;
            }
        }


        public static IQueryable<TSource> ReverseDynamic<TSource>(this IQueryable<TSource> source, bool reverseFlag)
        {
            if (reverseFlag) { return source.Reverse(); }
            else { return source; }
        }
                
    }
}
