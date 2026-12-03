using AutoFixture;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Http;
using NUnit.Framework;
using OSDevGrp.OSIntranet.Bff.WebApi.Security;
using System.Globalization;
using System.Security.Claims;

namespace OSDevGrp.OSIntranet.Bff.WebApi.Tests.Security.CookieSigningInContextExtensionsTests;

[TestFixture]
public class TransformAsyncTests
{
    #region Private variables

    private Fixture? _fixture;
    private Random? _random;

    #endregion

    [SetUp]
    public void SetUp()
    {
        _fixture = new Fixture();
        _random = new Random(_fixture.Create<int>());
    }

    [Test]
    [Category("UnitTest")]
    public async Task TransformAsync_WhenTokenExpiresBeforeAuthenticationTicket_DoesNotShortenCookieExpiry()
    {
        DateTimeOffset authenticationExpires = DateTimeOffset.UtcNow.AddMinutes(_random!.Next(30, 61));
        DateTimeOffset tokenExpires = authenticationExpires.AddMinutes(-_random.Next(1, 20));
        AuthenticationProperties authenticationProperties = new()
        {
            ExpiresUtc = authenticationExpires
        };
        authenticationProperties.Items[".Token.expires_at"] = tokenExpires.ToString("O", CultureInfo.InvariantCulture);
        ClaimsPrincipal principal = new(new ClaimsIdentity([new Claim(ClaimTypes.Name, _fixture!.Create<string>())], "Test"));
        CookieOptions cookieOptions = new();
        CookieSigningInContext context = new(
            new DefaultHttpContext(),
            new AuthenticationScheme("TestScheme", "Test scheme", typeof(CookieAuthenticationHandler)),
            new CookieAuthenticationOptions(),
            principal,
            authenticationProperties,
            cookieOptions);

        await context.TransformAsync();

        Assert.That((cookieOptions.Expires!.Value - authenticationExpires.UtcDateTime).Duration(), Is.LessThan(TimeSpan.FromSeconds(1)));
        Assert.That(authenticationProperties.Items, Is.Empty);
    }

    [Test]
    [Category("UnitTest")]
    public async Task TransformAsync_WhenPrincipalHasContactsClaim_KeepsContactsClaim()
    {
        ClaimsPrincipal principal = new(new ClaimsIdentity(
        [
            new Claim(DomainServices.Security.ClaimTypes.ContactsClaimType, _fixture!.Create<string>())
        ], "Test"));
        CookieSigningInContext context = CreateContext(principal);

        await context.TransformAsync();

        Assert.That(context.Principal!.FindFirst(DomainServices.Security.ClaimTypes.ContactsClaimType), Is.Not.Null);
    }

    [Test]
    [Category("UnitTest")]
    public async Task TransformAsync_WhenPrincipalHasCountryCodeClaim_DropsCountryCodeClaim()
    {
        ClaimsPrincipal principal = new(new ClaimsIdentity(
        [
            new Claim(DomainServices.Security.ClaimTypes.CountryCodeClaimType, _fixture!.Create<string>())
        ], "Test"));
        CookieSigningInContext context = CreateContext(principal);

        await context.TransformAsync();

        Assert.That(context.Principal!.FindFirst(DomainServices.Security.ClaimTypes.CountryCodeClaimType), Is.Null);
    }

    [Test]
    [Category("UnitTest")]
    public async Task TransformAsync_WhenPrincipalHasMicrosoftTokenClaim_DropsMicrosoftTokenClaim()
    {
        ClaimsPrincipal principal = new(new ClaimsIdentity(
        [
            new Claim(DomainServices.Security.ClaimTypes.MicrosoftTokenClaimType, _fixture!.Create<string>())
        ], "Test"));
        CookieSigningInContext context = CreateContext(principal);

        await context.TransformAsync();

        Assert.That(context.Principal!.FindFirst(DomainServices.Security.ClaimTypes.MicrosoftTokenClaimType), Is.Null);
    }

    private static CookieSigningInContext CreateContext(ClaimsPrincipal principal)
    {
        return new CookieSigningInContext(
            new DefaultHttpContext(),
            new AuthenticationScheme("TestScheme", "Test scheme", typeof(CookieAuthenticationHandler)),
            new CookieAuthenticationOptions(),
            principal,
            new AuthenticationProperties(),
            new CookieOptions());
    }
}