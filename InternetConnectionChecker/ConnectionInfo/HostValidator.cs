using System.Globalization;
using System.Net;
using System.Net.Sockets;

namespace ConnectionInfo
{
    public class HostValidator
    {
        public static bool IsValidIpAddress(string address)
        {
            if (string.IsNullOrWhiteSpace(address))
                { return false; }

            if (IPAddress.TryParse(address, out var ip))
            {
                // только IPv4 dotted или IPv6
                if (ip.AddressFamily == AddressFamily.InterNetwork && address.Count(c => c == '.') == 3)
                    { return true; }

                if (ip.AddressFamily == AddressFamily.InterNetworkV6)
                    { return true; }
            }
            return false;
        }

        public static bool IsValidDNSHostName(string host)
        {
            if (string.IsNullOrWhiteSpace(host))
                { return false; }
            try
            {
                // Преобразует IDN (кириллица и т.п.)
                var idn = new IdnMapping();
                var asciiHost = idn.GetAscii(host.Trim());

                return Uri.CheckHostName(asciiHost) == UriHostNameType.Dns;
            }
            catch
            {
                return false;
            }
        }

        public static bool IsValidHost(string host) => IsValidIpAddress(host) || IsValidDNSHostName(host);
    }
}