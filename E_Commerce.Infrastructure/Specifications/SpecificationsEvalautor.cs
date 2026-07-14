using System;
using System.Collections.Generic;
using System.Text;
using E_Commerce.Domain.Common;
using E_Commerce.Domain.Specifications;
using Microsoft.EntityFrameworkCore;

namespace E_Commerce.Infrastructure.Specifications
{
    public class SpecificationsEvalautor
    {
        public static IQueryable<TEntity> CreatQuery<TEntity, TKey>(IQueryable<TEntity> inputQuery, ISpecifications<TEntity, TKey> specs) where TEntity : BaseEntity<TKey>
        {
            var query = inputQuery;

            if (specs.Criteria != null)
            {
                query = query.Where(specs.Criteria);
            }

            if (specs.OrderBy != null)
            {
                query = query.OrderBy(specs.OrderBy);
            }
            else if (specs.OrderByDescending != null)
            {
                query = query.OrderByDescending(specs.OrderByDescending);
            }

            if (specs.IncludeExpression.Any())
            {
                query =  specs.IncludeExpression.Aggregate(query, (currentQuery, includeExpression) => currentQuery.Include(includeExpression));
            }

            if (specs.IsPaginated)
            {
                query = query.Skip(specs.Skip).Take(specs.Take);
            }



            return query;
        }
    }
}
