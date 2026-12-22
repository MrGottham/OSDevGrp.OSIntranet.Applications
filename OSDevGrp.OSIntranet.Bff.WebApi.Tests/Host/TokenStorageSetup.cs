using Moq;
using OSDevGrp.OSIntranet.Bff.WebApi.Security;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text.Json;
using TokenClaimTypes = OSDevGrp.OSIntranet.Bff.DomainServices.Security.ClaimTypes;

namespace OSDevGrp.OSIntranet.Bff.WebApi.Tests.Host;

internal static class TokenStorageSetup
{
    #region Methods

    internal static void SetUpUsableToken(WebApiHostFactory factory, bool hasMicrosoftToken)
    {
        DateTimeOffset expires = DateTimeOffset.UtcNow.AddHours(1);
        Claim[] accessTokenClaims = hasMicrosoftToken
            ? [new Claim(TokenClaimTypes.MicrosoftTokenClaimType, Convert.ToBase64String(JsonSerializer.SerializeToUtf8Bytes(new { Expires = expires.UtcDateTime })))]
            : [];
        string accessToken = new JwtSecurityTokenHandler().WriteToken(new JwtSecurityToken(claims: accessTokenClaims));
        LocalToken token = new("Bearer", accessToken, expires, TimeProvider.System);

        factory.TokenStorageMock.Setup(storage => storage.GetTokenAsync(It.IsAny<ClaimsPrincipal>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(token);
    }

    #endregion
}