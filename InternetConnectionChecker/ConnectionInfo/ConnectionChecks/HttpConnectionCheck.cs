
using System.Diagnostics;

namespace ConnectionInfo.ConnectionChecks
{
    public sealed class HttpConnectionCheck : IConnectionCheck
    {
        private readonly HttpClient _client;
        private readonly Uri _uri;
        public string Name => "HTTP";

        public HttpConnectionCheck(HttpClient client, Uri uri)
        {
            _client = client;
            _uri = uri;
        }

        public async Task<ConnectionCheckResult> CheckAsync(CancellationToken cancellationToken)
        {
            var sw = Stopwatch.StartNew();
            try
            {
                using var request = new HttpRequestMessage(HttpMethod.Get, _uri);
                using var response = await _client.SendAsync(request, HttpCompletionOption.ResponseHeadersRead, cancellationToken);
                var ok = response.IsSuccessStatusCode;
                return ok
                    ? ConnectionCheckResult.Ok(sw.ElapsedMilliseconds)
                    : ConnectionCheckResult.Fail($"HTTP {(int)response.StatusCode}, {response.ReasonPhrase}");
            }
            catch (OperationCanceledException) when (cancellationToken.IsCancellationRequested)
            {
                throw;
            }
            catch (Exception ex)
            {
                return ConnectionCheckResult.Fail(ex.Message);
            }
        }
    }
}