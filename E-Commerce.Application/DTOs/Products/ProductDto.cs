using System;
using System.Collections.Generic;
using System.Text;
using E_Commerce.Domain.Entities.Products;

namespace E_Commerce.Application.DTOs.Products
{
    public class ProductDto
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }
        public string PictureUrl { get; set; }
        public decimal Price { get; set; }
        public string ProductBrand { get; set; }
        public string ProductType { get; set; }

    }
}
