using System;
using System.Collections.Generic;
using System.Text;
using System.Text.Json;
using E_Commerce.Domain.Contracts.Repositories;
using E_Commerce.Domain.Entities.Beskets;
using StackExchange.Redis;

namespace E_Commerce.Infrastructure.Repositories
{
       public class BasksitRepository(IConnectionMultiplexer connection) : IBesketRepository
    {

        private readonly IDatabase _database = connection.GetDatabase();

        public async Task<CustomerBesket?> GetBasketAsync(string basketId, CancellationToken ct = default)
        {
          var value = await _database.StringGetAsync(basketId);
                if (value.IsNullOrEmpty)  return null;
            var basket = JsonSerializer.Deserialize<CustomerBesket>((string)value!);
            if (basket is null) return null;
            return basket;
        }

        public async Task<CustomerBesket?> CreateorUpdateBasketAsync(CustomerBesket basket, TimeSpan? timetoLive = null, CancellationToken ct = default)
        {
            var value = JsonSerializer.Serialize(basket);
         var result= await  _database.StringSetAsync(basket.Id, value, timetoLive?? TimeSpan.FromDays(7));

            return result ? basket : null;
        }

        public async Task<bool> DeleteBasketAsync(string basketId, CancellationToken ct = default)
        => await _database.KeyDeleteAsync(basketId);
        

       
    }
}
