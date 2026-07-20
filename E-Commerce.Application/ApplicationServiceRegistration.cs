using System;
using System.Collections.Generic;
using System.Text;
using E_Commerce.Application.Services.Classes;
using E_Commerce.Application.Services.Contracts;
using E_Commerce.Domain.Contracts;
using Microsoft.Extensions.DependencyInjection;

namespace E_Commerce.Application
{
    public static class ApplicationServiceRegistration
    {
        public static IServiceCollection AddApplicationService(this IServiceCollection services)
        {
            services.AddAutoMapper(c => { }, typeof(ApplicationServiceRegistration).Assembly);

            
            services.AddScoped<IProductService, ProductService>();
            services.AddScoped<IBesketService, BesketService>();

            return services;
        }
    }
}
