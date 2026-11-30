using System;
using Serilog.Core;
using Serilog.Events;

namespace Intility.Extensions.Logging
{
    /// <summary>
    /// Keeps the Sentry SDK open for the lifetime of the Serilog logger.
    /// Serilog disposes this sink, and with it the SDK, when the host
    /// disposes the logger. The sink never receives log events.
    /// </summary>
    internal sealed class SentryShutdownSink(IDisposable sdk) : ILogEventSink, IDisposable
    {
        public void Emit(LogEvent logEvent)
        {
        }

        public void Dispose() => sdk.Dispose();
    }
}
