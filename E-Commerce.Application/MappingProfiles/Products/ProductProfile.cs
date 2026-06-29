using System;
using System.Collections.Generic;
using System.Text;
using AutoMapper;
using E_Commerce.Application.DTOs.Products;
using E_Commerce.Domain.Entities.Products;

namespace E_Commerce.Application.MappingProfiles.Products
{
    public class ProductProfile : Profile
    {
        public ProductProfile()
        {
            CreateMap<ProductBrand, BrandDto>();
            CreateMap<ProductType, TypDto>();
            CreateMap<Product, ProductDto>()
                .ForMember(D => D.ProductBrand, O => O.MapFrom(S => S.Brand.Name))
                .ForMember(D => D.ProductType, O => O.MapFrom(S => S.Type.Name))
                 //.ForMember(D => D.PictureUrl, O => O.MapFrom(S => $"/{S.PictureUrl}"))
                 .ForMember(D => D.PictureUrl, O => O.MapFrom<PictureUrlResolver>());
        }
    }
}
