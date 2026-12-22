using Microsoft.AspNetCore.Authentication.OpenIdConnect;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.AspNetCore.TestHost;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Moq;
using OSDevGrp.OSIntranet.Bff.ServiceGateways.Interfaces;
using OSDevGrp.OSIntranet.Bff.WebApi.Security;
using SecurityConfigurationKeys = OSDevGrp.OSIntranet.Bff.WebApi.Options.SecurityConfigurationKeys;

namespace OSDevGrp.OSIntranet.Bff.WebApi.Tests.Host;

internal sealed class WebApiHostFactory(string? omittedSetting = null) : WebApplicationFactory<Program>
{
    #region Properties

    internal Mock<ITokenStorage> TokenStorageMock { get; } = new(MockBehavior.Strict);

    internal Mock<IContactGateway> ContactGatewayMock { get; } = new(MockBehavior.Strict);

    #endregion

    #region Methods

    internal HttpClient CreateHttpsClient()
    {
        return CreateClient(new WebApplicationFactoryClientOptions
        {
            BaseAddress = new Uri("https://localhost"),
            AllowAutoRedirect = false,
            HandleCookies = false
        });
    }

    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        builder.UseEnvironment("Testing");
        builder.ConfigureAppConfiguration((_, configuration) =>
        {
            Dictionary<string, string?> settings = new()
            {
                [SecurityConfigurationKeys.OpenIdConnectAuthority] = "https://identity.example.invalid",
                [SecurityConfigurationKeys.OpenIdConnectClientId] = "bff-host-tests",
                [SecurityConfigurationKeys.OpenIdConnectClientSecret] = "test-placeholder",
                [SecurityConfigurationKeys.CorsOriginCollection] = "https://frontend.example.invalid",
                [SecurityConfigurationKeys.TrustedDomainCollection] = "frontend.example.invalid"
            };
            if (omittedSetting != null)
            {
                settings.Remove(omittedSetting);
            }

            configuration.Sources.Clear();
            configuration.AddInMemoryCollection(settings);
        });
        builder.ConfigureTestServices(services =>
        {
            services.RemoveAll<ITokenStorage>();
            services.AddSingleton(TokenStorageMock.Object);
            services.RemoveAll<IContactGateway>();
            services.AddSingleton(ContactGatewayMock.Object);
            services.RemoveAll<IAccountingGateway>();
            services.AddSingleton(Mock.Of<IAccountingGateway>(MockBehavior.Strict));

            // Evaluate the production OIDC options at startup, without an OIDC request.
            services.AddOptions<OpenIdConnectOptions>(OpenIdConnectDefaults.AuthenticationScheme).ValidateOnStart();
        });
    }

    #endregion
}