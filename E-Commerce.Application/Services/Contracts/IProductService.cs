using System;
using System.Collections.Generic;
using System.Text;
using E_Commerce.Application.DTOs.Products;
using E_Commerce.Domain.Entities.Products;

namespace E_Commerce.Application.Services.Contracts
{
    public interface IProductService
    {
        Task<IReadOnlyList<ProductDto>> GetAllProductsAsync(CancellationToken ct = default);

        Task<ProductDto?> GetProductByIdAsync(int  id, CancellationToken ct = default);
    }
}
