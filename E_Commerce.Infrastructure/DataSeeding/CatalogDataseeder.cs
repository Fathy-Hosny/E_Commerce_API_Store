using System;
using System.Collections.Generic;
using System.Text;
using System.Text.Json;
using E_Commerce.Domain.Common;
using E_Commerce.Domain.Contracts;
using E_Commerce.Domain.Entities.Products;
using E_Commerce.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace E_Commerce.Infrastructure.DataSeeding
{
    public class CatalogDataseeder(StoreDbContext context , ILogger<CatalogDataseeder> logger) : IDataSeeder
    {

        public async Task SeedDataAsync(CancellationToken ct = default)
        {
            try
            {
                //Check Data -> Exists And Updated

                var PendingMigrations = await context.Database.GetPendingMigrationsAsync();
                if (PendingMigrations.Any())
                {
                    await context.Database.MigrateAsync();
                }



                //seeding
                var seedrotpath = Path.Combine(AppContext.BaseDirectory, "DataSeed");

                //Brand
                await SeedIfEmptyAsync<ProductBrand, int>(seedrotpath, "brands.json", ct);
                //Type
                await SeedIfEmptyAsync<ProductType, int>(seedrotpath, "types.json", ct);

                //Product
                await SeedIfEmptyAsync<Product, int>(seedrotpath, "products.json", ct);

                var count = await context.SaveChangesAsync();
                if (count > 0 )
                  logger.LogInformation($"{count} Row Added");
                else
                    logger.LogInformation("DataBase Already Seeded");


            }
            catch (Exception ex)
            {
                logger.LogError(ex.Message);

            }
        }


        private async Task SeedIfEmptyAsync<TEntity, Tkey>(string rootPath, string fileName, CancellationToken ct = default) where TEntity : BaseEntity<Tkey>
        {
            if(await context.Set<TEntity>().AnyAsync())
            {
                var tableName = typeof(TEntity).Name;
                logger.LogWarning($"Table {tableName} Already Has Data");
                return;
            }

            var filePath = Path.Combine(rootPath, fileName);

            if (!File.Exists(filePath))
            {
                logger.LogWarning($"File {rootPath} Not Exist");
                return;
            }

            //seeding
           
            using var filestream = File.OpenRead(filePath);
            var options = new JsonSerializerOptions()
            {
                PropertyNameCaseInsensitive = true
            };
       var data = await JsonSerializer.DeserializeAsync<List<TEntity>>(filestream, options, ct);

            if (data != null && data.Any())
             await context.Set<TEntity>().AddRangeAsync(data);
            
           

        }
    }
}