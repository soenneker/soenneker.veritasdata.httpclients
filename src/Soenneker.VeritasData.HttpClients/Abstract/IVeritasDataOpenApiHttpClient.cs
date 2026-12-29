using System;
using System.Net.Http;
using System.Threading.Tasks;
using System.Threading;

namespace Soenneker.VeritasData.HttpClients.Abstract;

/// <summary>
/// A .NET thread-safe singleton HttpClient for VeritasData.
/// </summary>
public interface IVeritasDataOpenApiHttpClient : IDisposable, IAsyncDisposable
{
    /// <summary>Gets the cached VeritasData client.</summary>
    ValueTask<HttpClient> Get(CancellationToken cancellationToken = default);
}
