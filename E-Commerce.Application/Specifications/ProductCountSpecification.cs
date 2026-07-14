using System;
using System.Collections.Generic;
using System.Text;
using E_Commerce.Application.Common;
using E_Commerce.Domain.Entities.Products;

namespace E_Commerce.Application.Specifications
{
    public class ProductCountSpecification : BaseSpecifications<Product, int>
    {

        public ProductCountSpecification(ProductQueryParams queryParams) : base
                   (
                   p => (!queryParams.BrandId.HasValue || p.BrandId == queryParams.BrandId)
                   && (!queryParams.TypeId.HasValue || p.TypeId == queryParams.TypeId)
                   && (string.IsNullOrWhiteSpace(queryParams.SearchValue) || p.Name.ToLower().Contains(queryParams.SearchValue.ToLower()))


                   )
        {
           
        }


    }

}
