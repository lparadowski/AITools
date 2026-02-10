using AITools.Application.Factory;
using AITools.Application.Services;
using AITools.Application.Services.Claude;
using Microsoft.Extensions.DependencyInjection;

namespace AITools.Application;

public static class ServiceCollectionExtensions
{
	public static IServiceCollection AddApplicationServices(this IServiceCollection services)
	{
		services.AddScoped<ICustomerService, CustomerService>();
		services.AddScoped<IInvoiceService, InvoiceService>();
		services.AddScoped<ClaudeSonnet45Service>();
		services.AddScoped<ClaudeHaiku35Service>();
		services.AddScoped<IAIServiceFactory, AIServiceFactory>();

		return services;
	}
}