# Receiver lock (optional, Kant-M2)

This example is not bundled with the Vetro app. From the repository root, build with `dotnet build tools/SoundRoute/SoundRoute.csproj -c Release` and then `node tools/SoundRoute/bundle.cjs`. The generated `tools/SoundRoute/bin/audio-lock.vplugin` contains the helper and its digest. Install that bundle through the Shards dashboard, not the unbuilt source folder. No signing profile is needed to build the example.

Enforcement starts **off**. Use **Force receiver** in Control Center or the shard's **Audio output** page. When on, it checks immediately at startup and agent reconnect, then every eight seconds. Two consecutive off-route samples trigger a correction; attempts are limited to one per minute. Routes 2, 8, 12 and 17 already count as receiver outputs. Disable enforcement before deliberately selecting another speaker. Disabling stops future corrections; it does not change the current speaker.

## Commands it runs

The `exec` permission reads `file/private/sound/feature/SpeakerSelection` via `vconftool get` and invokes `SoundRoute.dll receiver` via Tizen 4's `corerun` and CoreCLR 2.0. The helper checks the native route, requests receiver route 2 if needed, and verifies the result. It does not write vconf or modify HDMI settings. Settings contain only the enforcement flag and receiver target.

AI-assisted implementation. Tested on a QE65Q7FNA: a switch from TV speakers to ARC was confirmed by the native API and by listening. Standby recovery and other models remain unverified.