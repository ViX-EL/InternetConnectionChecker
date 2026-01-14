using System.Text;
using ConnectionInfo;
using Utilities.ConsoleWriters;
using Utilities;

class Program
{
    static async Task Main(string[] args)
    {
        if(args.Count() > 0 && (args[0] == "help" || args[0] == "-h"))
        {
            Console.WriteLine("Usage: InternetConnectionChecker.exe [address]" +
                "\n Example: InternetConnectionChecker.exe Google.com or InternetConnectionChecker.exe 8.8.8.8");
        }

        string host = args.Count() > 0 ? args[0] : "Google.com";

        if(!NetworkEndpointParser.TryParse(host, out var endpoint))
        {
            Console.WriteLine("Invalid address");
            Console.WriteLine("Use InternetConnectionChecker.exe [help] or [-h] for help");
            return;
        }

        Console.OutputEncoding = Encoding.Unicode;

        object locker = new object();
        //ConsoleLogger logger = new(locker);

        Progress<ConnectionStatus> progress = new((status) =>
        {
            var qualityResult = ConnectionQualityCalculator.Evaluate(status);

            var color = qualityResult.Quality switch
            {
                ConnectionQuality.Excellent => ConsoleColor.Green,
                ConnectionQuality.Good => ConsoleColor.Yellow,
                ConnectionQuality.Average => ConsoleColor.DarkYellow,
                ConnectionQuality.Poor => ConsoleColor.Red,
                ConnectionQuality.Disconnected => ConsoleColor.Red,
                _ => ConsoleColor.DarkGray
            };

            ConsoleColor connectionTextColor = color;
            ConsoleColor pingTextColor = color;

            string dateTime = $"[{DateTime.Now}] ";
            string hostInfo = $"{host} ";
            string connectionText = qualityResult.Description;
            string pingText = status.IsConnected ? $" - время ответа: {status.HttpResponseTimeMs} мс, " +
                $"ping: {status.PingRoundtripTimeMs} мс" : string.Empty;

            ConsoleColorsPrinter.WriteLineParts(locker,
                (dateTime, null),
                (hostInfo, ConsoleColor.Cyan),
                (connectionText, connectionTextColor),
                (pingText, pingTextColor));
        });

        const int httpTimeout = 2000;
        HttpClient client = IgnoreSertificateHttpClientFactory.Create(httpTimeout);

        const int pingTimeout = 2000;
        ConnectionMonitor connectionMonitor = ConnectionMonitorFactory.CreateForPingAndHttp(endpoint, client, pingTimeout, logger: null, progress);
        connectionMonitor.SubscribeUpdateUI(progress);

        CancellationTokenSource cancelTokenSource = new CancellationTokenSource(); 
        CancellationToken token = cancelTokenSource.Token;

        TimeSpan pollingPeriod = TimeSpan.FromSeconds(5);
        ConnectionStatusPeriodicPoller connectionPoller = new(connectionMonitor, pollingPeriod);
        Task pollingTask = connectionPoller.StartAsync(token);

        ConsoleKeyInfo keyInfo;
        do { keyInfo = Console.ReadKey(true); }
        while (keyInfo.Key != ConsoleKey.Enter);

        cancelTokenSource.Cancel();
        await pollingTask;
    }
}