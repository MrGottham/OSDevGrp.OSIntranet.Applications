using Microsoft.AspNetCore.Authentication.OpenIdConnect;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.AspNetCore.TestHost;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Microsoft.Extensions.Http;
using Moq;
using OSDevGrp.OSIntranet.Bff.ServiceGateways.Interfaces;
using OSDevGrp.OSIntranet.Bff.WebApi.Security;
using OSDevGrp.OSIntranet.WebApi.ClientApi;
using SecurityConfigurationKeys = OSDevGrp.OSIntranet.Bff.WebApi.Options.SecurityConfigurationKeys;

namespace OSDevGrp.OSIntranet.Bff.WebApi.Tests.Host;

internal sealed class WebApiHostFactory(string? omittedSetting = null, bool recordUpstream = false) : WebApplicationFactory<Program>
{
    #region Properties

    internal Mock<ITokenStorage> TokenStorageMock { get; } = new(MockBehavior.Strict);

    internal Mock<IContactGateway> ContactGatewayMock { get; } = new(MockBehavior.Strict);

    /// <summary>
    /// Replaces only the primary HTTP handler of the Web API client, so the real accounting gateway and generated client run against it.
    /// </summary>
    internal UpstreamRecordingHandler? UpstreamHandler { get; } = recordUpstream ? new UpstreamRecordingHandler() : null;

    /// <summary>
    /// Replaces the application's time provider when set before the first client is created.
    /// </summary>
    internal TimeProvider? TimeProviderOverride { get; set; }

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
            if (UpstreamHandler != null)
            {
                settings["ServiceGateways:WebApi:EndpointAddress"] = "https://webapi.example.invalid";
            }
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
            if (TimeProviderOverride != null)
            {
                services.RemoveAll<TimeProvider>();
                services.AddSingleton(TimeProviderOverride);
            }
            if (UpstreamHandler != null)
            {
                // The typed client is registered under the name of its interface; its primary handler is overridden after production configuration.
                services.Configure<HttpClientFactoryOptions>(nameof(IWebApiClient), options => options.HttpMessageHandlerBuilderActions.Add(builder => builder.PrimaryHandler = UpstreamHandler));
            }
            else
            {
                services.RemoveAll<IAccountingGateway>();
                services.AddSingleton(Mock.Of<IAccountingGateway>(MockBehavior.Strict));
            }

            // Evaluate the production OIDC options at startup, without an OIDC request.
            services.AddOptions<OpenIdConnectOptions>(OpenIdConnectDefaults.AuthenticationScheme).ValidateOnStart();
        });
    }

    #endregion
}