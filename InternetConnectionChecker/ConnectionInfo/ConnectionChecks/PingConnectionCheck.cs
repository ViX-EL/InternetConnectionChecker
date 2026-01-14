
using System.Net.NetworkInformation;

namespace ConnectionInfo.ConnectionChecks
{
    public sealed class PingConnectionCheck : IConnectionCheck, IDisposable
    {
        private readonly Ping _ping = new();
        private readonly string _host;

        public string Name => "Ping";
        public int Timeout { get; set; }

        public PingConnectionCheck(string host, int timeout = 2000)
        {
            _host = host;
            Timeout = timeout;
        }

        public async Task<ConnectionCheckResult> CheckAsync(CancellationToken ct)
        {
            try
            {
                var reply = await _ping.SendPingAsync(_host, Timeout);

                return reply.Status == IPStatus.Success
                    ? ConnectionCheckResult.Ok(reply.RoundtripTime)
                    : ConnectionCheckResult.Fail($"Ping {reply.Status}");
            }
            catch (OperationCanceledException) when (ct.IsCancellationRequested)
            {
                throw;
            }
            catch (Exception ex)
            {
                var innerEx = ex.InnerException;
                string message = ex.Message;
                if(innerEx != null) 
                    {message += " " + innerEx.Message;}
                return ConnectionCheckResult.Fail(message);
            }
        }

        public void Dispose() => _ping.Dispose();
    }
}