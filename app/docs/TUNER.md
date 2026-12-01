# Vetro Live TV on Tizen 4

Adapted from the upstream 0.7.3 tuner guide. This fork includes .NET Core 2.0/corerun and 3.1 builds. Channel tuning, Guide/EPG and the HbbTV handoff were checked on the Samsung QE49Q6FNA, T-KTM2DEUC-1400.2; this is not validation of other TVs or every tuner feature.

## What the tuner replaces

Vetro draws a channel banner, channel list, number pad, guide and audio controls over live TV. It does **not** disable, remove or close Samsung's `org.tizen.tv-viewer`: that app supplies the picture. Turning Vetro Live TV off restores Samsung's own controls.

The resident process checks Samsung's app status and input roughly twice a second. It stays away on HDMI or while another app has focus, and leaves room for Home and system panels. The tuner reads evdev directly, so focus checks and the launcher's fresh overlay flags prevent it from answering keys meant for other windows. A missing focus API retains the fallback behavior described in [the implementation notes](../../tuner/README.md).

## Enable and prerequisites

Open **Vetro UI → Live TV** and enable the switch. Vetro checks root access, a compatible runtime (corerun 2.0 or dotnet), Samsung's broadcast-service client, `tvs-daemon` and the live TV app. A failed prerequisite is named rather than leaving the feature half enabled. Samsung's client is loaded from the firmware and is never redistributed.

The service supervises the process, restarts it with backoff after failures, and restarts it after an update. **Show tuner now** requests an explicit show; **Refresh** reads its state. Startup and standby behavior on untested firmware are not guaranteed.

## Remote controls

| Button | Vetro action |
| --- | --- |
| CH + / CH − | Next/previous channel and banner; returns from HbbTV to Vetro without tuning twice |
| Guide / EPG | Opens/closes the guide and can return from HbbTV |
| OK | Opens the channel list; selects within the list or number pad |
| Right | Opens the channel pad; navigates within open panels |
| Left | Cycles audio; while the Audio toast is up, Down changes subtitles |
| Back | Closes the open panel, then clears the banner, then selects the previous channel |
| Home | Steps aside for the launcher or Samsung's Home |
| Info | Opens the programme panel; can return from HbbTV |

**HbbTV handoff:** while watching, Up is not a Vetro guide shortcut. It yields to HbbTV when its app is focused or visible, without replaying the press. HbbTV receives arrows and OK until CH+/−, Guide/EPG or Info explicitly returns control to Vetro. Arrows inside an already open Vetro panel remain navigation. HbbTV is not disabled; the broadcaster's on-channel prompt can time out independently.

The launcher's 123 pad routes digits and Info to Vetro while its tuner is shown. Color keys and Teletext first hide it, then go to Samsung. On firmware without working named-key injection, the fork uses a uinput emitter. Visual confirmation of pad Teletext remains pending.

## Files and API

- `tuner/`: native source, pure-logic tests and UI resources.
- `app/native/tuner/`: 2.0 and 3.1 assemblies/runtime configs, without Samsung's DLL.
- `app/service/tuner.js` and `plugin-tuner.js`: prerequisites, supervision and paired `GET /tuner` / `POST /tuner` actions.
- `app/service/tuner-page.js`: dashboard help and previews.
- State: `/opt/usr/home/owner/share/vetro-tuner.json`; PID/log: `/home/owner/vetro-tuner.pid` and `vetro-tuner.log`.
- Control pipe: `/tmp/vetro-tuner.ctl`; commands include `show`, `hide`, `resume`, `guide`, `info`, `list`, `tune N`, `rescan` and `key CODE`. The `.shown` and `.tv` flags are used by the launcher.

Diagnostic exports include bounded counts and prerequisite flags, not the full tuner log. See [development](../../docs/DEVELOPMENT.md) for builds and tests and [release limitations](../../docs/RELEASE-0.7.3.md) for outstanding hardware checks. Cable/satellite, subtitles, HDMI transitions and broader standby regressions remain unvalidated on this fork.
