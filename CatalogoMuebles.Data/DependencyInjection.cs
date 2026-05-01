using CatalogoMuebles.Core.Interfaces;
using CatalogoMuebles.Data.Repositories;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace CatalogoMuebles.Data
{
    public static class DependencyInjection
    {
        public static IServiceCollection AddDataServices(this IServiceCollection services, string connectionString)
        {
            // Configure Entity Framework with SQL Server
            services.AddDbContext<AppDbContext>(options =>
                options.UseSqlServer(connectionString));

            // Register the Generic Repository
            // This allows injecting IGenericRepository<T> into your services or components
            services.AddScoped(typeof(IGenericRepository<>), typeof(GenericRepository<>));

            return services;
        }
    }
}