using Intility.Extensions.Logging;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Sentry;

namespace Intility.Logging.Tests;

public class SentryLoggingTests
{
    [Fact]
    public void UseSentryInitializesAndClosesSdkWithHost()
    {
        var host = NewHost("https://ffffffffffffffffffffffffffffffff@localhost/1");

        // UseIntilityLogging builds the Serilog pipeline lazily, when the logging
        // factory is first resolved, as in a running application.
        _ = host.Services.GetRequiredService<ILoggerFactory>();

        Assert.True(SentrySdk.IsEnabled);

        host.Dispose();

        Assert.False(SentrySdk.IsEnabled);
    }

    [Fact]
    public void UseSentryWithoutDsnDoesNotInitializeSdk()
    {
        using var host = NewHost(dsn: null);

        _ = host.Services.GetRequiredService<ILoggerFactory>();

        Assert.False(SentrySdk.IsEnabled);
    }

    private static IHost NewHost(string? dsn)
    {
        var settings = new Dictionary<string, string?>();

        if (dsn is not null)
        {
            settings["Sentry:Dsn"] = dsn;
        }

        return Host.CreateDefaultBuilder()
            .ConfigureAppConfiguration((_, config) => config.AddInMemoryCollection(settings))
            .UseIntilityLogging((_, logging) => logging.UseSentry())
            .Build();
    }
}
