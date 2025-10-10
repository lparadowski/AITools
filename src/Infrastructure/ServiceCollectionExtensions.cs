using ClaudeTools.Application.Interfaces;
using ClaudeTools.Infrastructure.Repository;
using ClaudeTools.Infrastructure.Settings;
using Microsoft.Extensions.DependencyInjection;
using MongoDB.Driver;
using System.Reflection;

namespace ClaudeTools.Infrastructure;

public static class ServiceCollectionExtensions
{
    public static IServiceCollection AddInfrastructureServices(this IServiceCollection services, InfrastructureSettings infrastructureSettings)
    {
        var assembly = Assembly.GetExecutingAssembly();

        services.AddSingleton(infrastructureSettings);
        services.AddScoped<ICustomerRepository, CustomerRepository>();

        services.AddSingleton<IMongoClient>(provider =>
        {
            return new MongoClient(infrastructureSettings.ConnectionString);
        });

        services.AddScoped<IMongoDatabase>(provider =>
        {
            var client = provider.GetRequiredService<IMongoClient>();
            var databaseName = infrastructureSettings.DatabaseName;
            return client.GetDatabase(databaseName);
        });

        return services;
    }
}