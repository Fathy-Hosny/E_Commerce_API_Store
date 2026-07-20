using System;
using System.Collections.Generic;
using System.Text;
using E_Commerce.Application.Common;
using E_Commerce.Application.DTOs.Baskets;

namespace E_Commerce.Application.Services.Contracts
{
    public interface IBesketService
    {
        //Get Basket by Id => basketId => BesketDto
        Task<Result<BasketDto>> GetBasketByIdAsync(string basketId, CancellationToken ct = default);

        //Create or Update Basket => BesketDto => BesketDto after update or create
        Task<Result<BasketDto>> CreateOrUpdateBasketAsync(BasketDto basket,TimeSpan? timetolive = default, CancellationToken ct = default);
        //Delete Basket by Id => basketId => bool
        Task<Result<bool>> DeleteBasketAsync(string basketId, CancellationToken ct = default);
    }
}
