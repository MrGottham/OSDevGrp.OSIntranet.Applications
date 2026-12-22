using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;
using OSDevGrp.OSIntranet.Bff.WebApi.Security;
using System.Security.Claims;
using ContactsClaimTypes = OSDevGrp.OSIntranet.Bff.DomainServices.Security.ClaimTypes;

namespace OSDevGrp.OSIntranet.Bff.WebApi.Tests.Host;

internal static class HostAuthentication
{
    #region Methods

    internal static void AddInternalCookie(HttpRequestMessage request, IServiceProvider services)
    {
        Claim[] claims =
        [
            new(ClaimTypes.NameIdentifier, "bff-host-test-user"),
            new(ClaimTypes.Name, "BFF Host Test User"),
            new(ClaimTypes.Email, "bff-host-test-user@example.invalid"),
            new(ContactsClaimTypes.ContactsClaimType, string.Empty)
        ];
        ClaimsPrincipal principal = new(new ClaimsIdentity(claims, Schemes.Internal));
        AuthenticationTicket ticket = new(principal, Schemes.Internal);
        CookieAuthenticationOptions options = services.GetRequiredService<IOptionsMonitor<CookieAuthenticationOptions>>().Get(Schemes.Internal);

        request.Headers.Add("Cookie", $"{options.Cookie.Name}={options.TicketDataFormat.Protect(ticket)}");
    }

    #endregion
}