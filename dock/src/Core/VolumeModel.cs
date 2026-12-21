using System;

namespace Launcher.Core
{
    /// <summary>What a volume key does and how the pill shows it. Pure, so it is tested without a TV.</summary>
    internal static class VolumeModel
    {
        public const int Max = 100;

        // Kant-M2 often returns -1 during HDMI playback. Samsung Home then
        // supplies the physical input, independently of the CEC audio route.
        public static int HdmiPort(int source, string home)
        {
            if (source >= 0) return source >= 13 && source <= 16 ? source - 12 : 0;
            if (string.IsNullOrEmpty(home) || home.Length > 4096) return 0;
            var match = System.Text.RegularExpressions.Regex.Match(home, "\"uuid\"\\s*:\\s*\"SOURCE_TYPE_HDMI([1-4])\"");
            return match.Success ? match.Groups[1].Value[0] - '0' : 0;
        }

        public static bool IsReceiverInput(int source, string home, int receiverPort)
        {
            return receiverPort > 0 && receiverPort == HdmiPort(source, home);
        }

        // A fallback hint only. Report Audio Status overrides it when available.
        public static bool AfterReceiverKey(bool muted, Command key) { return key == Command.VolMute && !muted; }

        // Display prediction only. This receiver reports five points per press;
        // never send this estimate to the receiver or to the TV master level.
        public static int EstimateReceiver(int level, Command key)
        {
            if (key == Command.VolMute) return level;
            return Next(level, key == Command.VolUp ? 1 : -1, 5);
        }

        public static int EaseReceiver(int start, int target, double progress)
        {
            double t = Math.Max(0, Math.Min(1, progress));
            return (int)Math.Round(start + (target - start) * t * (2 - t));
        }

        // The Anynet dock endpoint returns "<0..100 or ?> <mute bit>". Never
        // interpret an absent report, transport error or reserved value as zero.
        public static bool TryReceiverStatus(string text, out int level, out bool muted)
        {
            level = -1;
            muted = false;
            if (string.IsNullOrEmpty(text) || text.Length > 12) return false;
            string[] fields = text.Trim().Split(' ');
            if (fields.Length != 2 || (fields[1] != "0" && fields[1] != "1")) return false;
            if (fields[0] != "?")
            {
                int value;
                if (!int.TryParse(fields[0], System.Globalization.NumberStyles.None,
                    System.Globalization.CultureInfo.InvariantCulture, out value) || value > Max) return false;
                level = value;
            }
            muted = fields[1] == "1";
            return true;
        }

        /// <summary>The level after one key press (dir +1 or -1), kept inside 0..100.</summary>
        public static int Next(int current, int dir, int step)
        {
            int next = current + (dir < 0 ? -step : step);
            return Math.Max(0, Math.Min(Max, next));
        }

        /// <summary>Which speaker picture: 0 muted or silent, 1 low, 2 loud.</summary>
        public static int IconLevel(int volume, bool muted)
        {
            if (muted || volume <= 0) return 0;
            return volume < 40 ? 1 : 2;
        }

        /// <summary>Height of the level inside a track of <paramref name="track"/> px: proportional, so a low level is a low fill (3 px at 1 of 100 on a 280 px track).</summary>
        public static int FillHeight(int volume, bool muted, int track)
        {
            if (muted || volume <= 0) return 0;
            return Math.Max(1, Math.Min(track, (int)Math.Round(track * (double)Math.Min(volume, Max) / Max)));
        }
    }
}
