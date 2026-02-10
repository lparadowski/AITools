using AITools.Application.Interfaces;
using AITools.Infrastructure.Cache;
using AITools.Infrastructure.Repository;
using AITools.Infrastructure.Services;
using AITools.Infrastructure.Settings;
using Microsoft.Extensions.DependencyInjection;
using MongoDB.Driver;
using System.Reflection;

namespace AITools.Infrastructure;

public static class ServiceCollectionExtensions
{
	public static IServiceCollection AddInfrastructureServices(this IServiceCollection services, InfrastructureSettings infrastructureSettings)
	{
		var assembly = Assembly.GetExecutingAssembly();

		services.AddSingleton(infrastructureSettings);
		services.AddScoped<ICustomerRepository, CustomerRepository>();
		services.AddScoped<IInvoiceRepository, InvoiceRepository>();
		services.AddScoped<IConversationCacheService, ConversationCacheService>();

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

		services.AddSingleton<IAnthropicMessageService, AnthropicMessageService>();

		return services;
	}
}