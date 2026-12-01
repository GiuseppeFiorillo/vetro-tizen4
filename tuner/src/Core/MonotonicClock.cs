using System.Diagnostics;

namespace Tuner.Core
{
    internal static class MonotonicClock
    {
        public static long Milliseconds => (long)(Stopwatch.GetTimestamp() * (1000.0 / Stopwatch.Frequency));
    }
}
