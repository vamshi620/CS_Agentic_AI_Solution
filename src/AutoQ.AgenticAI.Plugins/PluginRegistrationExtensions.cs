using Microsoft.Extensions.DependencyInjection;

namespace AutoQ.AgenticAI.Plugins;

public static class PluginRegistrationExtensions
{
    public static IServiceCollection AddAutoQPlugins(this IServiceCollection services)
    {
        services.AddTransient<EnvironmentResolverPlugin>();
        services.AddTransient<QnxtApiPlugin>();
        services.AddTransient<ServiceBusPlugin>();
        services.AddTransient<ClaimValidationPlugin>();

        return services;
    }
}
