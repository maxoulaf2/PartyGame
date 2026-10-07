using System.Globalization;
using Microsoft.AspNetCore.Connections;
using Serilog;
using Serilog.Core;
using Serilog.Events;
using Serilog.Formatting.Compact;

namespace PartyGame.Server.Logging;

internal static class ServerLogging
{
    public const string FileNamePattern = "partygame-.log";

    /// <summary>
    /// Whether the standard output goes to the systemd journal, as for the service on the Raspberry Pi. The journal
    /// is a log, kept on the SD card: it gets neither the banner, which holds the game master code, nor the
    /// Information events that the log files already keep.
    /// </summary>
    public static bool ConsoleIsJournal => Environment.GetEnvironmentVariable("JOURNAL_STREAM") is not null;

    public static Logger CreateLogger(IConfiguration configuration, bool console = true)
    {
        var options = configuration.GetSection(LogFileOptions.SectionName).Get<LogFileOptions>() ?? new LogFileOptions();
        var directory = Path.Combine(AppContext.BaseDirectory, options.Directory);

        // The file sink opens its file lazily and Serilog isolates sink failures,
        // so an unwritable log folder degrades to console-only logging instead of blocking startup.
        var logger = new LoggerConfiguration()
            .ReadFrom.Configuration(configuration)
            .Enrich.FromLogContext()
            .Filter.ByExcluding(IsPortInUseStackTrace);
        if (console)
        {
            logger.WriteTo.Console(
                formatProvider: CultureInfo.InvariantCulture,
                restrictedToMinimumLevel: ConsoleIsJournal ? LogEventLevel.Warning : LogEventLevel.Verbose);
        }

        return logger
            .WriteTo.File(
                new CompactJsonFormatter(),
                Path.Combine(directory, FileNamePattern),
                fileSizeLimitBytes: options.FileSizeLimitBytes,
                rollOnFileSizeLimit: true,
                rollingInterval: RollingInterval.Day,
                retainedFileCountLimit: options.RetainedFileCount)
            .CreateLogger();
    }

    public static bool IsPortInUse(Exception? exception) =>
        exception is IOException { InnerException: AddressInUseException };

    // The host logs a busy port with its full stack trace before rethrowing. The entry point reports it
    // instead with a plain message telling the operator what to do.
    private static bool IsPortInUseStackTrace(LogEvent logEvent) =>
        IsPortInUse(logEvent.Exception)
        && logEvent.Properties.TryGetValue("SourceContext", out var source)
        && source is ScalarValue { Value: string context }
        && context.StartsWith("Microsoft.Extensions.Hosting", StringComparison.Ordinal);
}
