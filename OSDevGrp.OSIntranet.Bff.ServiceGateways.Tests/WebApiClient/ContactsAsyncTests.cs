using NUnit.Framework;
using OSDevGrp.OSIntranet.Bff.ServiceGateways.Interfaces;
using OSDevGrp.OSIntranet.WebApi.ClientApi;
using System.Web;
using static OSDevGrp.OSIntranet.Bff.ServiceGateways.Tests.WebApiClient.WebApiClientTestHelper;
using ContactGatewayImplementation = OSDevGrp.OSIntranet.Bff.ServiceGateways.ContactGateway;

namespace OSDevGrp.OSIntranet.Bff.ServiceGateways.Tests.WebApiClient;

[TestFixture]
public class ContactsAsyncTests
{
    private const string ReservedCharactersFilter = "Ole & Co/ø+1 ?#%=";

    [Test]
    [Category("UnitTest")]
    public async Task ContactsAsync_WhenFilterIsNull_OmitsQueryString()
    {
        CapturingHttpMessageHandler handler = new();
        IWebApiClient sut = CreateSut(handler);

        await sut.ContactsAsync(null, ApiVersions.Version1_0, CancellationToken.None);

        Assert.That(handler.RequestUri?.ToString(), Is.EqualTo("http://localhost/api/Contact/contacts"));
    }

    [Test]
    [Category("UnitTest")]
    public async Task ContactsAsync_WhenFilterContainsReservedCharacters_RoundTripsFilter()
    {
        CapturingHttpMessageHandler handler = new();
        IWebApiClient sut = CreateSut(handler);

        await sut.ContactsAsync(ReservedCharactersFilter, ApiVersions.Version1_0, CancellationToken.None);

        Assert.That(HttpUtility.ParseQueryString(handler.RequestUri?.Query ?? string.Empty)["filter"], Is.EqualTo(ReservedCharactersFilter));
    }

    [Test]
    [Category("UnitTest")]
    public async Task ContactsAsync_WhenFilterIsEmpty_SendsEmptyFilterQueryParameter()
    {
        CapturingHttpMessageHandler handler = new();
        IWebApiClient sut = CreateSut(handler);

        await sut.ContactsAsync(string.Empty, ApiVersions.Version1_0, CancellationToken.None);

        Assert.That(HttpUtility.ParseQueryString(handler.RequestUri?.Query ?? string.Empty)["filter"], Is.EqualTo(string.Empty));
    }

    [Test]
    [Category("UnitTest")]
    public async Task ContactsAsync_WhenFilterIsWhitespace_SendsWhitespaceFilterUnchanged()
    {
        CapturingHttpMessageHandler handler = new();
        IWebApiClient sut = CreateSut(handler);

        await sut.ContactsAsync("   ", ApiVersions.Version1_0, CancellationToken.None);

        Assert.That(HttpUtility.ParseQueryString(handler.RequestUri?.Query ?? string.Empty)["filter"], Is.EqualTo("   "));
    }

    [Test]
    [Category("UnitTest")]
    public async Task GetContactsAsync_WhenCalledThroughContactGateway_ForwardsFilterToGeneratedClient()
    {
        CapturingHttpMessageHandler handler = new();
        IContactGateway sut = new ContactGatewayImplementation(CreateSut(handler));

        await sut.GetContactsAsync("   ", CancellationToken.None);

        Assert.That(HttpUtility.ParseQueryString(handler.RequestUri?.Query ?? string.Empty)["filter"], Is.EqualTo("   "));
    }
}