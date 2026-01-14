
namespace ConnectionInfo
{
    public enum ConnectionQuality
    {
        Disconnected,
        Excellent,
        Good,
        Average,
        Poor
    }

    public readonly record struct ConnectionQualityResult(ConnectionQuality Quality, string Description);

    internal static class ConnectionQualityCalculator
    {
        private const int ExcellentThresholdMs = 300;
        private const int GoodThresholdMs = 800;
        private const int AverageThresholdMs = 1500;

        public static ConnectionQualityResult Evaluate(ConnectionStatus status)
        {
            if (!status.IsConnected)
            {
                return new ConnectionQualityResult(
                    ConnectionQuality.Disconnected,
                    "Подключение отсутствует");
            }

            var totalTime = status.PingRoundtripTimeMs + status.HttpResponseTimeMs;

            if (totalTime < ExcellentThresholdMs)
            {
                return new ConnectionQualityResult(
                    ConnectionQuality.Excellent,
                    "Соединение: Отличное");
            }

            if (totalTime < GoodThresholdMs)
            {
                return new ConnectionQualityResult(
                    ConnectionQuality.Good,
                    "Соединение: Хорошее");
            }

            if (totalTime < AverageThresholdMs)
            {
                return new ConnectionQualityResult(
                    ConnectionQuality.Average,
                    "Соединение: Среднее");
            }

            return new ConnectionQualityResult(
                ConnectionQuality.Poor,
                "Соединение: Плохое");
        }
    }
}
