using System.Threading.Tasks;
using Soenneker.InteractiveBrokers.OpenApiClientUtil.Abstract;
using Soenneker.Tests.HostedUnit;

namespace Soenneker.InteractiveBrokers.OpenApiClientUtil.Tests;

[ClassDataSource<Host>(Shared = SharedType.PerTestSession)]
public sealed class InteractiveBrokersOpenApiClientUtilTests : HostedUnitTest
{
    private readonly IInteractiveBrokersOpenApiClientUtil _openapiclientutil;

    public InteractiveBrokersOpenApiClientUtilTests(Host host) : base(host)
    {
        _openapiclientutil = Resolve<IInteractiveBrokersOpenApiClientUtil>(true);
    }

    [Test]
    public async Task UsesConfiguredBaseUrl()
    {
        var client = await _openapiclientutil.Get();
        var request = client.V1.Api.Iserver.Marketdata.Snapshot.ToGetRequestInformation(q => { q.QueryParameters.Conids = "265598"; q.QueryParameters.Fields = "7636"; });
        await Assert.That(request.URI.AbsoluteUri).IsEqualTo("https://example.invalid/proxy/v1/api/iserver/marketdata/snapshot?conids=265598&fields=7636");
        await Assert.That(ReferenceEquals(client, await _openapiclientutil.Get())).IsTrue();
    }
}
