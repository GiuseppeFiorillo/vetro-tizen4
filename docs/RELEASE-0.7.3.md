# Vetro 0.7.3 for Tizen 4 / Kant-M2

Reference TV: Samsung QE49Q6FNA, Tizen 4, firmware T-KTM2DEUC-1400.2. This is a fork release, not an upstream build or a claim of support for every Tizen 4 TV.

## Changes

- Port the upstream 0.7.1–0.7.3 changes with three-way reconciliation of fork modifications. Preserve Node 4 compatibility, corerun/.NET Core 2.0 and 3.1 payloads, legacy registry/network handling and the fork's update key.
- Fix the Live TV source tile with csfs/legacy source icons; retain upstream WebP and input-key fallbacks.
- Send Teletext and pad keys through a short-lived uinput device on firmware where the WM's `Test.EventKey` succeeds without delivering a key. The emitted device is excluded from Vetro's own remote readers.
- Resolve the live-TV Up shortcut conflict: Up yields to HbbTV without replaying the press; Guide/EPG opens Vetro's guide. CH+/−, Guide/EPG and Info explicitly return to Vetro even when HbbTV retains focus. Right and OK then operate Vetro's channel pad and list until the next handoff. Arrows inside an open Vetro panel remain navigation.
- Update the browser dashboard's guide shortcuts. Up is no longer listed as a Vetro guide-opening key.
- Include source filtering, settings export/import, screen-state shortcut conditions, performance mode, MQTT channel support, TV-Store startup controls, launcher restart/crash handling and SDB handshake/protocol guards. Preserve the fork's no-idle SDB behavior.

## Not included / next work

- **Quick boot:** not implemented in this release; planned for a later update. Its startup-script changes must be reconciled with the existing Kant-M2 boot hook and backup/recovery ownership first.
- **Early/full firmware-update lock:** not imported. The fork's firmware switch changes Samsung's Auto update menu setting only; it is not comprehensive firmware-update protection.
- **Tizen 10 `vddebugmenu` root backend:** not imported; outside the tested Tizen 4 target.
- The persistent root daemon and boot hook are not replaced by a dashboard update. Their separate installation and recovery procedures remain unchanged.

## Validation and limits

The reference TV was used to check installation/startup, the Live TV source tile, channel changes, Guide/EPG, Up activation of HbbTV and return to Vetro's Right/OK controls. HbbTV remains enabled. Its on-channel prompt may time out; this release does not replace the broadcaster's prompt.

Host checks: 167 app suites, 19 rooting suites, 7,093 launcher checks and 441 tuner checks, plus the chain protocol tests. Both launcher and tuner runtime targets were rebuilt. Passing host tests does not establish support for untested firmware.

Still pending: visual confirmation of Teletext from the pad, Bluetooth-volume behavior with the target headphones, broader input/standby regressions, and a complete on-TV update-from-0.5.0/rollback cycle. The .NET 2.0/3.1 runtimes supplied by this firmware are end-of-life; compiling the port does not update them.

## Installation and updates

Existing fork installations that already trust this fork's update key can use **Quick settings → General → Software update**. The update is signed with the existing fork key, uses profile `tizen4-public`, and retains shell revision 1. Builds still trusting upstream require a package reinstall with the same Samsung signing identity.

See [installation](../app/docs/INSTALLATION.md), [update-channel details](../app/docs/UPDATING.md), and the [changelog](../CHANGELOG.md). Never install a package signed with a different author identity over an existing installation without reviewing the migration requirements.
