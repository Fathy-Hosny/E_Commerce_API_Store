using System;
using System.Collections.Generic;
using System.Text;
using E_Commerce.Domain.Common;
using E_Commerce.Domain.Specifications;

namespace E_Commerce.Domain.Contracts.Repositories
{
    public interface IGenericRepository<TEntity, TKey> where TEntity : BaseEntity<TKey>
    {
        void Add(TEntity entity);
        void Update(TEntity entity);
        void Delete(TEntity entity);
        Task<TEntity?> GetByIdAsync(TKey id, CancellationToken ct = default);
        Task<TEntity?> GetByIdAsync(ISpecifications<TEntity, TKey> specs, CancellationToken ct = default);
        Task<IReadOnlyList<TEntity>> GetAllAsync(CancellationToken ct = default);
        Task<IReadOnlyList<TEntity>> GetAllAsync(ISpecifications<TEntity, TKey> specs, CancellationToken ct = default);
        Task<int> CountAsync(ISpecifications<TEntity, TKey> specs, CancellationToken ct = default);
    }
}
    