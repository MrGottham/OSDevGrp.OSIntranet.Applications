using AutoFixture;
using NUnit.Framework;
using OSDevGrp.OSIntranet.Bff.DomainServices.Interfaces.Security;
using System.Security.Claims;
using System.Text;
using System.Text.Json;

namespace OSDevGrp.OSIntranet.Bff.DomainServices.Tests.Security.UserHelper;

[TestFixture]
public class HasUsableMicrosoftTokenTests : UserHelperTestBase
{
    #region Private variables

    private Fixture? _fixture;

    #endregion

    [SetUp]
    public void SetUp()
    {
        _fixture = new Fixture();
    }

    [Test]
    [Category("UnitTest")]
    public void HasUsableMicrosoftToken_WhenMicrosoftTokenClaimExpiresInTheFuture_ReturnsTrue()
    {
        IPermissionChecker sut = CreatePermissionChecker();

        string accessToken = CreateAccessToken(new Claim(DomainServices.Security.ClaimTypes.MicrosoftTokenClaimType, CreateMicrosoftTokenClaimValue(DateTime.UtcNow.AddHours(1))));
        bool result = sut.HasUsableMicrosoftToken(accessToken);

        Assert.That(result, Is.True);
    }

    [Test]
    [Category("UnitTest")]
    public void HasUsableMicrosoftToken_WhenMicrosoftTokenClaimHasExpired_ReturnsFalse()
    {
        IPermissionChecker sut = CreatePermissionChecker();

        string accessToken = CreateAccessToken(new Claim(DomainServices.Security.ClaimTypes.MicrosoftTokenClaimType, CreateMicrosoftTokenClaimValue(DateTime.UtcNow.AddHours(-1))));
        bool result = sut.HasUsableMicrosoftToken(accessToken);

        Assert.That(result, Is.False);
    }

    [Test]
    [Category("UnitTest")]
    public void HasUsableMicrosoftToken_WhenAccessTokenDoesNotHaveMicrosoftTokenClaim_ReturnsFalse()
    {
        IPermissionChecker sut = CreatePermissionChecker();

        string accessToken = CreateAccessToken(new Claim(_fixture!.Create<string>(), _fixture!.Create<string>()));
        bool result = sut.HasUsableMicrosoftToken(accessToken);

        Assert.That(result, Is.False);
    }

    [Test]
    [Category("UnitTest")]
    public void HasUsableMicrosoftToken_WhenMicrosoftTokenClaimIsNotBase64_ReturnsFalse()
    {
        IPermissionChecker sut = CreatePermissionChecker();

        string accessToken = CreateAccessToken(new Claim(DomainServices.Security.ClaimTypes.MicrosoftTokenClaimType, "not base64!"));
        bool result = sut.HasUsableMicrosoftToken(accessToken);

        Assert.That(result, Is.False);
    }

    [Test]
    [Category("UnitTest")]
    public void HasUsableMicrosoftToken_WhenMicrosoftTokenClaimIsNotJson_ReturnsFalse()
    {
        IPermissionChecker sut = CreatePermissionChecker();

        string accessToken = CreateAccessToken(new Claim(DomainServices.Security.ClaimTypes.MicrosoftTokenClaimType, Convert.ToBase64String(Encoding.UTF8.GetBytes("not json"))));
        bool result = sut.HasUsableMicrosoftToken(accessToken);

        Assert.That(result, Is.False);
    }

    [Test]
    [Category("UnitTest")]
    public void HasUsableMicrosoftToken_WhenMicrosoftTokenClaimHasNoExpires_ReturnsFalse()
    {
        IPermissionChecker sut = CreatePermissionChecker();

        string claimValue = Convert.ToBase64String(Encoding.UTF8.GetBytes(JsonSerializer.Serialize(new { AccessToken = _fixture!.Create<string>() })));
        string accessToken = CreateAccessToken(new Claim(DomainServices.Security.ClaimTypes.MicrosoftTokenClaimType, claimValue));
        bool result = sut.HasUsableMicrosoftToken(accessToken);

        Assert.That(result, Is.False);
    }

    [Test]
    [Category("UnitTest")]
    public void HasUsableMicrosoftToken_WhenAccessTokenIsNotReadable_ReturnsFalse()
    {
        IPermissionChecker sut = CreatePermissionChecker();

        bool result = sut.HasUsableMicrosoftToken(_fixture!.Create<string>());

        Assert.That(result, Is.False);
    }

    private static string CreateMicrosoftTokenClaimValue(DateTime expires)
    {
        return Convert.ToBase64String(Encoding.UTF8.GetBytes(JsonSerializer.Serialize(new { Expires = expires })));
    }
}