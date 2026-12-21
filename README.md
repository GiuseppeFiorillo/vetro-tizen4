<p align="center"><img src="app/icon.png" alt="Vetro app icon" width="112"></p>
<h1 align="center">Vetro for Tizen 4</h1>
<p align="center"><strong>Launcher. Debloater. Remapper.<br>Vetro's TV manager, adapted for Samsung Kant-M2.</strong></p>
<p align="center">
  <a href="#whats-new-in-073">What's new</a> ·
  <a href="#vetro-ui-preview">Vetro UI</a> ·
  <a href="#debloater">Debloater</a> ·
  <a href="#remapper">Remapper</a> ·
  <a href="#installation">Install</a> ·
  <a href="#compatibility-and-limits">Compatibility</a> ·
  <a href="https://github.com/GiuseppeFiorillo/vetro-tizen4/releases/latest">Latest release</a>
</p>

A fork of [Vetro](https://github.com/andrearicci93/vetro) for Samsung's 2018 Kant-M2 TVs. Manage installed apps, privacy settings and remote shortcuts from a browser, with an optional lightweight launcher and a root daemon that can start automatically with the TV.

This fork has been tested on two Kant-M2 sets: **Samsung QE49Q6FNA, Tizen 4, firmware T-KTM2DEUC-1400.2** and **Samsung QE65Q7FNA (Q7FN, model code `18_KANTM2_QTV`), Tizen 4.0** (European unit; exact firmware build not recorded). Other Tizen 4 models and firmware versions have not been validated. For newer TVs, start with the [upstream project](https://github.com/andrearicci93/vetro).

[Installation guide](app/docs/INSTALLATION.md) · [Root persistence](kant-m2-root/README.md) · [Development](docs/DEVELOPMENT.md) · [Security](SECURITY.md)

> [!IMPORTANT]
> **A Samsung firmware update can remove root access.** Unlike upstream's full update lock, this fork's **Disable automatic firmware update** switch only changes Samsung's Auto update menu setting. **Quick boot and the early/full firmware-update lock are not included yet.** Do not rely on the menu toggle to block every update route. See [firmware-update limitations and network protection](app/docs/UPDATES-WITHOUT-ROOT.md).

<p align="center">
  <img src="app/docs/images/launcher-0.7.jpg" alt="Vetro launcher preview: app tiles, All apps and Samsung Home, with Sources above and Control center below" width="1000">
  <br><em>Upstream Vetro launcher preview, rendered from its code. This is not a photograph of the Kant-M2 test TV.</em>
</p>

## What's new in 0.7.3.1

- **Teletext:** CH+/− turn pages without changing channels; the tuner returns automatically when teletext closes. Samsung's native sidebar appears when teletext is opened from Vetro's pad. All three behaviors were confirmed on the reference TV.
- **Version numbering:** this patch is named **0.7.3.1**; the package and OTA use **0.7.301** for compatibility with installed updaters. [Patch release notes](docs/RELEASE-0.7.3.1.md).

Also included from 0.7.3:

- **Vetro UI:** the launcher, Control center, Live TV, volume bar and number pad have their own dashboard page with previews and individual controls.
- **Live TV and HbbTV on Kant-M2:** the Live TV source tile uses the firmware's csfs icon fallback. Guide/EPG opens Vetro's guide; Up leaves room for HbbTV. CH+/−, Guide/EPG or Info return to Vetro's controls without disabling HbbTV.
- **Upstream launcher and input fixes:** custom-launcher Home handling, WebP input pictures, connected-source filtering and source visibility options, adapted to the older runtime.
- **Settings and shortcuts:** settings-file export/import, screen-state conditions for shortcuts, screen-off actions, Extra performance mode, task CPU readings and MQTT channel state.
- **Service hardening:** filtered-key screensaver activity handling, SDB handshake/protocol guards and TV-Store service startup controls. The fork retains its own root daemon, boot hook and update key.
- **Signed fork updates:** already on a compatible fork installation? Open **Quick settings → General → Software update**. See [supported installation requirements](app/docs/UPDATING.md).

Live TV source selection, tuning, the guide, HbbTV handoff and teletext were checked on the reference QE49Q6FNA. Bluetooth-volume hardware validation and a full on-TV OTA/rollback cycle remain pending. [Release notes and limitations](docs/RELEASE-0.7.3.1.md) · [Changelog](CHANGELOG.md)

## Vetro UI (Preview)

Vetro UI is everything Vetro draws on the TV. Open the dashboard's **Vetro UI** page to enable each part separately; switching it off leaves Samsung's own controls available again.

> [!NOTE]
> **Vetro UI is experimental.** The upstream previews below show sample apps and devices, not a claim that every feature has been tested on Tizen 4. Firmware-dependent controls can be unavailable. See [Compatibility and limits](#compatibility-and-limits) and [reporting a problem](#report-a-problem).

- **Launcher:** your apps on the Home key. Start with Samsung's Home row, then hold OK to move a tile or remove it from Vetro's row. **All apps** lists installed apps; **Up** opens Sources, where TV/HDMI entries can be added to the row. A custom launcher can open another installed app on Home instead. Samsung's apps are not removed.
- **Control center:** **Down** from the apps row opens up to three cards: **Task manager**, **Audio output**, **Picture mode**, **Sleep timer**, or a card supplied by a Shard. Hold OK in Task manager to close an app. Available audio devices and settings depend on the TV.
- **Live TV:** a channel banner, channel list, channel pad, Info panel, guide and audio controls over the broadcast picture. Samsung's `tv-viewer` remains running and supplies the picture. In this fork, **Guide/EPG** opens the guide; **Up** hands control to HbbTV when its app is focused or visible. **Right** opens Vetro's channel pad and **OK** its channel list after returning with CH+/−, Guide/EPG or Info. Arrows inside an open Vetro panel remain navigation. [Live TV guide](app/docs/TUNER.md)
- **Volume bar and number pad:** place Vetro's volume bar on a screen edge or hide it, and use the 123 pad for channel entry and TV keys. These features need remote interception. Routes such as HDMI receivers, optical and Bluetooth pass volume handling to Samsung rather than changing the TV-speaker level; the legacy Bluetooth path still needs hardware validation.

The upstream Q80A memory measurements are not measurements of this port. Samsung Home remains available on demand, and actual memory savings vary by model and running apps. [Vetro UI guide](app/docs/VETRO-UI.md)

<p align="center">
  <img src="app/docs/images/control-center-0.7.jpg" alt="Control center preview with running apps, audio outputs and picture mode cards" width="1000">
  <br><em>Upstream Control center preview with sample apps and audio devices.</em>
</p>

<p align="center">
  <img src="app/docs/images/vetro-ui-0.7.jpg" alt="Vetro UI dashboard, Launcher tab, with Control center card previews and switches" width="1000">
  <br><em>The Vetro UI dashboard. Available controls and key instructions differ in this Tizen 4 fork.</em>
</p>

## Debloater

See the apps and background services on your TV, read what they do, and disable supported components with reversible controls. Stopping a process is different from disabling an app; uninstalling an app may require its installer to recover it.

**Quick settings** groups the controls by purpose:

- **General:** Software update, storage cleanup, the Auto update menu setting, background app delivery, optional LAN SDB access, settings-file export/import, Restore the TV and Remove Vetro.
- **Privacy and ads:** viewing-data collection, advertising/tracking services and optional DNS blocking. DNS filtering does not guarantee that all ads or telemetry are blocked.
- **Voice:** available voice assistants and their background services. Disabling voice can also disable the remote's microphone button; read the confirmation first.
- **Disable:** supported Samsung services and apps, including optional HbbTV, Multi View, Ambient, AirPlay and TV Plus controls. Newer features such as Vision AI are firmware-dependent, not promised on Kant-M2. HbbTV does not need to be disabled for the Live TV key handoff.
- **Experimental:** Extra performance mode, remote-key-guide controls and TV-Store startup options where available. **Quick boot is not part of this release.**
- **Uninstall:** remove selected built-in apps where the TV allows it; **Keep removed apps removed** can prevent their return. Review the removal and recovery warnings.

Each control reports its result or why it is unavailable. The fork does not make unsupported newer-TV services available by displaying their names.

<p align="center">
  <img src="app/docs/images/quick-settings-0.5.jpg" alt="Quick settings dashboard with privacy, viewing-data collection and DNS blocking switches" width="1000">
  <br><em>Quick settings, Privacy and ads (earlier upstream screenshot).</em>
</p>

**Apps and processes** lists apps and services with descriptions, state, resource readings and startup flags. Search by name or purpose, then inspect the confirmation before stopping, disabling or uninstalling a component. Protected system components are excluded from destructive actions; sensitive factory/hotel functions have additional guards.

<p align="center">
  <img src="app/docs/images/task-manager-0.5.jpg" alt="Apps and processes page showing tracking components, descriptions, app state and startup flags" width="1000">
  <br><em>Apps and processes (earlier upstream screenshot).</em>
</p>

**Restore or remove:** **Quick settings → General → Restore the TV** shows the changes Vetro recorded before restoring them. Uninstalled apps, changes without a saved previous value and changes made by third-party Shards can need manual recovery. Removing Vetro's app does not by itself uninstall the separate Kant-M2 boot hook; follow the [installation and recovery guide](app/docs/INSTALLATION.md).

## Remapper

Capture a remote key, then choose an action: open an app, send another supported key, select a TV/HDMI input, or turn the picture off while sound continues. Shortcuts can be restricted to screen-on or screen-off states and survive restarts. Vetro UI's reserved keys take precedence while its panels are open.

The input page also recognizes supported HDMI/DisplayPort/USB-C monitor layouts; those layouts are inherited upstream functionality, not validation of a monitor on this fork. [Input compatibility](app/docs/INPUTS.md)

<p align="center">
  <img src="app/docs/images/remapper-0.5.jpg" alt="Remapper dashboard: capture a remote key and choose a shortcut action" width="1000">
  <br><em>The Remapper (earlier upstream screenshot).</em>
</p>

## Also included

- **Vetro Shards (plugins):** add dashboard pages, launcher-tile handlers and Control center cards. Third-party plugins are not a security sandbox: they can run with Vetro's privileges, including root. Review their code and permissions. [Plugin guide](app/docs/plugins.md)
- **Settings and controls:** supported picture/audio settings, network and input information, saved values and remote-key controls.
- **MQTT and Home Assistant:** sensors, controls and topic-triggered actions, including channel state. [Setup guide](app/docs/mqtt/README.md)
- **Resource monitor:** CPU, RAM, swap, storage and process information. Live sampling is opt-in and stops after two minutes.
- **Diagnostics:** redacted reports for troubleshooting. Read them before sharing; they can contain app names. [Report format](app/docs/DIAGNOSTIC-EXPORT.md)
- **Automatic root-daemon startup:** optional Kant-M2 boot hook, plus a host supervisor for reverse-shell sessions. Installing Vetro does not itself root the TV. [Root persistence](kant-m2-root/README.md)

## Compatibility and limits

The Tizen 4 port adds Node 4 compatibility, older registry and filesystem layouts, a `netcoreapp2.0` launcher running through Samsung's `corerun`, and legacy tuner/input actions. The `netcoreapp3.1` launcher build is retained for firmware that provides `dotnet`.

**0.7.3** includes the upstream 0.7.1–0.7.3 changes adapted for Tizen 4, including Inputs, settings-file export/import, performance mode, screen-off shortcuts, task CPU readings, privacy controls and launcher/tuner/update fixes. Live TV source selection, channel switching, Guide/EPG and the HbbTV key handoff were checked on the reference TV. See the [0.7.3 release notes](docs/RELEASE-0.7.3.md) for validation and remaining limitations.

Vetro Live TV includes a corerun 2.0 build compiled against the Kant-M2 firmware’s broadcast client, alongside the 3.1 build. **Guide/EPG** opens the guide; **Up** hands control to HbbTV. **CH+/−, Guide/EPG or Info** return to Vetro, where Right opens the channel pad and OK opens the channel list. HbbTV is not disabled by this handoff.

**Not included yet:** upstream Quick boot and the early/full firmware-update lock. Quick boot is deferred to a future update and must be reconciled with the existing Kant-M2 boot hook before enabling it. This release's firmware switch only changes Samsung's Auto update setting; it does not block all firmware-update routes. The Tizen 10 `vddebugmenu` root backend is outside this fork's scope. The existing boot hook, root daemon and signed update channel remain unchanged.

The boot hook has been observed starting the root daemon after a cold boot without the USB stick on both tested sets (QE49Q6FNA and QE65Q7FNA). This is a result for those devices and firmware, not a guarantee for other sets. Memory figures and compatibility reports in inherited upstream documents refer to their stated hardware; they are not performance claims for this port.

On the QE65Q7FNA, an app's loopback (`127.0.0.1`) connection to a local service was unreliable, so Vetro's on-TV page uses the `#122` fallback to the TV's own LAN address. Status and probe reads work there, but the on-screen quick-control buttons send a `POST` whose browser `Origin` is neither opaque (`null`) nor the LAN address Vetro answers on, so the dashboard's same-origin guard refuses them (*"Use an IP address or localhost with a matching browser origin"*). On this set, open the dashboard from a browser pointed at the TV's IP and port, where the page `Origin` matches the host and the controls work; the packaged on-TV widget would need a Vetro-side change to pair or send a matching `Origin` on such firmware.

## Installation

The supported route for the tested Kant-M2 TV is:

1. Obtain a root shell using the [Kant-M2 USB root project](https://github.com/GiuseppeFiorillo/samsung-tv-usb-root-kant-m2).
2. Build this fork and sign the package with your own Samsung certificates.
3. Install the package from the root shell and open Vetro on the TV.
4. Optionally install the [boot hook](kant-m2-root/README.md) to start the daemon on subsequent boots.

Follow the [complete installation and recovery guide](app/docs/INSTALLATION.md). In-app updates use only this fork’s signed release channel; upstream updates are not accepted. See [updating and publishing releases](app/docs/UPDATING.md). Upstream catalog packages do not include this port. Keep Vetro on a trusted LAN; its dashboard uses HTTP and must not be exposed to the Internet.

The Python and shell host tools are intended for **Linux and macOS**. USB flashing commands differ by host OS and are documented separately. The hardware validation was performed using macOS; Linux host execution has not yet been independently validated. Host operating system and TV compatibility are separate requirements.

## Repository layout

| Directory | Purpose |
| --- | --- |
| `app/` | Dashboard, background service, shared app code and tests |
| `dock/` | Native launcher source and desktop tests |
| `tuner/` | Native Live TV source, resources and desktop tests |
| `chain/` | Tizen 4 package builder, loopback adapter and Node root daemon |
| `kant-m2-root/` | Optional boot hook, host supervisor and offline tests |
| `rooting/` | Upstream integration, runtime payloads and signing dependencies |
| `docs/` | Development and release documentation |

## Development

Start with [development and checks](docs/DEVELOPMENT.md). Maintainers: see [upstream history and future merges](docs/UPSTREAM-MAINTENANCE.md) for the reconciled ancestry and the Tizen 4 differences that must be preserved.

The host supervisor and boot installer can be tested without a TV:

```sh
cd kant-m2-root
./check.sh
```

Application checks, from the repository root:

```sh
node app/tests/run.cjs
node rooting/tests/run.cjs
```

[Contributing](CONTRIBUTING.md) · [App architecture](app/README.md) · [Plugin guide](app/docs/plugins.md) · [Changelog](CHANGELOG.md)

## Report a problem

1. Open **Quick settings → Developer settings → Diagnostic report → Download report** in the dashboard.
2. Read the report before sharing it. Diagnostic exports are redacted, but they still list app names.
3. Open a [log report issue in this fork](https://github.com/GiuseppeFiorillo/vetro-tizen4/issues/new?template=log_report.yml) with the exact model, firmware, Vetro version, steps, expected result and actual result. Attach the report after reviewing it.

For Vetro UI issues, name the affected part (launcher, Control center, Live TV, volume bar or number pad) and the keys you pressed. Please report Tizen 4 fork problems here rather than assuming they reproduce in upstream Vetro.

## Upstream and community

For newer TVs, upstream compatibility reports, general Vetro discussion and the original project, see [andrearicci93/vetro](https://github.com/andrearicci93/vetro) and the [Vetro Discord](https://discord.gg/Pe9BmthUar). This repository's releases and signed update feed are separate from upstream's.

## Contributors

Thanks to the people who contributed code and documentation to Vetro (including adapted work whose PR is still open):

- [swiezaczek](https://github.com/swiezaczek): upstream code reviews, launcher/Task manager fixes, filtered-key screensaver activity handling and SDB protocol hardening, among other 0.7.x improvements ([#218](https://github.com/andrearicci93/vetro/pull/218), [#268](https://github.com/andrearicci93/vetro/pull/268), [#270](https://github.com/andrearicci93/vetro/pull/270)).
- [YounessFkhach](https://github.com/YounessFkhach) and [chemicalsno](https://github.com/chemicalsno): upstream Home-key claim work for the launcher and custom launcher ([#341](https://github.com/andrearicci93/vetro/pull/341), [#184](https://github.com/andrearicci93/vetro/pull/184)).
- [genesai](https://github.com/genesai): upstream HbbTV-link app launches ([#211](https://github.com/andrearicci93/vetro/pull/211)); [BirikuSistema](https://github.com/BirikuSistema): Bluetooth-remote rediscovery after standby ([#219](https://github.com/andrearicci93/vetro/issues/219)).
- [paradox12357](https://github.com/paradox12357): upstream Odyssey OLED G8 input layout and switching work ([#314](https://github.com/andrearicci93/vetro/pull/314), [#316](https://github.com/andrearicci93/vetro/issues/316)); monitor hardware validation belongs to those upstream reports, not this fork.

- [zerodevb](https://github.com/zerodevb): dashboard and API pairing sign-in ([#9](https://github.com/andrearicci93/vetro/pull/9)).
- [Firaenix](https://github.com/Firaenix): CoBA multi-app Home guard, still selection, raw navigation and delayed Home echoes, adapted into the bundled launcher ([#23](https://github.com/andrearicci93/vetro/pull/23), [#24](https://github.com/andrearicci93/vetro/pull/24)).
- [pponce](https://github.com/pponce/vetro): remote input and queued actions are cancelled when the service stops ([#138](https://github.com/andrearicci93/vetro/issues/138)).
- [zabique](https://github.com/zabique/vetro) (branch `fork/extras`): the ideas and first implementations of Keep removed apps removed, Disable AirPlay, the restart check after a snapshot boot and stopping the HbbTV service app, re-written for Vetro.
- [skjnldsv](https://github.com/skjnldsv): measured that The Frame 2025 (Tizen 9) blocks loopback for apps and proposed reaching the service through the TV's own address ([#122](https://github.com/andrearicci93/vetro/issues/122), [#123](https://github.com/andrearicci93/vetro/pull/123)); adapted for the sign-in. Not tried on a TV yet.
- [Merennor](https://github.com/Merennor): Node 4.4 compatibility for the integration adapter and unsupported-root fallback on Tizen 4 ([#75](https://github.com/andrearicci93/vetro/pull/75)).

- [tomcraft](https://github.com/tomcraft): direct TV-tuner key, and the remote found again after a restart ([#31](https://github.com/andrearicci93/vetro/pull/31), [#32](https://github.com/andrearicci93/vetro/pull/32)).
- [SalustLab](https://github.com/SalustLab): the service on Node 4.4, app-only ([#33](https://github.com/andrearicci93/vetro/pull/33)).
- [domenix](https://github.com/domenix): start at boot when the installer ignores the package flags, S90C compatibility details, app IDs for repeated names ([#27](https://github.com/andrearicci93/vetro/pull/27), [#29](https://github.com/andrearicci93/vetro/pull/29), [#52](https://github.com/andrearicci93/vetro/pull/52)).
- [bertrandom](https://github.com/bertrandom): Tizen Studio links in the installation guide ([#47](https://github.com/andrearicci93/vetro/pull/47)).
- [PatrickSt1991](https://github.com/PatrickSt1991): Apps2Samsung credit ([#21](https://github.com/andrearicci93/vetro/pull/21)).

People who reported problems or shared results from their TVs are credited in the [changelog](CHANGELOG.md).

## Credits & license

Vetro builds on [Chris Ritsen and contributors' Samsung TV root research](https://github.com/chris-ritsen/samsung-tv-root), including runtime detection and compatibility checks adapted from [v0.0.12](https://github.com/chris-ritsen/samsung-tv-root/releases/tag/v0.0.12) under the Unlicense. [Glasshouse](https://github.com/rorygallagher2024/glasshouse) inspired the TV-management concept and dashboard. [TizenBrew, TizenTube and tizen.js](https://github.com/reisxd) informed installation and runtime research; [Samsung's developer documentation](https://developer.samsung.com/smarttv/develop/getting-started/using-sdk/tv-device.html) documents the device workflow. The install-leftovers cleanup is ported from [Apps2Samsung](https://github.com/Apps2Samsung/Apps2Samsung), which upstream recommends for installation on Tizen 6 and newer. See [third-party notices](THIRD_PARTY_NOTICES.md) for provenance and licenses.

Original Vetro code and this fork's additions are [MIT licensed](LICENSE); vendored code retains its own license. Independent, experimental software, provided as is and unaffiliated with Samsung or the projects above. 

**Fork provenance.** This repository started from [andrearicci93/vetro](https://github.com/andrearicci93/vetro) 0.5.0 and now incorporates upstream history through `v0.7.3`, with documented Tizen 4 adaptations and exclusions. The Tizen 4 port, the `chain/` Node root daemon and the `kant-m2-root/` add-on were written for this fork and are released under the same MIT license. The root agent keeps the upstream `SAMSUNG-TV-ROOT/1` wire protocol. This fork is not maintained by, or affiliated with, the upstream project.
