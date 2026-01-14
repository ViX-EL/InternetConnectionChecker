
namespace Utilities.ConsoleWriters
{
    public static class ConsoleColorsPrinter
    {
        private static readonly object _defaultLock = new();
        public static object GlobalConsoleLock { get; set; } = _defaultLock;

        private static void WriteProtected(object? consoleLock, Action action)
        {
            var lk = consoleLock ?? GlobalConsoleLock;
            lock (lk)
            {
                var prev = Console.ForegroundColor;
                try { action(); }
                finally { Console.ForegroundColor = prev; }
            }
        }

        private static void WritePartUnsafe(string text, ConsoleColor? color, ConsoleColor prevColor)
        {
            Console.ForegroundColor = color ?? prevColor;
            Console.Write(text);
        }

        public static void Write(string text, ConsoleColor? color = null, object? consoleLock = null) =>
            WriteProtected(consoleLock, () => WritePartUnsafe(text, color, Console.ForegroundColor));

        public static void WriteLine(string text, ConsoleColor? color = null, object? consoleLock = null) =>
            WriteProtected(consoleLock, () =>
            {
                WritePartUnsafe(text, color, Console.ForegroundColor);
                Console.WriteLine();
            });

        public static void WriteParts(object? consoleLock, params (string Text, ConsoleColor? Color)[] parts) =>
            WriteProtected(consoleLock, () =>
            {
                var prev = Console.ForegroundColor;
                foreach (var p in parts)
                    { WritePartUnsafe(p.Text, p.Color, prev); }
            });

        public static void WriteLineParts(object? consoleLock, params (string Text, ConsoleColor? Color)[] parts) =>
            WriteProtected(consoleLock,
                () =>
                {
                    var prev = Console.ForegroundColor;
                    foreach (var p in parts)
                        { WritePartUnsafe(p.Text, p.Color, prev); }
                    Console.WriteLine();
                });

        public static void WriteParts(params (string Text, ConsoleColor? Color)[] parts) =>
            WriteParts(null, parts);

        public static void WriteLineParts(params (string Text, ConsoleColor? Color)[] parts) =>
            WriteLineParts(null, parts);

        public static IDisposable UseColor(ConsoleColor color, object? consoleLock = null) =>
            new ColorScope(color, consoleLock ?? GlobalConsoleLock);

        private sealed class ColorScope : IDisposable
        {
            private readonly object _consoleLock;
            private readonly ConsoleColor _prev;

            public ColorScope(ConsoleColor newColor, object consoleLock)
            {
                _consoleLock = consoleLock;
                lock (_consoleLock)
                {
                    _prev = Console.ForegroundColor;
                    Console.ForegroundColor = newColor;
                }
            }

            public void Dispose()
            {
                lock (_consoleLock)
                    { Console.ForegroundColor = _prev; }
            }
        }
    }
}
