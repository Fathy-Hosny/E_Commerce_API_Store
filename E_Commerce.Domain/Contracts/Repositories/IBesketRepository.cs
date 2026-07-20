using System;
using System.Collections.Generic;
using System.Text;
using E_Commerce.Domain.Entities.Beskets;

namespace E_Commerce.Domain.Contracts.Repositories
{
    public interface IBesketRepository
    {
        Task<CustomerBesket?> GetBasketAsync(string basketId, CancellationToken ct = default);
        Task<CustomerBesket?> CreateorUpdateBasketAsync(CustomerBesket basket,TimeSpan? timetoLive = default, CancellationToken ct = default);
        Task<bool> DeleteBasketAsync(string basketId, CancellationToken ct = default);

    }
}
