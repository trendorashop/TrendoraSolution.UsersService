using FluentValidation;
using Microsoft.Extensions.DependencyInjection;
using Trendora.Core.DTO;
using Trendora.Core.ServiceContract;
using Trendora.Core.Services;
using Trendora.Core.Validators;


namespace Trendora.Core;

public static class DependencyInjection
{

    //Extension method to add infrastructure services to the dependency injection
    //container
    public static IServiceCollection
        AddCore(this IServiceCollection services)
    {
        // Add services to the IoC container
        //Core services often include data access,
        //caching and other low-level components
        services.AddTransient<IUsersService, UsersService>();
   

        return services;
    }
}
