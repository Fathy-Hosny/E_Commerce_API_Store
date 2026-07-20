using System;
using System.Collections.Generic;
using System.Text;
using AutoMapper;
using E_Commerce.Application.Common;
using E_Commerce.Application.DTOs.Baskets;
using E_Commerce.Application.Services.Contracts;
using E_Commerce.Domain.Contracts.Repositories;
using E_Commerce.Domain.Entities.Beskets;

namespace E_Commerce.Application.Services.Classes
{
    public class BesketService(IBesketRepository basketRepository , IMapper mapper) : IBesketService
    {
        public async Task<Result<BasketDto>> CreateOrUpdateBasketAsync(BasketDto dto, TimeSpan? timetolive = null, CancellationToken ct = default)
        {
            var basket = mapper.Map<CustomerBesket>(dto);
            var result = await basketRepository.CreateorUpdateBasketAsync(basket, timetolive, ct);
            if (result is null)
            return Result<BasketDto>.Fail(Error.Failure("Basket.CreateorUpdate.Failure", "Failed Creation or Update the Basket "));

            return Result<BasketDto>.Ok(dto);
        }

        public async Task<Result<bool>> DeleteBasketAsync(string basketId, CancellationToken ct)
        {
            var basket = await basketRepository.GetBasketAsync(basketId, ct);
            if (basket is null)
                return Result<bool>.Fail(Error.NotFound("Basket.NotFound", $"Basket With The Specified Id {basketId} Is Not Found"));
            var result = await basketRepository.DeleteBasketAsync(basketId, ct);
           return result?
                Result<bool>.Ok(true) 
                : Result<bool>.Fail(Error.Failure("Basket.Delete.Failure", $"Can Not Delete The Basket With The Specified Id {basketId} "));
        }

        public async Task<Result<BasketDto>> GetBasketByIdAsync(string basketId, CancellationToken ct)
        {
            var basket = await basketRepository.GetBasketAsync(basketId, ct);
            if (basket is null)
                return Result<BasketDto>.Fail(Error.NotFound("Basket.NotFound", $"Basket With The Specified Id {basketId} Is Not Found"));
            var dto = mapper.Map<BasketDto>(basket);
            return Result<BasketDto>.Ok(dto);
        }
    }
}
