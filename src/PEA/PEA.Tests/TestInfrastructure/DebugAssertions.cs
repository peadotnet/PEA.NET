using System;
using System.Diagnostics;
using System.Runtime.CompilerServices;

namespace Pea.Tests.TestInfrastructure
{
    internal sealed class DebugAssertException : Exception
    {
        public DebugAssertException(string? message) : base(message) { }
    }

    internal sealed class ThrowingTraceListener : TraceListener
    {
        public override void Fail(string? message, string? detailMessage) => throw new DebugAssertException(message);
        public override void Write(string? message) { }
        public override void WriteLine(string? message) { }
    }

    internal static class DebugAssertions
    {
        [ModuleInitializer]
        internal static void ReplaceProcessTerminatingListener()
        {
            Trace.Listeners.Clear();
            Trace.Listeners.Add(new ThrowingTraceListener());
        }
    }
}
