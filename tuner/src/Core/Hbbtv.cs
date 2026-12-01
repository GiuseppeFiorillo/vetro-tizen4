namespace Tuner.Core
{
    /// <summary>
    /// HbbTV can own a channel's Up shortcut while the tuner window still has focus.
    /// A visible HbbTV app may only be a timed-out prompt: yield on Up, not merely on its visibility.
    /// </summary>
    internal static class Hbbtv
    {
        /// <summary>The app Samsung's red button starts (HbbTV pages in a browser drawn over live TV).</summary>
        public const string AppId = "org.tizen.hbbtv";

        /// <summary>True when the application manager's status means HbbTV is on screen (2 focus, 3 visible).</summary>
        public static bool IsUp(int status) { return status == 2 || status == 3; }

        /// <summary>Leave Up to Samsung while watching; arrows inside an explicit Vetro panel remain navigation.</summary>
        public static bool YieldOnUp(int code, bool tunerShown, bool panelOpen, int status)
        {
            return code == 103 && tunerShown && !panelOpen && IsUp(status);
        }

        // Only for an explicit TV shortcut (CH+/-, Info, Guide), never for polling or arrows/OK.
        // HbbTV can keep focus even after changing channel; that must not prevent returning to Vetro.
        public static FrontApp.Kind TvShortcutFront(FrontApp.Kind front, string appId)
        {
            return front == FrontApp.Kind.Other && appId == AppId ? FrontApp.Kind.Tv : front;
        }
    }
}
