using AutoFixture;
using NUnit.Framework;
using OSDevGrp.OSIntranet.Bff.DomainServices.Interfaces.Security;
using System.Security.Claims;

namespace OSDevGrp.OSIntranet.Bff.DomainServices.Tests.Security.UserHelper;

[TestFixture]
public class HasMicrosoftTokenTests : UserHelperTestBase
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
    public void HasMicrosoftToken_WhenAccessTokenHasMicrosoftTokenClaimWithValue_ReturnsTrue()
    {
        IPermissionChecker sut = CreatePermissionChecker();

        string accessToken = CreateAccessToken(new Claim(DomainServices.Security.ClaimTypes.MicrosoftTokenClaimType, _fixture!.Create<string>()));
        bool result = sut.HasMicrosoftToken(accessToken);

        Assert.That(result, Is.True);
    }

    [TestCase("")]
    [TestCase(" ")]
    [TestCase("\t")]
    [Test]
    [Category("UnitTest")]
    public void HasMicrosoftToken_WhenMicrosoftTokenClaimValueIsEmptyOrWhiteSpace_ReturnsFalse(string claimValue)
    {
        IPermissionChecker sut = CreatePermissionChecker();

        string accessToken = CreateAccessToken(new Claim(DomainServices.Security.ClaimTypes.MicrosoftTokenClaimType, claimValue));
        bool result = sut.HasMicrosoftToken(accessToken);

        Assert.That(result, Is.False);
    }

    [Test]
    [Category("UnitTest")]
    public void HasMicrosoftToken_WhenAccessTokenDoesNotHaveMicrosoftTokenClaim_ReturnsFalse()
    {
        IPermissionChecker sut = CreatePermissionChecker();

        string accessToken = CreateAccessToken(new Claim(_fixture!.Create<string>(), _fixture!.Create<string>()));
        bool result = sut.HasMicrosoftToken(accessToken);

        Assert.That(result, Is.False);
    }

    [Test]
    [Category("UnitTest")]
    [TestCase(null)]
    [TestCase("")]
    [TestCase(" ")]
    public void HasMicrosoftToken_WhenAccessTokenIsNullOrWhiteSpace_ReturnsFalse(string? accessToken)
    {
        IPermissionChecker sut = CreatePermissionChecker();

        bool result = sut.HasMicrosoftToken(accessToken!);

        Assert.That(result, Is.False);
    }

    [Test]
    [Category("UnitTest")]
    public void HasMicrosoftToken_WhenAccessTokenIsNotReadable_ReturnsFalse()
    {
        IPermissionChecker sut = CreatePermissionChecker();

        bool result = sut.HasMicrosoftToken(_fixture!.Create<string>());

        Assert.That(result, Is.False);
    }
}