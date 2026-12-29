using System.Threading.Tasks;
using Microsoft.Kiota.Abstractions.Authentication;
using Microsoft.Kiota.Http.HttpClientLibrary;
using Soenneker.Tests.HostedUnit;

namespace Soenneker.Databento.OpenApiClient.Tests;

[ClassDataSource<Host>(Shared = SharedType.PerTestSession)]
public sealed class DatabentoOpenApiClientTests : HostedUnitTest
{
    public DatabentoOpenApiClientTests(Host host) : base(host)
    {
    }

    [Test]
    public async Task BuildsProviderRequest()
    {
        using var adapter = new HttpClientRequestAdapter(new AnonymousAuthenticationProvider());
        var client = new DatabentoOpenApiClient(adapter);
        var request = client.MetadataList_schemas.ToGetRequestInformation(q => q.QueryParameters.Dataset = "XNAS.ITCH");
        await Assert.That(request.URI.AbsoluteUri).IsEqualTo("https://hist.databento.com/v0/metadata.list_schemas?dataset=XNAS.ITCH");
    }

    [Test]
    public async Task SerializesRangeAsFormData()
    {
        using var adapter = new HttpClientRequestAdapter(new AnonymousAuthenticationProvider());
        var client = new DatabentoOpenApiClient(adapter);
        var request = client.TimeseriesGet_range.ToPostRequestInformation(new Models.RangeRequest
        {
            Dataset = "XNAS.ITCH", Schema = "imbalance", Symbols = "AAPL,MSFT", Start = "2026-02-20"
        });
        await Assert.That(request.URI.AbsoluteUri).IsEqualTo("https://hist.databento.com/v0/timeseries.get_range");
        using var reader = new System.IO.StreamReader(request.Content!);
        string body = System.Uri.UnescapeDataString(await reader.ReadToEndAsync());
        await Assert.That(body).Contains("schema=imbalance");
        await Assert.That(body).Contains("symbols=AAPL,MSFT");
    }
}
