using System;
using Tuner.Core;

// HbbTV (org.tizen.hbbtv) draws over live TV without taking the window manager's focus: the tuner must step aside by itself.
internal static partial class Tests
{
    private static void HbbtvTests()
    {
        Check(Hbbtv.AppId == "org.tizen.hbbtv", "hbbtv: the app id is Samsung's");
        Check(Hbbtv.IsUp(2) && Hbbtv.IsUp(3), "hbbtv: focused or visible is on screen");
        Check(!Hbbtv.IsUp(0) && !Hbbtv.IsUp(1) && !Hbbtv.IsUp(4) && !Hbbtv.IsUp(-1), "hbbtv: starting, background, closed and no answer are not on screen");
        Check(Hbbtv.YieldOnUp(103, true, false, 2) && Hbbtv.YieldOnUp(103, true, false, 3), "hbbtv: Up while watching yields to focused or visible HbbTV");
        Check(!Hbbtv.YieldOnUp(103, true, true, 3), "hbbtv: Up still navigates an explicit Vetro panel");
        Check(!Hbbtv.YieldOnUp(103, false, false, 3), "hbbtv: hidden tuner leaves Up alone");
        Check(!Hbbtv.YieldOnUp(103, true, false, 4) && !Hbbtv.YieldOnUp(103, true, false, -1), "hbbtv: background or unreadable status does not force a yield");
        Check(!Hbbtv.YieldOnUp(130, true, false, 3), "hbbtv: Guide remains Vetro's shortcut");
        Check(!Hbbtv.YieldOnUp(28, true, false, 3) && !Hbbtv.YieldOnUp(108, true, false, 3), "hbbtv: unrelated keys retain their routing");
        Check(Hbbtv.TvShortcutFront(FrontApp.Kind.Other, Hbbtv.AppId) == FrontApp.Kind.Tv, "hbbtv: explicit TV shortcuts can return to Vetro even while HbbTV keeps focus");
        Check(Hbbtv.TvShortcutFront(FrontApp.Kind.Other, "org.tizen.netflix-app") == FrontApp.Kind.Other, "hbbtv: TV shortcuts never override another app");
        Check(Hbbtv.TvShortcutFront(FrontApp.Kind.Unknown, Hbbtv.AppId) == FrontApp.Kind.Unknown, "hbbtv: stale or failed focus readings are not overridden");
        Check(Hbbtv.TvShortcutFront(FrontApp.Kind.Own, null) == FrontApp.Kind.Own, "hbbtv: own focus unchanged");
    }
}
