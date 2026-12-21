using System;
using System.Globalization;
using System.Threading;
using Launcher.Core;

namespace Launcher.Native
{
    // One loopback request at a time. Held keys replace the queued request;
    // the last report must follow the last key, never a cached volume step.
    internal sealed class ReceiverFeedback
    {
        private readonly object gate = new object();
        private bool busy, queued;
        private int revision;
        private string result;

        public void Cancel()
        {
            lock (gate) { revision++; queued = false; result = null; }
        }

        public void Request()
        {
            lock (gate)
            {
                queued = true;
                if (busy) return;
                busy = true;
            }
            new Thread(Read) { IsBackground = true, Name = "receiver-status" }.Start();
        }

        private void Read()
        {
            string port = ShardLaunch.ServicePort.ToString(CultureInfo.InvariantCulture);
            while (true)
            {
                int id;
                lock (gate)
                {
                    if (!queued) { busy = false; return; }
                    queued = false;
                    id = revision;
                }
                string response;
                try
                {
                    response = Shell.Read("/usr/bin/curl -q -sf --noproxy '*' -m 2 -X POST 'http://127.0.0.1:" +
                        port + "/plugins/anynet/api/cec/volume'");
                }
                catch (Exception) { response = ""; }
                lock (gate)
                {
                    if (id == revision) result = response ?? "";
                    if (!queued) { busy = false; return; }
                }
            }
        }

        public bool TryTake(out string text)
        {
            lock (gate) { text = result; result = null; return text != null; }
        }
    }
}