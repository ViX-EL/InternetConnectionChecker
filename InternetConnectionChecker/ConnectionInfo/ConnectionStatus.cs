using System.Net.NetworkInformation;
using ConnectionInfo.ConnectionChecks;

namespace ConnectionInfo
{
    public record ConnectionStatus(bool IsConnected, long PingRoundtripTimeMs, long HttpResponseTimeMs)
    {
        public static ConnectionStatus From(IEnumerable<(string Name, ConnectionCheckResult Result)> results)
        {
            long pingMs = -1;
            long httpMs = -1;
            bool pingOk = false;
            bool httpOk = false;

            foreach (var (name, result) in results)
            {
                if (name.Equals("Ping", StringComparison.OrdinalIgnoreCase))
                {
                    pingOk = result.Success;
                    pingMs = result.Success ? result.LatencyMs ?? -1 : -1;
                }
                else if (name.Equals("HTTP", StringComparison.OrdinalIgnoreCase))
                {
                    httpOk = result.Success;
                    httpMs = result.Success ? result.LatencyMs ?? -1 : -1;
                }
            }

            return new ConnectionStatus(IsConnected: pingOk && httpOk, pingMs, httpMs);
        }
    }
}
