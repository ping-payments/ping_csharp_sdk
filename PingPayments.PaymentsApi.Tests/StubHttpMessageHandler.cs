using System;
using System.Net;
using System.Net.Http;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace PingPayments.PaymentsApi.Tests
{
    /// <summary>
    /// Captures the outgoing request and returns a canned response, for testing operations without calling the sandbox
    /// </summary>
    public class StubHttpMessageHandler : HttpMessageHandler
    {
        private readonly HttpStatusCode _statusCode;
        private readonly string _responseBody;

        public StubHttpMessageHandler(HttpStatusCode statusCode, string responseBody = "")
        {
            _statusCode = statusCode;
            _responseBody = responseBody;
        }

        public HttpMethod? Method { get; private set; }
        public Uri? RequestUri { get; private set; }
        public string? RequestBody { get; private set; }

        public static (IPingPaymentsApiClient api, StubHttpMessageHandler handler) CreateApi(HttpStatusCode statusCode, string responseBody = "")
        {
            var handler = new StubHttpMessageHandler(statusCode, responseBody);
            var httpClient = new HttpClient(handler) { BaseAddress = new Uri("https://sandbox.pingpayments.com/payments/") };
            return (new PingPaymentsApiClient(httpClient), handler);
        }

        protected override async Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
        {
            Method = request.Method;
            RequestUri = request.RequestUri;
            RequestBody = request.Content is null ? null : await request.Content.ReadAsStringAsync(cancellationToken);
            return new HttpResponseMessage(_statusCode)
            {
                Content = new StringContent(_responseBody, Encoding.UTF8, "application/json")
            };
        }
    }
}
