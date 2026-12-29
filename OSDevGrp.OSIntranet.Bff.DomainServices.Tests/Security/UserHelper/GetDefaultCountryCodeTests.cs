using AutoFixture;
using NUnit.Framework;
using OSDevGrp.OSIntranet.Bff.DomainServices.Interfaces.Security;
using System.Security.Claims;
using ClaimTypes = OSDevGrp.OSIntranet.Bff.DomainServices.Security.ClaimTypes;

namespace OSDevGrp.OSIntranet.Bff.DomainServices.Tests.Security.UserHelper;

[TestFixture]
public class GetDefaultCountryCodeTests : UserHelperTestBase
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
    public void GetDefaultCountryCode_WhenAccessTokenHasCountryCodeClaimWithValue_ReturnsValueFromCountryCodeClaim()
    {
        IUserHelper sut = CreateUserHelper();

        string countryCodeClaimValue = "DK";
        string accessToken = CreateAccessToken(new Claim(ClaimTypes.CountryCodeClaimType, countryCodeClaimValue));
        string? result = sut.GetDefaultCountryCode(accessToken);

        Assert.That(result, Is.EqualTo(countryCodeClaimValue));
    }

    [Test]
    [Category("UnitTest")]
    public void GetDefaultCountryCode_WhenAccessTokenHasCountryCodeClaimWithoutValue_ReturnsNull()
    {
        IUserHelper sut = CreateUserHelper();

        string accessToken = CreateAccessToken(new Claim(ClaimTypes.CountryCodeClaimType, " "));
        string? result = sut.GetDefaultCountryCode(accessToken);

        Assert.That(result, Is.Null);
    }

    [Test]
    [Category("UnitTest")]
    public void GetDefaultCountryCode_WhenAccessTokenDoesNotHaveCountryCodeClaim_ReturnsNull()
    {
        IUserHelper sut = CreateUserHelper();

        string accessToken = CreateAccessToken(new Claim(_fixture!.Create<string>(), _fixture!.Create<string>()));
        string? result = sut.GetDefaultCountryCode(accessToken);

        Assert.That(result, Is.Null);
    }

    [Test]
    [Category("UnitTest")]
    [TestCase(null)]
    [TestCase("")]
    [TestCase(" ")]
    public void GetDefaultCountryCode_WhenAccessTokenIsNullOrWhiteSpace_ReturnsNull(string? accessToken)
    {
        IUserHelper sut = CreateUserHelper();

        string? result = sut.GetDefaultCountryCode(accessToken!);

        Assert.That(result, Is.Null);
    }

    [Test]
    [Category("UnitTest")]
    public void GetDefaultCountryCode_WhenAccessTokenIsNotReadable_ReturnsNull()
    {
        IUserHelper sut = CreateUserHelper();

        string? result = sut.GetDefaultCountryCode(_fixture!.Create<string>());

        Assert.That(result, Is.Null);
    }
}