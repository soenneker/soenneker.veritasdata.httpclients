using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Soenneker.VeritasData.HttpClients.Abstract;
using Soenneker.Utils.HttpClientCache.Registrar;

namespace Soenneker.VeritasData.HttpClients.Registrars;

/// <summary>
/// Registers the OpenAPI HttpClient wrapper for dependency injection.
/// </summary>
public static class VeritasDataOpenApiHttpClientRegistrar
{
    /// <summary>
    /// Adds <see cref="VeritasDataOpenApiHttpClient"/> as a singleton service. <para/>
    /// </summary>
    public static IServiceCollection AddVeritasDataOpenApiHttpClientAsSingleton(this IServiceCollection services)
    {
        services.AddHttpClientCacheAsSingleton()
                .TryAddSingleton<IVeritasDataOpenApiHttpClient, VeritasDataOpenApiHttpClient>();

        return services;
    }

    /// <summary>
    /// Adds <see cref="VeritasDataOpenApiHttpClient"/> as a scoped service. <para/>
    /// </summary>
    public static IServiceCollection AddVeritasDataOpenApiHttpClientAsScoped(this IServiceCollection services)
    {
        services.AddHttpClientCacheAsSingleton()
                .TryAddScoped<IVeritasDataOpenApiHttpClient, VeritasDataOpenApiHttpClient>();

        return services;
    }
}
