using Avalonia;
using LiquidGlassAvaloniaUI;

namespace EmcQijie;

internal static class Program
{
    [STAThread]
    public static void Main(string[] args) =>
        AppBuilder.Configure<App>()
            .UsePlatformDetect()
            .UseLiquidGlassPerformanceDefaults()
            .StartWithClassicDesktopLifetime(args);
}
