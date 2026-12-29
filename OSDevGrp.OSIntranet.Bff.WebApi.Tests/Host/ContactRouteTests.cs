using Microsoft.AspNetCore.OpenApi;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.OpenApi;
using Moq;
using NUnit.Framework;
using OSDevGrp.OSIntranet.Bff.ServiceGateways.Interfaces.Exceptions;
using OSDevGrp.OSIntranet.Bff.WebApi.Shared;
using OSDevGrp.OSIntranet.WebApi.ClientApi;
using System.Net;
using System.Text.Json;

namespace OSDevGrp.OSIntranet.Bff.WebApi.Tests.Host;

[TestFixture]
public class ContactRouteTests
{
    #region Private constants

    private const string ExternalIdentifier = "contact-host-test";
    private const string ContactRoute = "/api/contact/" + ExternalIdentifier;
    private const string ContactsRoute = "/api/contact/contacts";
    private const string ContactAliasRoute = "/api/contact";
    private const string BirthdaysOutOfRangeRoute = "/api/contact/withbirthdays?withinDays=366";
    private const string ForbiddenDetail = "You are not permitted to perform the requested operation.";
    private const string UpstreamForbiddenMessage = "Upstream forbidden message that must not reach the client.";
    private const string UpstreamNotFoundMessage = "Upstream not found message that must not reach the client.";
    private const string ProblemJsonMediaType = "application/problem+json";
    private const string FilterMarker = "9c1e";
    private const string EncodedFilterWithMarker = "privacy%20marker%20" + FilterMarker;
    private static readonly string TooLongFilterWithMarker = new string('a', ValidationValues.ContactFilterMaxLength) + FilterMarker;

    #endregion

    #region Tests

    [TestCase(ContactsRoute)]
    [TestCase(ContactAliasRoute)]
    [Category("IntegrationTest")]
    public async Task GetContacts_WhenFilterOmitted_ForwardsNullToGateway(string route)
    {
        List<string?> receivedFilters = [];
        using WebApiHostFactory factory = CreateContactsFactory(receivedFilters);
        _ = await GetAsync(factory, route);

        Assert.That(receivedFilters, Is.EqualTo(new[] { (string?)null }));
    }

    [TestCase(ContactsRoute)]
    [TestCase(ContactAliasRoute)]
    [Category("IntegrationTest")]
    public async Task GetContacts_WhenFilterEmpty_ForwardsEmptyStringToGateway(string route)
    {
        List<string?> receivedFilters = [];
        using WebApiHostFactory factory = CreateContactsFactory(receivedFilters);
        _ = await GetAsync(factory, route + "?filter=");

        Assert.That(receivedFilters, Is.EqualTo(new[] { string.Empty }));
    }

    [TestCase(ContactsRoute)]
    [TestCase(ContactAliasRoute)]
    [Category("IntegrationTest")]
    public async Task GetContacts_WhenFilterWhitespace_ForwardsWhitespaceToGateway(string route)
    {
        List<string?> receivedFilters = [];
        using WebApiHostFactory factory = CreateContactsFactory(receivedFilters);
        _ = await GetAsync(factory, route + "?filter=%20%20");

        Assert.That(receivedFilters, Is.EqualTo(new[] { "  " }));
    }

    [TestCase(ContactsRoute)]
    [TestCase(ContactAliasRoute)]
    [Category("IntegrationTest")]
    public async Task GetContacts_WhenFilterEncoded_ForwardsDecodedValueToGateway(string route)
    {
        List<string?> receivedFilters = [];
        using WebApiHostFactory factory = CreateContactsFactory(receivedFilters);
        _ = await GetAsync(factory, route + "?filter=%20a%20%26b%3D%2B%25%20");

        Assert.That(receivedFilters, Is.EqualTo(new[] { " a &b=+% " }));
    }

    [TestCase(ContactsRoute)]
    [TestCase(ContactAliasRoute)]
    [Category("IntegrationTest")]
    public async Task GetContacts_WhenFilterHasMaximumLength_ReturnsOk(string route)
    {
        using WebApiHostFactory factory = CreateContactsFactory([]);
        using HttpResponseMessage response = await GetAsync(factory, $"{route}?filter={new string('a', ValidationValues.ContactFilterMaxLength)}");

        Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.OK));
    }

    [TestCase(ContactsRoute)]
    [TestCase(ContactAliasRoute)]
    [Category("IntegrationTest")]
    public async Task GetContacts_WhenFilterHasMaximumLength_ForwardsFullValueToGateway(string route)
    {
        List<string?> receivedFilters = [];
        using WebApiHostFactory factory = CreateContactsFactory(receivedFilters);
        _ = await GetAsync(factory, $"{route}?filter={new string('a', ValidationValues.ContactFilterMaxLength)}");

        Assert.That(receivedFilters.Single()?.Length, Is.EqualTo(ValidationValues.ContactFilterMaxLength));
    }

    [TestCase(ContactsRoute)]
    [TestCase(ContactAliasRoute)]
    [Category("IntegrationTest")]
    public async Task GetContacts_WhenFilterIsMaximumLengthWhitespace_ForwardsWhitespaceToGateway(string route)
    {
        List<string?> receivedFilters = [];
        using WebApiHostFactory factory = CreateContactsFactory(receivedFilters);
        _ = await GetAsync(factory, $"{route}?filter={Uri.EscapeDataString(new string(' ', ValidationValues.ContactFilterMaxLength))}");

        Assert.That(receivedFilters, Is.EqualTo(new[] { new string(' ', ValidationValues.ContactFilterMaxLength) }));
    }

    [TestCase(ContactsRoute)]
    [TestCase(ContactAliasRoute)]
    [Category("IntegrationTest")]
    public async Task GetContacts_WhenAuthorized_ReturnsNoStoreCacheControl(string route)
    {
        using WebApiHostFactory factory = CreateContactsFactory(new List<string?>());
        using HttpResponseMessage response = await GetAsync(factory, route);

        Assert.That(response.Headers.CacheControl?.NoStore, Is.True);
    }

    [TestCase(ContactsRoute)]
    [TestCase(ContactAliasRoute)]
    [Category("IntegrationTest")]
    public async Task GetOpenApiDocument_WhenContactRoute_DescribesFilterAsQueryParameter(string route)
    {
        IOpenApiParameter? filter = await GetOpenApiFilterParameterAsync(route);

        Assert.That(filter?.In, Is.EqualTo(ParameterLocation.Query));
    }

    [TestCase(ContactsRoute)]
    [TestCase(ContactAliasRoute)]
    [Category("IntegrationTest")]
    public async Task GetOpenApiDocument_WhenContactRoute_DescribesFilterAsOptional(string route)
    {
        IOpenApiParameter? filter = await GetOpenApiFilterParameterAsync(route);

        Assert.That(filter?.Required, Is.False);
    }

    [TestCase(ContactsRoute)]
    [TestCase(ContactAliasRoute)]
    [Category("IntegrationTest")]
    public async Task GetOpenApiDocument_WhenContactRoute_DescribesFilterMinLengthAsZero(string route)
    {
        IOpenApiParameter? filter = await GetOpenApiFilterParameterAsync(route);

        Assert.That(filter?.Schema?.MinLength, Is.EqualTo(ValidationValues.ContactFilterMinLength));
    }

    [TestCase(ContactsRoute)]
    [TestCase(ContactAliasRoute)]
    [Category("IntegrationTest")]
    public async Task GetOpenApiDocument_WhenContactRoute_DescribesFilterMaxLengthAsMaximumFilterLength(string route)
    {
        IOpenApiParameter? filter = await GetOpenApiFilterParameterAsync(route);

        Assert.That(filter?.Schema?.MaxLength, Is.EqualTo(ValidationValues.ContactFilterMaxLength));
    }

    [TestCase(ContactsRoute)]
    [TestCase(ContactAliasRoute)]
    [Category("IntegrationTest")]
    public async Task GetContacts_WhenFilterExceedsMaximumLength_ReturnsBadRequest(string route)
    {
        using WebApiHostFactory factory = CreateContactsFactory([]);
        using HttpResponseMessage response = await GetAsync(factory, $"{route}?filter={new string('a', ValidationValues.ContactFilterMaxLength + 1)}");

        Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.BadRequest));
    }

    [TestCase(ContactsRoute)]
    [TestCase(ContactAliasRoute)]
    [Category("IntegrationTest")]
    public async Task GetContacts_WhenFilterExceedsMaximumLength_DoesNotCallGateway(string route)
    {
        List<string?> receivedFilters = [];
        using WebApiHostFactory factory = CreateContactsFactory(receivedFilters);
        _ = await GetAsync(factory, $"{route}?filter={new string('a', ValidationValues.ContactFilterMaxLength + 1)}");

        Assert.That(receivedFilters, Is.Empty);
    }

    [TestCase(ContactsRoute)]
    [TestCase(ContactAliasRoute)]
    [Category("IntegrationTest")]
    public async Task GetContacts_WhenWhitespaceFilterExceedsMaximumLength_ReturnsBadRequest(string route)
    {
        using WebApiHostFactory factory = CreateContactsFactory([]);
        string whitespace = string.Concat(Enumerable.Repeat("%20", ValidationValues.ContactFilterMaxLength + 1));
        using HttpResponseMessage response = await GetAsync(factory, $"{route}?filter={whitespace}");

        Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.BadRequest));
    }

    [TestCase(ContactsRoute)]
    [TestCase(ContactAliasRoute)]
    [Category("IntegrationTest")]
    public async Task GetContacts_WhenWhitespaceFilterExceedsMaximumLength_DoesNotCallGateway(string route)
    {
        List<string?> receivedFilters = [];
        using WebApiHostFactory factory = CreateContactsFactory(receivedFilters);
        string whitespace = string.Concat(Enumerable.Repeat("%20", ValidationValues.ContactFilterMaxLength + 1));
        _ = await GetAsync(factory, $"{route}?filter={whitespace}");

        Assert.That(receivedFilters, Is.Empty);
    }

    [TestCase(ContactsRoute)]
    [TestCase(ContactAliasRoute)]
    [Category("IntegrationTest")]
    public async Task GetContacts_WhenFilterRepeated_ReturnsBadRequest(string route)
    {
        using WebApiHostFactory factory = CreateContactsFactory([]);
        using HttpResponseMessage response = await GetAsync(factory, route + "?filter=first&filter=second");

        Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.BadRequest));
    }

    [TestCase(ContactsRoute)]
    [TestCase(ContactAliasRoute)]
    [Category("IntegrationTest")]
    public async Task GetContacts_WhenFilterRepeated_ReportsErrorForFilter(string route)
    {
        using WebApiHostFactory factory = CreateContactsFactory([]);
        using HttpResponseMessage response = await GetAsync(factory, route + "?filter=first&filter=second");
        using JsonDocument body = await ReadJsonAsync(response);

        Assert.That(body.RootElement.GetProperty("errors").TryGetProperty("filter", out _), Is.True);
    }

    [TestCase(ContactsRoute)]
    [TestCase(ContactAliasRoute)]
    [Category("IntegrationTest")]
    public async Task GetContacts_WhenFilterRepeated_DoesNotCallGateway(string route)
    {
        List<string?> receivedFilters = [];
        using WebApiHostFactory factory = CreateContactsFactory(receivedFilters);
        _ = await GetAsync(factory, route + "?filter=first&filter=second");

        Assert.That(receivedFilters, Is.Empty);
    }

    [TestCase(ContactsRoute)]
    [TestCase(ContactAliasRoute)]
    [Category("IntegrationTest")]
    public async Task GetContacts_WhenFilterRepeatedWithEmptyValues_ReturnsBadRequest(string route)
    {
        using WebApiHostFactory factory = CreateContactsFactory([]);
        using HttpResponseMessage response = await GetAsync(factory, route + "?filter=&filter=");

        Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.BadRequest));
    }

    [TestCase(ContactsRoute)]
    [TestCase(ContactAliasRoute)]
    [Category("IntegrationTest")]
    public async Task GetContacts_WhenFilterRepeatedWithEmptyValues_DoesNotCallGateway(string route)
    {
        List<string?> receivedFilters = [];
        using WebApiHostFactory factory = CreateContactsFactory(receivedFilters);
        _ = await GetAsync(factory, route + "?filter=&filter=");

        Assert.That(receivedFilters, Is.Empty);
    }

    [TestCase(ContactsRoute)]
    [TestCase(ContactAliasRoute)]
    [Category("IntegrationTest")]
    public async Task GetContacts_WhenFilterRepeatedWithOverlongValue_ReturnsBadRequest(string route)
    {
        using WebApiHostFactory factory = CreateContactsFactory([]);
        using HttpResponseMessage response = await GetAsync(factory, $"{route}?filter=valid&filter={new string('a', ValidationValues.ContactFilterMaxLength + 1)}");

        Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.BadRequest));
    }

    [TestCase(ContactsRoute)]
    [TestCase(ContactAliasRoute)]
    [Category("IntegrationTest")]
    public async Task GetContacts_WhenFilterRepeatedWithOverlongValue_DoesNotCallGateway(string route)
    {
        List<string?> receivedFilters = [];
        using WebApiHostFactory factory = CreateContactsFactory(receivedFilters);
        _ = await GetAsync(factory, $"{route}?filter=valid&filter={new string('a', ValidationValues.ContactFilterMaxLength + 1)}");

        Assert.That(receivedFilters, Is.Empty);
    }

    [TestCase(ContactsRoute)]
    [TestCase(ContactAliasRoute)]
    [Category("IntegrationTest")]
    public async Task GetContacts_WhenFilterRejected_DoesNotEchoSuppliedValue(string route)
    {
        using WebApiHostFactory factory = CreateContactsFactory([]);
        using HttpResponseMessage response = await GetAsync(factory, route + "?filter=echo-marker&filter=second");
        using JsonDocument body = await ReadJsonAsync(response);

        Assert.That(body.RootElement.GetRawText(), Does.Not.Contain("echo-marker"));
    }

    [TestCase(ContactsRoute)]
    [TestCase(ContactAliasRoute)]
    [Category("IntegrationTest")]
    public async Task GetContacts_WhenContactsPermissionMissing_ReturnsForbidden(string route)
    {
        using WebApiHostFactory factory = CreateContactsFactory([]);
        using HttpResponseMessage response = await GetAsync(factory, route + "?filter=value", withContactsPermission: false);

        Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.Forbidden));
    }

    [TestCase(ContactsRoute)]
    [TestCase(ContactAliasRoute)]
    [Category("IntegrationTest")]
    public async Task GetContacts_WhenContactsPermissionMissing_DoesNotCallGateway(string route)
    {
        List<string?> receivedFilters = [];
        using WebApiHostFactory factory = CreateContactsFactory(receivedFilters);
        _ = await GetAsync(factory, route + "?filter=value", withContactsPermission: false);

        Assert.That(receivedFilters, Is.Empty);
    }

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

    [TestCase(ContactsRoute)]
    [TestCase(ContactAliasRoute)]
    [Category("IntegrationTest")]
    public async Task GetContacts_WhenFilterContainsMarker_DoesNotReturnMarkerInResponse(string route)
    {
        using WebApiHostFactory factory = CreateContactsFactory(new List<string?>());
        using HttpResponseMessage response = await GetAsync(factory, route + "?filter=" + EncodedFilterWithMarker);

        Assert.That(await response.Content.ReadAsStringAsync(), Does.Not.Contain(FilterMarker));
    }

    [TestCase(ContactsRoute)]
    [TestCase(ContactAliasRoute)]
    [Category("IntegrationTest")]
    public async Task GetContacts_WhenFilterTooLong_DoesNotReturnMarkerInResponse(string route)
    {
        using WebApiHostFactory factory = CreateContactsFactory(new List<string?>());
        using HttpResponseMessage response = await GetAsync(factory, route + "?filter=" + TooLongFilterWithMarker);

        Assert.That(await response.Content.ReadAsStringAsync(), Does.Not.Contain(FilterMarker));
    }

    #endregion

    #region Methods

    private static async Task<IOpenApiParameter?> GetOpenApiFilterParameterAsync(string route)
    {
        using WebApiHostFactory factory = CreateFactory();
        IOpenApiDocumentProvider documentProvider = factory.Services.GetRequiredKeyedService<IOpenApiDocumentProvider>(ProgramHelper.GetOpenApiDocumentName());
        OpenApiDocument document = await documentProvider.GetOpenApiDocumentAsync();

        return document.Paths[route]?.Operations?[HttpMethod.Get]?.Parameters?.SingleOrDefault(parameter => parameter.Name == "filter");
    }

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

    private static WebApiHostFactory CreateContactsFactory(List<string?> receivedFilters)
    {
        WebApiHostFactory factory = CreateFactory();
        factory.ContactGatewayMock.Setup(gateway => gateway.GetContactsAsync(It.IsAny<string?>(), It.IsAny<CancellationToken>()))
            .Callback<string?, CancellationToken>((filter, _) => receivedFilters.Add(filter))
            .ReturnsAsync(Enumerable.Empty<ContactModel>());
        return factory;
    }

    private static async Task<HttpResponseMessage> GetAsync(WebApiHostFactory factory, string route, bool withContactsPermission = true)
    {
        using HttpClient client = factory.CreateHttpsClient();
        using HttpRequestMessage request = new(HttpMethod.Get, route);
        HostAuthentication.AddInternalCookie(request, factory.Services, withContactsPermission: withContactsPermission);

        return await client.SendAsync(request);
    }

    private static async Task<JsonDocument> ReadJsonAsync(HttpResponseMessage response)
    {
        await using Stream body = await response.Content.ReadAsStreamAsync();
        return await JsonDocument.ParseAsync(body);
    }

    #endregion
}