using System;
using System.Collections.Generic;
using System.Text;
using AutoMapper;
using E_Commerce.Application.DTOs.Baskets;
using E_Commerce.Domain.Entities.Beskets;

namespace E_Commerce.Application.MappingProfiles.Beskets
{
    public class BesketProfile : Profile
    {
        public BesketProfile()
        {
            CreateMap<CustomerBesket, BasketDto>().ReverseMap();
            CreateMap<BasketItem, BasketItemDto>().ReverseMap();
        }
    }
}
