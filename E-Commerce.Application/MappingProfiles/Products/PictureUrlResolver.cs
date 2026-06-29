using System;
using System.Collections.Generic;
using System.Text;
using AutoMapper;
using E_Commerce.Application.DTOs.Products;
using E_Commerce.Domain.Entities.Products;
using Microsoft.Extensions.Configuration;

namespace E_Commerce.Application.MappingProfiles.Products
{
    public class PictureUrlResolver(IConfiguration configuration ) : IValueResolver<Product, ProductDto, string>
    {
        public string Resolve(Product source, ProductDto destination, string destMember, ResolutionContext context)
        {
            return $"{configuration["BaseUrl"]}/{source.PictureUrl}";
        }
    }
}
