using Soenneker.InteractiveBrokers.OpenApiClient;
using System;
using System.Threading;
using System.Threading.Tasks;

namespace Soenneker.InteractiveBrokers.OpenApiClientUtil.Abstract;

/// <summary>
/// Exposes a cached OpenAPI client instance.
/// </summary>
public interface IInteractiveBrokersOpenApiClientUtil : IDisposable, IAsyncDisposable
{
    /// <summary>Gets the cached InteractiveBrokers client.</summary>
    ValueTask<InteractiveBrokersOpenApiClient> Get(CancellationToken cancellationToken = default);
}
