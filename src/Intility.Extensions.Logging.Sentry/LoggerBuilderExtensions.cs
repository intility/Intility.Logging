using System;
using Microsoft.Extensions.Configuration;
using Sentry;
using Sentry.Serilog;
using Serilog;

namespace Intility.Extensions.Logging
{
    public static class LoggerBuilderExtensions
    {
        /// <summary>
        /// Add Sentry instrumentation if Dsn is defined in the <paramref name="configSection"/>
        /// </summary>
        /// <param name="builder"></param>
        /// <param name="configSection"></param>
        /// <returns></returns>
        public static ILoggerBuilder UseSentry(this ILoggerBuilder builder, string configSection = "Sentry")
        {
            var configuration = builder.Host.Configuration.GetSection(configSection);

            if (string.IsNullOrWhiteSpace(configuration["Dsn"]))
            {
                return builder;
            }

            // Since Sentry 7 the Serilog sink no longer initializes the SDK,
            // so initialize it here, bound to the same configuration section.
            var options = new SentryOptions();
            configuration.Bind(options);

            if (string.IsNullOrWhiteSpace(options.Environment))
            {
                options.Environment = builder.Host.HostingEnvironment.EnvironmentName;
            }

            // Apply Serilog LogContext properties to Sentry events from the first event.
            options.UseSerilog();

            var sdk = SentrySdk.Init(options);

            // Close the SDK when the host disposes the Serilog logger.
            builder.Configuration.WriteTo.Sink(new SentryShutdownSink(sdk));

            // The sink captures log events and breadcrumbs.
            builder.Configuration.WriteTo.Sentry(sinkOptions => configuration.Bind(sinkOptions));

            return builder;
        }
    }
}
