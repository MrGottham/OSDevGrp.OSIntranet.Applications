using NUnit.Framework;
using OSDevGrp.OSIntranet.WebApi.ClientApi;
using System.Web;
using static OSDevGrp.OSIntranet.Bff.ServiceGateways.Tests.WebApiClient.WebApiClientTestHelper;

namespace OSDevGrp.OSIntranet.Bff.ServiceGateways.Tests.WebApiClient;

[TestFixture]
public class ContactAllAsyncTests
{
    private const string ReservedCharactersFilter = "Ole & Co/ø+1 ?#%=";

    [Test]
    [Category("UnitTest")]
    public async Task ContactAllAsync_WhenFilterIsNull_OmitsQueryString()
    {
        CapturingHttpMessageHandler handler = new();
        IWebApiClient sut = CreateSut(handler);

        await sut.ContactAllAsync(null, ApiVersions.Version1_0, CancellationToken.None);

        Assert.That(handler.RequestUri?.ToString(), Is.EqualTo("http://localhost/api/Contact"));
    }

    [Test]
    [Category("UnitTest")]
    public async Task ContactAllAsync_WhenFilterContainsReservedCharacters_RoundTripsFilter()
    {
        CapturingHttpMessageHandler handler = new();
        IWebApiClient sut = CreateSut(handler);

        await sut.ContactAllAsync(ReservedCharactersFilter, ApiVersions.Version1_0, CancellationToken.None);

        Assert.That(HttpUtility.ParseQueryString(handler.RequestUri?.Query ?? string.Empty)["filter"], Is.EqualTo(ReservedCharactersFilter));
    }
}