namespace OSDevGrp.OSIntranet.Bff.WebApi.Tests.Host;

internal sealed class UpstreamRecordingHandler : HttpMessageHandler
{
    #region Fields

    private readonly List<Uri> _requestUris = [];
    private readonly object _lock = new();

    #endregion

    #region Properties

    internal Func<HttpRequestMessage, HttpResponseMessage> Respond { get; set; } = _ => new HttpResponseMessage(System.Net.HttpStatusCode.NotFound);

    internal IReadOnlyList<Uri> RequestUris
    {
        get
        {
            lock (_lock)
            {
                return _requestUris.ToArray();
            }
        }
    }

    #endregion

    #region Methods

    protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
    {
        lock (_lock)
        {
            _requestUris.Add(request.RequestUri!);
        }

        return Task.FromResult(Respond(request));
    }

    #endregion
}