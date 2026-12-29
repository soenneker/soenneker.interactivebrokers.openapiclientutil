using Microsoft.Kiota.Abstractions.Authentication;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.Kiota.Http.HttpClientLibrary;
using Soenneker.Extensions.ValueTask;
using Soenneker.InteractiveBrokers.HttpClients.Abstract;
using Soenneker.InteractiveBrokers.OpenApiClientUtil.Abstract;
using Soenneker.InteractiveBrokers.OpenApiClient;
using Soenneker.Utils.AsyncSingleton;

namespace Soenneker.InteractiveBrokers.OpenApiClientUtil;

public sealed class InteractiveBrokersOpenApiClientUtil : IInteractiveBrokersOpenApiClientUtil
{
    private readonly AsyncSingleton<InteractiveBrokersOpenApiClient> _client;

    public InteractiveBrokersOpenApiClientUtil(IInteractiveBrokersOpenApiHttpClient httpClientUtil)
    {
        _client = new AsyncSingleton<InteractiveBrokersOpenApiClient>(async token =>
        {
            HttpClient httpClient = await httpClientUtil.Get(token).NoSync();

            var requestAdapter = new HttpClientRequestAdapter(new AnonymousAuthenticationProvider(), httpClient: httpClient)
            {
                BaseUrl = httpClient.BaseAddress!.AbsoluteUri.TrimEnd('/')
            };

            return new InteractiveBrokersOpenApiClient(requestAdapter);
        });
    }

    public ValueTask<InteractiveBrokersOpenApiClient> Get(CancellationToken cancellationToken = default)
    {
        return _client.Get(cancellationToken);
    }

    public void Dispose()
    {
        _client.Dispose();
    }

    public ValueTask DisposeAsync()
    {
        return _client.DisposeAsync();
    }
}
