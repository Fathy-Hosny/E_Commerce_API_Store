using System;
using System.Collections.Generic;
using System.Text;
using AutoMapper;
using E_Commerce.Application.Common;
using E_Commerce.Application.DTOs.Products;
using E_Commerce.Application.Services.Contracts;
using E_Commerce.Application.Specifications;
using E_Commerce.Domain.Contracts;
using E_Commerce.Domain.Entities.Products;

namespace E_Commerce.Application.Services.Classes
{
    public class ProductService(IUnitOfWork unitOfWork , IMapper mapper) : IProductService
    {
        public async Task<Result<IReadOnlyList<BrandDto>>> GetAllBrandsAsync(CancellationToken ct = default)
        {
            var brands = await unitOfWork.GetRepository<ProductBrand, int>().GetAllAsync(ct);

            var brandDots = mapper.Map<IReadOnlyList<BrandDto>>(brands);

            return Result<IReadOnlyList<BrandDto>>.Ok(brandDots);
        }

        public async Task<Result<PaginationResult<ProductDto>>> GetAllProductsAsync(ProductQueryParams queryParams, CancellationToken ct = default)
        {
            var spacs = new ProductWithBrandAndTypeSpecifications(queryParams);

            var Products = await unitOfWork.GetRepository<Product, int>().GetAllAsync(spacs, ct);

            var ProductDots = mapper.Map<IReadOnlyList<ProductDto>>(Products);

            var countspacs = new ProductCountSpecification(queryParams);

            var totalCount = await unitOfWork.GetRepository<Product, int>().CountAsync(countspacs, ct);


            var value = new PaginationResult<ProductDto>(queryParams.PageIndex, queryParams.PageSize, totalCount, ProductDots);

            return Result<PaginationResult<ProductDto>>.Ok(value);
        }

        public async Task<Result<IReadOnlyList<TypDto>>> GetAllTypesAsync(CancellationToken ct = default)
        {
            var Types = await unitOfWork.GetRepository<ProductType, int>().GetAllAsync(ct);
            var TypDto = mapper.Map<IReadOnlyList<TypDto>>(Types);

            return Result<IReadOnlyList<TypDto>>.Ok(TypDto);
        }

        public async Task<Result<ProductDto>> GetProductByIdAsync(int id, CancellationToken ct = default)

        {
            var spacs = new ProductWithBrandAndTypeSpecifications(id);

            var Products = await unitOfWork.GetRepository<Product, int>().GetByIdAsync(spacs, ct);
            if (Products is null)
                return Result<ProductDto>.Fail(Error.NotFound("Product.NotFound", $"Product With Id {id} Is NotFound!"));




            var ProductDto = mapper.Map<ProductDto>(Products);

            return Result<ProductDto>.Ok(ProductDto);

        }
    }
}
