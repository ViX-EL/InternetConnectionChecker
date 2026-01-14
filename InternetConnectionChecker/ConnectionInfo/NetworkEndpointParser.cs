
using System.Diagnostics.CodeAnalysis;

namespace ConnectionInfo
{
    public readonly record struct NetworkEndpoint(string Host, string Scheme, int? Port);

    public static class NetworkEndpointParser
    {
        public static bool TryParse(string input, [NotNullWhen(true)] out NetworkEndpoint endpoint)
        {
            endpoint = default;

            if (string.IsNullOrWhiteSpace(input))
                return false;

            input = input.Trim();

            return TryParseFromUrl(input, out endpoint) || TryParseFromHostPort(input, out endpoint);
        }

        private static bool TryParseFromUrl(string input, out NetworkEndpoint endpoint)
        {
            endpoint = default;

            if (Uri.TryCreate(input, UriKind.Absolute, out var uri))
            {
                if (uri.Scheme != Uri.UriSchemeHttp && uri.Scheme != Uri.UriSchemeHttps)
                    { return false; }

                if (!HostValidator.IsValidHost(uri.Host))
                    { return false; }

                int? port = uri.IsDefaultPort ? null : uri.Port;
                endpoint = new NetworkEndpoint(uri.Host, uri.Scheme, port);

                return true;
            }
            return false;
        }

        private static bool TryParseFromHostPort(string input, out NetworkEndpoint endpoint)
        {
            endpoint = default;
            
            const string DummyScheme = "http";
            if (Uri.TryCreate($"{DummyScheme}://{input}", UriKind.Absolute, out var uri))
            {
                if (!HostValidator.IsValidHost(uri.Host))
                    { return false; }

                int? port = uri.IsDefaultPort ? null : uri.Port;
                endpoint = new NetworkEndpoint(uri.Host, Uri.UriSchemeHttps, port);

                return true;
            }
            return false;
        }
    }
}
