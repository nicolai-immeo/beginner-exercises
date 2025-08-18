using exercise_2.Infrastructure;
using exercise_2.Infrastructure.Repository;
using exercise_2.Services;
using Microsoft.Azure.Functions.Worker;
using Microsoft.Azure.Functions.Worker.Builder;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Options;

var builder = FunctionsApplication.CreateBuilder(args);

builder.ConfigureFunctionsWebApplication();
var isDevelopment = builder.Environment.IsDevelopment();

builder
    .Services.AddApplicationInsightsTelemetryWorkerService()
    .ConfigureFunctionsApplicationInsights();

builder.Services.AddOptions<CosmosOptions>()
    .Bind(builder.Configuration.GetSection("Cosmos"))
    .Validate(o => !string.IsNullOrEmpty(o.ConnectionString), "Cosmos ConnectionString is required.")
    .ValidateOnStart();

builder.Services.AddSingleton(sp =>
{
    var options = sp.GetRequiredService<IOptions<CosmosOptions>>().Value;
    return CosmosClientFactory.GetCosmosClient(options, isDevelopment);
});

builder.Services.AddSingleton<ICosmosContainerProvider, CosmosContainerProvider>();
builder.Services.AddHostedService<CosmosInitializer>();

builder.Services.AddSingleton<IOrderService, OrderService>();
builder.Services.AddSingleton<IOrdersRepository, CosmosOrdersRepository>();

builder.Build().Run();
