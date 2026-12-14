using System.Net;
using System.Text;

namespace DavidKuehn.Portfolio.UI.Web.UnitTests.TestDoubles;

/// <summary>
/// Records outgoing requests and returns a canned response (or throws a configured exception).
/// </summary>
internal sealed class StubHttpMessageHandler : HttpMessageHandler
{
    private const string JsonMediaType = "application/json";

    public HttpStatusCode StatusCode { get; set; } = HttpStatusCode.OK;

    public string? ResponseContent { get; set; }

    public Exception? ExceptionToThrow { get; set; }

    public List<HttpRequestMessage> Requests { get; } = [];

    protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();

        Requests.Add(request);

        if (ExceptionToThrow is not null)
        {
            throw ExceptionToThrow;
        }

        HttpResponseMessage response = new(StatusCode);

        if (ResponseContent is not null)
        {
            response.Content = new StringContent(ResponseContent, Encoding.UTF8, JsonMediaType);
        }

        return Task.FromResult(response);
    }
}