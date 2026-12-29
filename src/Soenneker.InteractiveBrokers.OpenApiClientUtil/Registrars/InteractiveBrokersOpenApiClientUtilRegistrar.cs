using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Soenneker.InteractiveBrokers.HttpClients.Registrars;
using Soenneker.InteractiveBrokers.OpenApiClientUtil.Abstract;

namespace Soenneker.InteractiveBrokers.OpenApiClientUtil.Registrars;

/// <summary>
/// Registers the OpenAPI client utility for dependency injection.
/// </summary>
public static class InteractiveBrokersOpenApiClientUtilRegistrar
{
    /// <summary>
    /// Adds <see cref="InteractiveBrokersOpenApiClientUtil"/> as a singleton service. <para/>
    /// </summary>
    public static IServiceCollection AddInteractiveBrokersOpenApiClientUtilAsSingleton(this IServiceCollection services)
    {
        services.AddInteractiveBrokersOpenApiHttpClientAsSingleton()
                .TryAddSingleton<IInteractiveBrokersOpenApiClientUtil, InteractiveBrokersOpenApiClientUtil>();

        return services;
    }

    /// <summary>
    /// Adds <see cref="InteractiveBrokersOpenApiClientUtil"/> as a scoped service. <para/>
    /// </summary>
    public static IServiceCollection AddInteractiveBrokersOpenApiClientUtilAsScoped(this IServiceCollection services)
    {
        services.AddInteractiveBrokersOpenApiHttpClientAsSingleton()
                .TryAddScoped<IInteractiveBrokersOpenApiClientUtil, InteractiveBrokersOpenApiClientUtil>();

        return services;
    }
}
