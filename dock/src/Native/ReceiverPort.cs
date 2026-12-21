using System;
using System.Threading;

namespace Launcher.Native
{
    // Never run busctl on the EFL/key path. A playback device can have the
    // same name as the receiver; only the AUDIO_SYSTEM entry identifies ARC.
    internal static class ReceiverPort
    {
        private static int busy;
        private static volatile int port;
        private static long nextRead;
        private const string Query =
            "B='busctl --system --timeout=1 call org.tizen.tv.hdmicec /org/tizen/tv/hdmicec org.tizen.tv.HdmiCec'; " +
            "set -- $($B GetDeviceCount b true); n=${3:-0}; i=0; " +
            "while [ \"$i\" -lt \"$n\" ] && [ \"$i\" -lt 10 ]; do " +
            "if [ \"$($B GetDeviceType i $i)\" = 'is 0 \"AUDIO_SYSTEM\"' ]; then $B GetDevicePortNum i $i; break; fi; " +
            "i=$((i+1)); done";

        public static int Current(Action<string> log)
        {
            if (DateTime.UtcNow.Ticks >= Interlocked.Read(ref nextRead) && Interlocked.CompareExchange(ref busy, 1, 0) == 0)
            {
                new Thread(() => {
                    try
                    {
                        string value = Shell.Read(Query).Trim();
                        int found = value.Length == 6 && value.StartsWith("ii 0 ", StringComparison.Ordinal) ? value[5] - '0' : 0;
                        port = found >= 1 && found <= 4 ? found : 0;
                        log("volume: CEC receiver port " + port);
                    }
                    catch (Exception) { port = 0; }
                    finally
                    {
                        Interlocked.Exchange(ref nextRead, DateTime.UtcNow.AddSeconds(port == 0 ? 3 : 30).Ticks);
                        Interlocked.Exchange(ref busy, 0);
                    }
                }) { IsBackground = true, Name = "receiver-port" }.Start();
            }
            return port;
        }
    }
}