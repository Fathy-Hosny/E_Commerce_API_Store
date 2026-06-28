using System;
using System.Collections.Generic;
using System.Text;
using E_Commerce.Domain.Common;
using E_Commerce.Domain.Contracts.Repositories;

namespace E_Commerce.Domain.Contracts
{
    public interface IUnitOfWork
    {
        Task<int> SaveChangesAsync(CancellationToken ct = default);

        IGenericRepository<TEntity, TKey> GetRepository<TEntity, TKey>() where TEntity : BaseEntity<TKey>;
    }
}
