using System.Linq;
using System.Threading.Tasks;
using Soenneker.VeritasData.HttpClients.Abstract;
using Soenneker.Tests.HostedUnit;

namespace Soenneker.VeritasData.HttpClients.Tests;

[ClassDataSource<Host>(Shared = SharedType.PerTestSession)]
public sealed class VeritasDataOpenApiHttpClientTests : HostedUnitTest
{
    private readonly IVeritasDataOpenApiHttpClient _httpclient;

    public VeritasDataOpenApiHttpClientTests(Host host) : base(host)
    {
        _httpclient = Resolve<IVeritasDataOpenApiHttpClient>(true);
    }

    [Test]
    public async Task ConfiguresAndCachesClient()
    {
        var client = await _httpclient.Get();
        await Assert.That(client.BaseAddress?.AbsoluteUri).IsEqualTo("https://api.veritasdata.dev/");
        await Assert.That(client.DefaultRequestHeaders.GetValues("X-API-Key").Single()).IsEqualTo("unit-test-key");
        await Assert.That(ReferenceEquals(client, await _httpclient.Get())).IsTrue();
    }
}
