using BookStore.RepositoryLayer.Context;
using BookStore.RepositoryLayer.Interface;
using BookStore.RepositoryLayer.Service;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace BookStore.RepositoryLayer.Extensions
{
    public static class RepositoryLayerExtensions
    {
        /// <summary>
        /// Registers the DbContext (PostgreSQL) and the generic repository for every entity.
        /// Called once from Program.cs: builder.Services.AddRepositoryLayer(connectionString);
        /// </summary>
        public static IServiceCollection AddRepositoryLayer(this IServiceCollection services, string connectionString)
        {
            services.AddDbContext<BookStoreDbContext>(options =>
                options.UseNpgsql(connectionString));

            // Open generic: IGenericRepository<BookEntity>, IGenericRepository<CartEntity>, ...
            // all resolve automatically, no per-entity registration needed.
            services.AddScoped(typeof(IGenericRepository<>), typeof(GenericRepository<>));

            return services;
        }
    }
}
