using Microsoft.Extensions.DependencyInjection;
using OSDevGrp.OSIntranet.WebApi.ClientApi;
using System.Net;
using System.Text;

namespace OSDevGrp.OSIntranet.Bff.ServiceGateways.Tests.WebApiClient;

internal static class WebApiClientTestHelper
{
    internal static IWebApiClient CreateSut(HttpMessageHandler handler)
    {
        ServiceCollection serviceCollection = new();
        serviceCollection.AddWebApiClient(
            (_, httpClient) => httpClient.BaseAddress = new Uri("http://localhost/"),
            httpClientBuilder => httpClientBuilder.ConfigurePrimaryHttpMessageHandler(() => handler));

        return serviceCollection.BuildServiceProvider().GetRequiredService<IWebApiClient>();
    }

    internal sealed class CapturingHttpMessageHandler : HttpMessageHandler
    {
        public Uri? RequestUri { get; private set; }

        protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
        {
            RequestUri = request.RequestUri;

            return Task.FromResult(new HttpResponseMessage(HttpStatusCode.OK)
            {
                Content = new StringContent("[]", Encoding.UTF8, "application/json")
            });
        }
    }
}