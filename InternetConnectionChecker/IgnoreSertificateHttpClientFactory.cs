namespace Utilities
{
    public sealed class IgnoreSertificateHttpClientFactory
    {
        private static HttpClientHandler CreateIgnoreSertificateHttpClientHandler()
        {
            return new HttpClientHandler
            {
                ServerCertificateCustomValidationCallback = (message, cert, chain, errors) =>
                {
                    // Игнорировать все ошибки сертификата
                    return true;
                }
            };
        }

        public static HttpClient Create(int timeout = 1000)
        {
            var handler = CreateIgnoreSertificateHttpClientHandler();
            var client = new HttpClient(handler)
            {
                Timeout = TimeSpan.FromMilliseconds(timeout)
            };
            return client;
        }
    }
}