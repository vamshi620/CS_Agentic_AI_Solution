using AutoQ.AgenticAI.Domain.Interfaces;
using AutoQ.AgenticAI.Infrastructure.AI;
using AutoQ.AgenticAI.Infrastructure.Cache;
using AutoQ.AgenticAI.Infrastructure.Http;
using AutoQ.AgenticAI.Infrastructure.Messaging;
using AutoQ.AgenticAI.Infrastructure.Services;
using Azure.Messaging.ServiceBus;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Http.Resilience;
using StackExchange.Redis;

namespace AutoQ.AgenticAI.Infrastructure.Extensions;

public static class InfrastructureServiceExtensions
{
    public static IServiceCollection AddAutoQInfrastructure(this IServiceCollection services, IConfiguration config)
    {
        // HTTP Clients
        services.AddHttpClient("EnvironmentApi", client =>
        {
            client.BaseAddress = new Uri(config["EnvironmentApi:BaseUrl"] ?? throw new InvalidOperationException());
            client.DefaultRequestHeaders.Add("x-api-key", config["EnvironmentApi:ApiKey"]);
        })
        .AddStandardResilienceHandler();

        services.AddHttpClient("QnxtApi", client =>
        {
            client.BaseAddress = new Uri(config["QnxtApi:BaseUrl"] ?? "http://localhost:5000");
        })
        .AddStandardResilienceHandler();

        // Redis
        services.AddSingleton<IConnectionMultiplexer>(sp => 
            ConnectionMultiplexer.Connect(config.GetConnectionString("Redis") ?? "localhost:6379"));

        // Service Bus
        services.AddSingleton(sp => 
            new ServiceBusClient(config.GetConnectionString("ServiceBus")));

        // Services
        services.AddSingleton<IConnectionStringCache, ConnectionStringCache>();
        services.AddSingleton<ISemanticCacheService, SemanticCacheService>();
        services.AddSingleton<IMessageBroker, ServiceBusMessageBroker>();
        
        services.AddTransient<IEnvironmentResolver, EnvironmentResolverService>();
        services.AddTransient<EnvironmentApiClient>();
        services.AddTransient<IQnxtApiClient, QnxtApiClient>();
        
        // AI Services
        services.AddSingleton<ITokenBudgetManager, TokenBudgetManager>();
        services.AddSingleton<IModelRouter, ModelRouter>();

        return services;
    }
}
