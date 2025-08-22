using Microsoft.Extensions.DependencyInjection;
using Trendora.Core.RepositoryContracts;
using Trendora.Infrastructure.DbContext;
using Trendora.Infrastructure.Repository;


namespace Trendora.Infrastructure
{
    public static class DependencyInjection
    {

        //Extension method to add infrastructure services to the dependency injection
        //container
        public static IServiceCollection
            AddInfrastructure(this IServiceCollection services)
        {
            // Add services to the IoC container
            //Infrastructure services often include data access,
            //caching and other low-level components

            services.AddTransient<IUsersRepository, UserRepository>();
            services.AddTransient<DapperDbContext>();

            return services;
        }
    }
}
