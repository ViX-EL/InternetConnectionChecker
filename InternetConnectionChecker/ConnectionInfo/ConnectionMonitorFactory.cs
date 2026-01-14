using ConnectionInfo.ConnectionChecks;

namespace ConnectionInfo
{
    public static class ConnectionMonitorFactory
    {
        public static ConnectionMonitor CreateForPingAndHttp(
            NetworkEndpoint endpoint,
            HttpClient client,
            int pingTimeout = 2000,
            ILogger? logger = null,
            IProgress<ConnectionStatus>? progress = null)
        {
            var port = endpoint.Port ?? (endpoint.Scheme == Uri.UriSchemeHttp ? 80 : 443);

            var uri = new UriBuilder
            {
                Scheme = endpoint.Scheme,
                Host = endpoint.Host,
                Port = port
            }.Uri;

            IConnectionCheck[] checks =
            {
                new PingConnectionCheck(endpoint.Host, pingTimeout),
                new HttpConnectionCheck(client, uri),
            };

            return new ConnectionMonitor(checks, logger, progress);
        }
    }
}
