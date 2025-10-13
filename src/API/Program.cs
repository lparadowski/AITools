using AITools.API.ExceptionHandler;
using AITools.API.Mappings;
using AITools.Application;
using AITools.Infrastructure;
using AITools.Infrastructure.Settings;
using Anthropic.SDK;
using Mapster;
using Microsoft.Extensions.Caching.Distributed;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace AITools.API;

public class Program
{
	public static void Main(string[] args)
	{
		var builder = WebApplication.CreateBuilder(args);

		builder.Services.AddControllers();
		builder.Services.AddApplicationServices();

		// Configure Mapster
		var mappingConfig = new MappingConfig();
		mappingConfig.Register(TypeAdapterConfig.GlobalSettings);

		// Add services to the container.
		var infrastructureSettings = builder.Configuration.GetSection("InfrastructureSettings").Get<InfrastructureSettings>();
		builder.Services.AddInfrastructureServices(infrastructureSettings!);
		// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
		builder.Services.AddEndpointsApiExplorer();
		builder.Services.AddSwaggerGen(options =>
		{
			options.SwaggerDoc("v1", new() { Title = "AITools API", Version = "v1" });
		});

		builder.Services.AddHealthChecks();

		builder.Services.AddApiVersioning()
			.AddApiExplorer(options =>
			{
				options.GroupNameFormat = "'v'VVV";
				options.SubstituteApiVersionInUrl = true;
			});

		builder.Services.AddExceptionHandler<GlobalExceptionHandler>();
		builder.Services.AddProblemDetails();

		builder.Services.AddSingleton(sp =>
			new AnthropicClient(builder.Configuration["AnthropicApiKey"]!));

		//Replace with Redis someday
		builder.Services.AddMemoryCache();
		builder.Services.AddSingleton<IDistributedCache, MemoryDistributedCache>();

		builder.Services.AddCors(corsOptions =>
			corsOptions.AddPolicy("AllowAll", builder =>
			{
				builder.AllowAnyOrigin()
				.AllowAnyMethod()
				.AllowAnyHeader()
				.SetPreflightMaxAge(TimeSpan.FromMinutes(10));
			}));

		builder.Services.ConfigureHttpJsonOptions(options =>
		{
			// Don't convert enums to strings - keep as numbers for TypeScript compatibility
			// options.SerializerOptions.Converters.Add(new JsonStringEnumConverter(JsonNamingPolicy.CamelCase));
			options.SerializerOptions.PropertyNameCaseInsensitive = true;
		});

		var app = builder.Build();

		// Configure the HTTP request pipeline.
		if (app.Environment.IsDevelopment())
		{
			app.UseSwagger();
			app.UseSwaggerUI(options =>
			{
				options.SwaggerEndpoint("/swagger/v1/swagger.json", "AITools API v1");
				options.DefaultModelsExpandDepth(-1); // Hide schemas section
			});
		}
		app.UseCors("AllowAll");

		app.UseHttpsRedirection();

		//app.UseAuthorization();

		app.MapControllers();

		app.MapHealthChecks("/health").AllowAnonymous();

		app.Run();
	}
}