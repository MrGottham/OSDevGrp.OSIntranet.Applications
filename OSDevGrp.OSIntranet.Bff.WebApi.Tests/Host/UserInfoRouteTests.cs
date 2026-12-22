using Moq;
using NUnit.Framework;
using OSDevGrp.OSIntranet.Bff.WebApi.Options;
using OSDevGrp.OSIntranet.Bff.WebApi.Security;
using System.IdentityModel.Tokens.Jwt;
using System.Net;
using System.Security.Claims;
using System.Text.Json;
using TokenClaimTypes = OSDevGrp.OSIntranet.Bff.DomainServices.Security.ClaimTypes;

namespace OSDevGrp.OSIntranet.Bff.WebApi.Tests.Host;

[TestFixture]
public class UserInfoRouteTests
{
    #region Private constants

    private const string SecurityUserInfo = "/api/security/userinfo";
    private const string HomeIndex = "/api/home/index";

    #endregion

    #region Tests

    [TestCase(SecurityUserInfo, true)]
    [TestCase(SecurityUserInfo, false)]
    [TestCase(HomeIndex, true)]
    [TestCase(HomeIndex, false)]
    [Category("IntegrationTest")]
    public async Task Get_WhenSignedIn_ReturnsOk(string route, bool hasMicrosoftToken)
    {
        using WebApiHostFactory factory = CreateFactory(hasMicrosoftToken);
        using HttpResponseMessage response = await GetAsync(factory, route, signedIn: true);

        Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.OK));
    }

    [TestCase(true, JsonValueKind.True)]
    [TestCase(false, JsonValueKind.False)]
    [Category("IntegrationTest")]
    public async Task GetSecurityUserInfo_WhenSignedIn_ReturnsExternalContactsAccessBoolean(bool hasMicrosoftToken, JsonValueKind expected)
    {
        using WebApiHostFactory factory = CreateFactory(hasMicrosoftToken);
        using HttpResponseMessage response = await GetAsync(factory, SecurityUserInfo, signedIn: true);
        using JsonDocument body = await ReadJsonAsync(response);

        Assert.That(body.RootElement.GetProperty("hasExternalContactsAccess").ValueKind, Is.EqualTo(expected));
    }

    [TestCase(true, JsonValueKind.True)]
    [TestCase(false, JsonValueKind.False)]
    [Category("IntegrationTest")]
    public async Task GetHomeIndex_WhenSignedIn_ReturnsNestedExternalContactsAccessBoolean(bool hasMicrosoftToken, JsonValueKind expected)
    {
        using WebApiHostFactory factory = CreateFactory(hasMicrosoftToken);
        using HttpResponseMessage response = await GetAsync(factory, HomeIndex, signedIn: true);
        using JsonDocument body = await ReadJsonAsync(response);

        Assert.That(body.RootElement.GetProperty("userInfo").GetProperty("hasExternalContactsAccess").ValueKind, Is.EqualTo(expected));
    }

    [Test]
    [Category("IntegrationTest")]
    public async Task GetSecurityUserInfo_WhenAnonymous_ReturnsUnauthorizedInsteadOfRedirecting()
    {
        using WebApiHostFactory factory = new();
        using HttpResponseMessage response = await GetAsync(factory, SecurityUserInfo, signedIn: false);

        Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.Unauthorized));
    }

    [Test]
    [Category("IntegrationTest")]
    public async Task GetHomeIndex_WhenAnonymous_ReturnsOk()
    {
        using WebApiHostFactory factory = CreateFactory(hasMicrosoftToken: false);
        using HttpResponseMessage response = await GetAsync(factory, HomeIndex, signedIn: false);

        Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.OK));
    }

    [Test]
    [Category("IntegrationTest")]
    public async Task GetHomeIndex_WhenAnonymous_ReturnsNullUserInfo()
    {
        using WebApiHostFactory factory = CreateFactory(hasMicrosoftToken: false);
        using HttpResponseMessage response = await GetAsync(factory, HomeIndex, signedIn: false);
        using JsonDocument body = await ReadJsonAsync(response);

        Assert.That(body.RootElement.GetProperty("userInfo").ValueKind, Is.EqualTo(JsonValueKind.Null));
    }

    [Test]
    [Category("IntegrationTest")]
    public void StartHost_WhenOidcClientIdIsOmitted_ReportsMissingClientId()
    {
        using WebApiHostFactory factory = new(SecurityConfigurationKeys.OpenIdConnectClientId);

        Assert.That(() => factory.Server, Throws.InvalidOperationException.With.Message.StartsWith("ClientId was not given"));
    }

    #endregion

    #region Methods

    private static WebApiHostFactory CreateFactory(bool hasMicrosoftToken)
    {
        DateTimeOffset expires = DateTimeOffset.UtcNow.AddHours(1);
        Claim[] accessTokenClaims = hasMicrosoftToken
            ? [new Claim(TokenClaimTypes.MicrosoftTokenClaimType, Convert.ToBase64String(JsonSerializer.SerializeToUtf8Bytes(new { Expires = expires.UtcDateTime })))]
            : [];
        string accessToken = new JwtSecurityTokenHandler().WriteToken(new JwtSecurityToken(claims: accessTokenClaims));
        LocalToken token = new("Bearer", accessToken, expires, TimeProvider.System);

        WebApiHostFactory factory = new();
        factory.TokenStorageMock.Setup(storage => storage.GetTokenAsync(It.IsAny<ClaimsPrincipal>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(token);
        return factory;
    }

    private static async Task<HttpResponseMessage> GetAsync(WebApiHostFactory factory, string route, bool signedIn)
    {
        using HttpClient client = factory.CreateHttpsClient();
        using HttpRequestMessage request = new(HttpMethod.Get, route);
        if (signedIn)
        {
            HostAuthentication.AddInternalCookie(request, factory.Services);
        }

        return await client.SendAsync(request);
    }

    private static async Task<JsonDocument> ReadJsonAsync(HttpResponseMessage response)
    {
        await using Stream body = await response.Content.ReadAsStreamAsync();
        return await JsonDocument.ParseAsync(body);
    }

    #endregion
}