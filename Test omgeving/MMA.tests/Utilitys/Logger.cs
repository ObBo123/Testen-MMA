using Serilog;

namespace MMA.tests.Utils
{
    public static class Log
    {
        public static ILogger Logger { get; }

        static Log()
        {
            Logger = new LoggerConfiguration()
                .MinimumLevel.Debug()
                .WriteTo.Console(outputTemplate: "{Timestamp:HH:mm:ss} [{Level:u3}] {Message:Lj}{NewLine}{Exception}")
                .WriteTo.File("TestExecutionLogs.txt", rollingInterval: RollingInterval.Day, shared: true)
                .CreateLogger();

            Logger.Information("Current software version: v0.95");
        }
    }
}
