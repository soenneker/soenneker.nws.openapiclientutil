using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.Kiota.Abstractions.Authentication;
using Microsoft.Kiota.Http.HttpClientLibrary;
using Soenneker.Extensions.ValueTask;
using Soenneker.Nws.OpenApiClientUtil.Abstract;
using Soenneker.Nws.HttpClients.Abstract;
using Soenneker.Nws.OpenApiClient;
using Soenneker.Utils.AsyncSingleton;

namespace Soenneker.Nws.OpenApiClientUtil;

/// <inheritdoc cref="INwsOpenApiClientUtil" />
public sealed class NwsOpenApiClientUtil : INwsOpenApiClientUtil
{
    private static readonly AnonymousAuthenticationProvider _authenticationProvider = new();
    private readonly AsyncSingleton<NwsOpenApiClient> _client;

    public NwsOpenApiClientUtil(INwsOpenApiHttpClient httpClientUtil)
    {
        _client = new AsyncSingleton<NwsOpenApiClient>(httpClientUtil, static async (state, token) =>
        {
            var clientProvider = (INwsOpenApiHttpClient)state;
            HttpClient httpClient = await clientProvider.Get(token)
                                                        .NoSync();
            
            var requestAdapter = new HttpClientRequestAdapter(_authenticationProvider, httpClient: httpClient);

            return new NwsOpenApiClient(requestAdapter);
        });
    }

    public ValueTask<NwsOpenApiClient> Get(CancellationToken cancellationToken = default)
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
