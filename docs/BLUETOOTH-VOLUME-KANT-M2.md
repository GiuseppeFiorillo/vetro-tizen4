# Bluetooth volume on Kant-M2

## TV report

Reference hardware: QE49Q6FNA, T-KTM2DEUC-1400.2, Bose NC 700. With Vetro interception off, the remote adjusts volume; the headphones' own level first needs adjustment using their right-earcup touch control. With interception and Vetro's volume bar on, the launcher logged `key passed to Samsung ... rc=0`, but the level did not change.

The report identified audio output 5 and no `input_keyevent`. Output values 13–19 added during porting do not describe this case. A successful `dbus-send` does not prove that the Bluetooth volume handler received a command. Reloading the dashboard was necessary to confirm the interception switch's actual state.

## Implementation

For Bluetooth outputs 5/6, only when `input_keyevent` is absent, the launcher uses `UinputVolume` rather than WM `Test.EventKey`. It emits the Samsung remote codes 68 (Vol+), 67 (Vol−) and 66 (Mute), with press/sync/release/sync records. It does not set absolute headphone gain or the master volume.

The `Vetro Volume` virtual device advertises only these keys, reuses one descriptor and closes on errors or exit. Vetro's remote readers exclude its name to avoid forwarding loops. Its uinput layout and Samsung identity follow the fork's Home emitter, but successful Home delivery does not validate Bluetooth volume.

Speaker, Wi-Fi, HDMI/optical and `input_keyevent` routes are unchanged. The Vetro volume-bar preference can remain enabled while external volume handling is passed to Samsung, which may display its own bar.

`volume: bluetooth raw key 68 emitted` (or 67/66) means the input records were written, not that the Bluetooth level changed. Errors log `unavailable` and the failing stage; the device closes without a second injection or a master-volume change. A later key press may retry.

## Distribution and validation

The patch is included in the rebuilt 2.0 and 3.1 launcher assemblies in 0.7.3. Updating settings in an older running build does not load it; install the matching WGT or the fork's signed dashboard update.

Hardware validation remains pending. With the Bose connected at a moderate level, try Vol−, one Vol+, a held volume key and Mute twice, then disconnect and check the TV speakers. Also check Home, the pad, standby and Bluetooth reconnection. If volume still fails, collect a diagnostic report containing the new `bluetooth raw key` line, not just the old `key passed to Samsung` line.

Host tests cover 32/64-bit records, codes, single Mute emission, descriptor reuse/cleanup, short writes, open/configuration failures and reader exclusion. They cannot establish Samsung key-router or Bluetooth behavior.
