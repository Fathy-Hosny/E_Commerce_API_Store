using System;
using System.Collections.Generic;
using System.Linq.Expressions;
using System.Text;
using E_Commerce.Domain.Common;
using E_Commerce.Domain.Specifications;

namespace E_Commerce.Application.Specifications
{
    public class BaseSpecifications<TEntity, TKey> : ISpecifications<TEntity, TKey> where TEntity : BaseEntity<TKey>
    {
        public ICollection<Expression<Func<TEntity, object>>> IncludeExpression { get;  } = [];

        public Expression<Func<TEntity, bool>> Criteria { get; private set; }

        public Expression<Func<TEntity, object>>? OrderBy { get; private set; }

        public Expression<Func<TEntity, object>>? OrderByDescending { get; private set; }

        public int Take {  get; private set; }

        public int Skip { get; private set; }

        public bool IsPaginated { get; private set; }

        public BaseSpecifications(Expression<Func<TEntity, bool>> expression)
        {
            Criteria = expression;

        }

        protected void ApplyPagination(int PageIndex, int pageSize)
        {
            Take = pageSize;
            Skip = (PageIndex - 1) * pageSize;
            IsPaginated = true;
        }

        protected void AddOrderBy(Expression<Func<TEntity, object>> expression)
        {
            OrderBy = expression;
        }

        protected void AddOrderByDescending(Expression<Func<TEntity, object>> expression)
        {
            OrderByDescending = expression;
        }

        protected void AddInclude(Expression<Func<TEntity, object>> includeExpression)
        {
            IncludeExpression.Add(includeExpression);
        }

    }
}
