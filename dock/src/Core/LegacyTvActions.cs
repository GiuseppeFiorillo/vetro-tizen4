using System;

namespace Launcher.Core
{
    internal static class LegacyTvActions
    {
        public static string PreferredApp(string appId)
        {
            // Kant-M2 also registers two firmware components under the Netflix label.
            if (appId == "org.tizen.netflix-app" || appId == "org.tizen.netflixlowmem")
                return "RN1MCdNq8t.Netflix";
            return null;
        }

        public static string Key(string key)
        {
            if (string.IsNullOrEmpty(key) || key.Length > 64) throw new ArgumentException("Invalid key");
            foreach (char c in key)
                if (!((c >= 'A' && c <= 'Z') || (c >= 'a' && c <= 'z') || (c >= '0' && c <= '9')))
                    throw new ArgumentException("Invalid key");
            const string bus = "/usr/bin/dbus-send --system --print-reply --dest=org.enlightenment.wm /org/enlightenment/wm org.enlightenment.wm.Test.EventKey ";
            return bus + "uint32:0 string:" + key + " && " + bus + "uint32:1 string:" + key;
        }

        // QE49Q6FNA: the owner's native Home opens TV Plus on channel 4999.
        public static string Command(string slug, string appId)
        {
            if (appId == "RN1MCdNq8t.Netflix" || PreferredApp(appId) != null)
                return "reply=$(/usr/bin/curl --noproxy '*' -fsS -m 3 -X POST http://127.0.0.1:8001/api/v2/applications/11101200001) && [ \"$reply\" = true ]";
            if (slug == "samsunghome" && appId == SystemLaunch.HomeApp)
                return "/usr/bin/aul_test launch_async_for_uid com.samsung.tv.csfs 5001 entry_point smarthub_key";
            // The Kant-M2 package manifest supplies this URI for the XF86SysMenu launch.
            if (slug == "settings" && appId == "org.tizen.menu")
                return "/usr/bin/app_launcher -s org.tizen.menu uri /opt/apps/org.tizen.menu/res/json/ATSC/menu.json";
            if (appId != "org.tizen.tv-viewer" || (slug != "tvplus" && slug != "livetv")) return null;
            string command = "/usr/bin/aul_test launch_async_for_uid org.tizen.tv-viewer 5001 change_source 0 sourceType 0 sourceName TV mbrIndex -2 __K_EX_LAUNCH_REQUESTOR user";
            if (slug == "tvplus")
            {
                command += "; sleep 0.5";
                foreach (string key in new[] { "4", "9", "9", "9", "Return" })
                    command += "; " + Key(key) + "; sleep 0.2";
            }
            return "( " + command + " ) >>/home/owner/tvlauncher-system-launch.log 2>&1 &";
        }
    }
}
