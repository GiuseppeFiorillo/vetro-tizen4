# Porting 0.7.1 to Kant-M2

Historical preparation record for the upstream `v0.7.0..v0.7.1` delta, reconciled against the fork with a three-way merge. Target: QE49Q6FNA, Tizen 4, T-KTM2DEUC-1400.2. This candidate was not separately published. Its changes are included in [0.7.3](RELEASE-0.7.3.md); validation below describes the earlier candidate, not the current release.

## Integrated features

- Inputs, TV/HDMI selection and USB-C/DisplayPort monitor layouts. The initial Tizen 4 path used paired D-Bus key-down/key-up calls where `input_keyevent` was absent. Monitor support remains hardware-dependent. The later 0.7.3 launcher uses uinput for keys that the WM does not deliver.
- Remapper screen-off actions, Power and DisplayPort; settings export/import with an import plan; Extra performance mode with an app allowlist.
- Quick settings groups, Samsung service-stop markers, remote-support, background-delivery and Wi-Fi-presence controls. Runtime masks are reapplied by Vetro without replacing the boot hook.
- Task CPU readings, MQTT channel state and vconf volume/mute readings; Shard, service-restart and update fixes.
- Launcher Back-release handling, lifecycle and screen-off volume fixes; DLL-change detection fingerprints the selected 2.0 or 3.1 assembly even without a version bump.
- Tuner focus, repeat and evdev fixes; atomic channel-file writes use `File.Replace` for an existing file because .NET Core 2.0 lacks the overwrite form of `File.Move`.

## Preserved boundaries

Keep `chain/`, the persistent root daemon, Kant-M2 boot hook and backups, application identity, fork update key/feed, connmanctl/netstat network readers and both corerun 2.0 and 3.1 payloads. Shell revision remains 1: the source manifest changes its version, not its required privileges.

Do not import Quick boot, the early/full firmware-update lock, the STANDALONE guard or the Tizen 10 `vddebugmenu` backend. The fork's firmware switch changes only Samsung's Auto update setting. Settings export/import does not offer Quick boot. Firmware DNS blocking remains an explicit user choice, not a guarantee of complete protection.

## Headphone volume

`OutputPickerModel.VetroSetsLevel()` previously treated output selections 13/14/15/19 like the TV speakers. Wired headphones, line out, USB headsets and Auracast now pass Vol+/Vol−/Mute to Samsung, as Bluetooth and receiver outputs already did. Speaker, Wi-Fi and unknown routes are unchanged. Both launcher builds include the change; route-category checks run on the host. See the separate [Bluetooth-volume notes](BLUETOOTH-VOLUME-KANT-M2.md) for firmware without `input_keyevent`.

## Candidate checks

At preparation time: 6,848 launcher checks, 428 tuner checks, 18 rooting suites, four chain suites, 23 Kant-M2 offline tests and 19 log-parser tests. Node 4.4 syntax was checked for 78 packaged service files and the fork's shims. These were host checks, not proof of on-TV runtime behavior.

With only .NET 11 installed, .NET 10 host tests can run with `DOTNET_ROLL_FORWARD=Major dotnet run -c Release --project dock/tests` (or `tuner/tests`). TV payloads still target .NET Core 2.0 and 3.1.

A temporary RSA-3072 test key produced a 143-file candidate: 2,608,171 decoded bytes and 3,501,148 serialized bytes, shell 1, profile `tizen4-public`. This was not a production-key release. The fork's receiver limits are 300 files, 12 MiB decoded and 8 MiB per POST; rebuilds can change these sizes.

The original hardware checklist covered headphone/receiver volume, Home/Back/standby, TV/HDMI inputs, screen-off wake, tuner channels/guide, MQTT, settings import/export, reversible privacy controls, and update/confirmation/rollback with a custom port. Current results and remaining checks are recorded in the 0.7.3 release notes.
