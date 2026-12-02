# Vetro 0.7.3.1 for Tizen 4 / Kant-M2

This patch release fixes teletext on the reference Samsung QE49Q6FNA, Tizen 4, firmware T-KTM2DEUC-1400.2.

## Changes

- CH+/− turn teletext pages without waking Vetro or changing the channel.
- Vetro resumes automatically when the teletext page closes. A failed state reading is not treated as a close; another app or input cancels the teletext return, and launcher windows delay it.
- Closing Vetro's pad does not reclaim focus over an open teletext page.
- The fork's injected TTX key uses a Smart Control identity so Samsung can show its native teletext sidebar. Vetro excludes this injected input device from its readers and remote picker.

The owner confirmed page navigation, the sidebar and automatic tuner return on the reference TV. Other firmware remains untested. Existing 0.7.3 limitations, including Bluetooth-volume and full OTA/rollback hardware validation, still apply. The boot hook and persistent root daemon are unchanged.

Host validation: 167 app suites, 19 rooting suites, 7,094 dock checks and 458 tuner checks pass. Both .NET Core 2.0 and 3.1 fork payloads were rebuilt. The tuner-only upstream branch passes 442 checks; a full upstream build against the reference TV's older TVService DLL is incompatible with upstream's existing disposable-interface usage, so newer-firmware compilation and hardware validation remain for upstream.

## Version and installation

The public release is **0.7.3.1**, tagged `v0.7.3.1-tizen4`. Its package, dashboard and signed OTA bundle report **0.7.301**: installed updaters accept only three numeric version components and would reject `0.7.3.1`.

Existing fork installations trusting the fork key can use **Quick settings → General → Software update**. Shell revision remains **1**. The update feed is the repository's `updates` branch; the release attachments contain the same signed bundle and index. No personal Samsung signing certificates or private keys are distributed.

The upstream PR contains only tuner/teletext ownership and return logic. The fork-only sidebar/input-identity changes are excluded.
