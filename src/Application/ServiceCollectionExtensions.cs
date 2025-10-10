using ClaudeTools.Application.Services;
using Microsoft.Extensions.DependencyInjection;

namespace ClaudeTools.Application;

public static class ServiceCollectionExtensions
{
    public static IServiceCollection AddApplicationServices(this IServiceCollection services)
    {
        services.AddScoped<ICustomerService, CustomerService>();

        return services;
    }
}