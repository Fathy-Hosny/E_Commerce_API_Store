using System;
using System.Collections.Generic;
using System.Text;
using E_Commerce.Domain.Common;

namespace E_Commerce.Domain.Entities.Products
{
    public class Product : BaseEntity<int>
    {

        public string Name { get; set; }
        public string Description { get; set; }
        public string PictureUrl { get; set; }
        public decimal Price { get; set; }
        public int BrandId { get; set; }
        public ProductBrand Brand { get; set; }
        public int TypeId { get; set; }
        public ProductType Type { get; set; }
    }
}
