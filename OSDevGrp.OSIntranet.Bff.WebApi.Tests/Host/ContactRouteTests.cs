using Moq;
using NUnit.Framework;
using OSDevGrp.OSIntranet.Bff.ServiceGateways.Interfaces.Exceptions;
using System.Net;
using System.Text.Json;

namespace OSDevGrp.OSIntranet.Bff.WebApi.Tests.Host;

[TestFixture]
public class ContactRouteTests
{
    #region Private constants

    private const string ExternalIdentifier = "contact-host-test";
    private const string ContactRoute = "/api/contact/" + ExternalIdentifier;
    private const string BirthdaysOutOfRangeRoute = "/api/contact/withbirthdays?withinDays=366";
    private const string ForbiddenDetail = "You are not permitted to perform the requested operation.";
    private const string UpstreamForbiddenMessage = "Upstream forbidden message that must not reach the client.";
    private const string UpstreamNotFoundMessage = "Upstream not found message that must not reach the client.";
    private const string ProblemJsonMediaType = "application/problem+json";

    #endregion

    #region Tests

    [Test]
    [Category("IntegrationTest")]
    public async Task GetContact_WhenUpstreamForbidden_ReturnsForbidden()
    {
        using WebApiHostFactory factory = CreateFactoryWithContactFailure(new ServiceGatewayForbiddenException(UpstreamForbiddenMessage));
        using HttpResponseMessage response = await GetAsync(factory, ContactRoute);

        Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.Forbidden));
    }

    [Test]
    [Category("IntegrationTest")]
    public async Task GetContact_WhenUpstreamForbidden_ReturnsProblemJson()
    {
        using WebApiHostFactory factory = CreateFactoryWithContactFailure(new ServiceGatewayForbiddenException(UpstreamForbiddenMessage));
        using HttpResponseMessage response = await GetAsync(factory, ContactRoute);

        Assert.That(response.Content.Headers.ContentType?.MediaType, Is.EqualTo(ProblemJsonMediaType));
    }

    [Test]
    [Category("IntegrationTest")]
    public async Task GetContact_WhenUpstreamForbidden_ReturnsFixedPublicDetail()
    {
        using WebApiHostFactory factory = CreateFactoryWithContactFailure(new ServiceGatewayForbiddenException(UpstreamForbiddenMessage));
        using HttpResponseMessage response = await GetAsync(factory, ContactRoute);
        using JsonDocument body = await ReadJsonAsync(response);

        Assert.That(body.RootElement.GetProperty("detail").GetString(), Is.EqualTo(ForbiddenDetail));
    }

    [Test]
    [Category("IntegrationTest")]
    public async Task GetContact_WhenUpstreamForbidden_CallsGatewayWithIdentifier()
    {
        using WebApiHostFactory factory = CreateFactoryWithContactFailure(new ServiceGatewayForbiddenException(UpstreamForbiddenMessage));
        _ = await GetAsync(factory, ContactRoute);

        factory.ContactGatewayMock.Verify(gateway => gateway.GetContactAsync(ExternalIdentifier, It.IsAny<CancellationToken>()), Times.Once);
    }

    [Test]
    [Category("IntegrationTest")]
    public async Task GetContact_WhenUpstreamNotFound_ReturnsNotFound()
    {
        using WebApiHostFactory factory = CreateFactoryWithContactFailure(new ServiceGatewayNotFoundException(UpstreamNotFoundMessage));
        using HttpResponseMessage response = await GetAsync(factory, ContactRoute);

        Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.NotFound));
    }

    [Test]
    [Category("IntegrationTest")]
    public async Task GetContact_WhenUpstreamNotFound_CallsGatewayWithIdentifier()
    {
        using WebApiHostFactory factory = CreateFactoryWithContactFailure(new ServiceGatewayNotFoundException(UpstreamNotFoundMessage));
        _ = await GetAsync(factory, ContactRoute);

        factory.ContactGatewayMock.Verify(gateway => gateway.GetContactAsync(ExternalIdentifier, It.IsAny<CancellationToken>()), Times.Once);
    }

    [Test]
    [Category("IntegrationTest")]
    public async Task GetContact_WhenUpstreamNotFound_ReturnsProblemJson()
    {
        using WebApiHostFactory factory = CreateFactoryWithContactFailure(new ServiceGatewayNotFoundException(UpstreamNotFoundMessage));
        using HttpResponseMessage response = await GetAsync(factory, ContactRoute);

        Assert.That(response.Content.Headers.ContentType?.MediaType, Is.EqualTo(ProblemJsonMediaType));
    }

    [Test]
    [Category("IntegrationTest")]
    public async Task GetUpcomingBirthdays_WhenWithinDaysOutOfRange_ReturnsBadRequest()
    {
        using WebApiHostFactory factory = CreateFactory();
        using HttpResponseMessage response = await GetAsync(factory, BirthdaysOutOfRangeRoute);

        Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.BadRequest));
    }

    [Test]
    [Category("IntegrationTest")]
    public async Task GetUpcomingBirthdays_WhenWithinDaysOutOfRange_DoesNotCallGateway()
    {
        using WebApiHostFactory factory = CreateFactory();
        _ = await GetAsync(factory, BirthdaysOutOfRangeRoute);

        factory.ContactGatewayMock.Verify(gateway => gateway.GetUpcomingBirthdaysAsync(It.IsAny<int>(), It.IsAny<CancellationToken>()), Times.Never);
    }

    #endregion

    #region Methods

    private static WebApiHostFactory CreateFactory()
    {
        WebApiHostFactory factory = new();
        TokenStorageSetup.SetUpUsableToken(factory, hasMicrosoftToken: true);
        return factory;
    }

    private static WebApiHostFactory CreateFactoryWithContactFailure(Exception exception)
    {
        WebApiHostFactory factory = CreateFactory();
        factory.ContactGatewayMock.Setup(gateway => gateway.GetContactAsync(ExternalIdentifier, It.IsAny<CancellationToken>()))
            .ThrowsAsync(exception);
        return factory;
    }

    private static async Task<HttpResponseMessage> GetAsync(WebApiHostFactory factory, string route)
    {
        using HttpClient client = factory.CreateHttpsClient();
        using HttpRequestMessage request = new(HttpMethod.Get, route);
        HostAuthentication.AddInternalCookie(request, factory.Services);

        return await client.SendAsync(request);
    }

    private static async Task<JsonDocument> ReadJsonAsync(HttpResponseMessage response)
    {
        await using Stream body = await response.Content.ReadAsStreamAsync();
        return await JsonDocument.ParseAsync(body);
    }

    #endregion
}