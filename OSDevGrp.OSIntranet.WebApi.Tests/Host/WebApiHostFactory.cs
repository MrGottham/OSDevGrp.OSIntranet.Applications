using System;
using System.Collections.Generic;
using System.Security.Claims;
using System.Net.Http;
using System.Security.Cryptography;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.AspNetCore.TestHost;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Microsoft.IdentityModel.JsonWebTokens;
using Microsoft.IdentityModel.Tokens;
using Moq;
using OSDevGrp.OSIntranet.Core.Interfaces.Configuration;
using OSDevGrp.OSIntranet.Core.Interfaces.QueryBus;
using OSDevGrp.OSIntranet.Domain.Interfaces.Security;
using OSDevGrp.OSIntranet.Domain.Security;

namespace OSDevGrp.OSIntranet.WebApi.Tests.Host
{
    internal sealed class WebApiHostFactory : WebApplicationFactory<Program>
    {
        #region Fields

        private static readonly RSA SigningRsa = RSA.Create(2048);
        private const string Issuer = "https://issuer.example.invalid";
        private const string Audience = "osintranet-webapi-tests";

        #endregion

        #region Properties

        internal Mock<IQueryBus> QueryBusMock { get; } = new(MockBehavior.Strict);

        #endregion

        #region Methods

        internal HttpClient CreateApiClient()
        {
            return CreateClient(new WebApplicationFactoryClientOptions
            {
                BaseAddress = new Uri("https://localhost"),
                AllowAutoRedirect = false,
                HandleCookies = false
            });
        }

        internal static string CreateAccessToken(IEnumerable<Claim> claims)
        {
            JsonWebTokenHandler tokenHandler = new();
            SecurityTokenDescriptor descriptor = new()
            {
                Issuer = Issuer,
                Audience = Audience,
                Subject = new ClaimsIdentity(claims),
                Expires = DateTime.UtcNow.AddMinutes(10),
                SigningCredentials = new SigningCredentials(new RsaSecurityKey(SigningRsa), SecurityAlgorithms.RsaSha256)
            };

            return tokenHandler.CreateToken(descriptor);
        }

        internal static string CreateMicrosoftTokenClaimValue()
        {
            return RefreshableTokenFactory.Create()
                .WithTokenType("Bearer")
                .WithAccessToken("microsoft-access-token")
                .WithRefreshToken("microsoft-refresh-token")
                .WithExpires(DateTime.UtcNow.AddHours(1))
                .Build()
                .ToBase64String();
        }

        protected override void ConfigureWebHost(IWebHostBuilder builder)
        {
            JsonWebKey jsonWebKey = JsonWebKeyConverter.ConvertFromRSASecurityKey(new RsaSecurityKey(SigningRsa.ExportParameters(true)));

            builder.UseEnvironment("Testing");
            builder.ConfigureAppConfiguration((_, configuration) =>
            {
                Dictionary<string, string> settings = new()
                {
                    [SecurityConfigurationKeys.JwtKeyKty] = jsonWebKey.Kty,
                    [SecurityConfigurationKeys.JwtKeyN] = jsonWebKey.N,
                    [SecurityConfigurationKeys.JwtKeyE] = jsonWebKey.E,
                    [SecurityConfigurationKeys.JwtKeyD] = jsonWebKey.D,
                    [SecurityConfigurationKeys.JwtKeyP] = jsonWebKey.P,
                    [SecurityConfigurationKeys.JwtKeyQ] = jsonWebKey.Q,
                    [SecurityConfigurationKeys.JwtKeyDp] = jsonWebKey.DP,
                    [SecurityConfigurationKeys.JwtKeyDq] = jsonWebKey.DQ,
                    [SecurityConfigurationKeys.JwtKeyQi] = jsonWebKey.QI,
                    [SecurityConfigurationKeys.JwtIssuer] = Issuer,
                    [SecurityConfigurationKeys.JwtAudience] = Audience,
                    [SecurityConfigurationKeys.MicrosoftClientId] = "webapi-tests-microsoft",
                    [SecurityConfigurationKeys.MicrosoftClientSecret] = "webapi-tests-placeholder",
                    [SecurityConfigurationKeys.GoogleClientId] = "webapi-tests-google",
                    [SecurityConfigurationKeys.GoogleClientSecret] = "webapi-tests-placeholder",
                    [LicensesConfigurationKeys.AutoMapperLicenseKey] = "webapi-tests-placeholder",
                    ["ConnectionStrings:OSIntranet"] = "Server=invalid.example.invalid;Database=osintranet;User=test;Password=test;"
                };

                configuration.Sources.Clear();
                configuration.AddInMemoryCollection(settings);
            });
            builder.ConfigureTestServices(services =>
            {
                services.RemoveAll<IQueryBus>();
                services.AddSingleton(QueryBusMock.Object);
            });
        }

        #endregion
    }
}