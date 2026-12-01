# Upstream history and future merges

## Reconciliation after the 0.7.3 release

The published fork release `v0.7.3-tizen4` (`df1a9c8609f778fc297fcbb73e0dbd4c2c6c7333`) integrated upstream source changes without preserving their ancestry. The subsequent reconciliation is a normal two-parent merge of upstream **`v0.7.3`**, not upstream `main`, and does not rewrite the released tag, bundle or update feed. Git now records the upstream commits as ancestors of the fork.

The merge used the actual common ancestor `42bceac690aed4c3ac42cfd2c85f20054fc8c81b`. Seventy-four conflicts were reviewed against the released port and upstream tag. Existing ported runtime implementations were retained where they intentionally differ; this is not permission to assume those differences are upstream changes in future merges.

Newly integrated upstream material includes log-parser fixes and regression tests, dynamic privileged-module release auditing, generic root-agent channel/late-answer handling and its tests, documentation and UI screenshots. The root-agent module is part of the generic integration source; the tested Tizen 4 package instead uses `chain/service/root-agent-server.js` and is unaffected by those channel changes. Tuner and firmware-protection documentation is adapted to the fork rather than advertising unavailable upstream behavior.

## Intentional differences retained

| Area | Retained fork behavior / reason |
| --- | --- |
| `app/build.cjs`, `chain/`, manifests, update key/feed | Tizen 4 profile and package collection, persistent daemon protocol, shell 1 and this fork's signing identity. No upstream public-key replacement. |
| `compat.js`, registry/component/privacy readers, `tv-settings.js` | Node 4 shims and bounds checks, SQLite without unsupported `-readonly`, connmanctl/netstat instead of unavailable JSON/ip APIs. |
| `dock.js`, native launcher, source catalog and input helpers | corerun 2.0 selection, legacy Home/TV actions, dlopen/dlsym, correct assembly resource paths, csfs icon fallback and uinput key delivery. Preserve headphone/Bluetooth routing. |
| `tuner.js`, `tuner/`, tuner-page/dashboard help | 2.0 and 3.1 targets, legacy Samsung interfaces, monotonic clock and atomic file compatibility; tested HbbTV Up handoff and Guide/CH/Info return. |
| `quick-wins.js`, blocklist, settings backup, restore, dashboard | Quick boot and the early/full firmware lock remain excluded. The Auto update menu toggle does not promise full update protection. |
| Root platform/backend and SDB tunnel | Preserve fork startup/boot-hook ownership and no-idle policy. Do not select or package the Tizen 10 `vddebugmenu` backend. |
| Root payloads and native DLLs | Keep the port's source-matched runtime builds instead of replacing them with upstream binaries for newer runtimes. |
| Release tooling and update fixtures | Keep the fork's chain collector and actual fork compatibility assumptions. Upstream's new size tooling/0.5.0 fixtures describe a different package; they are not silently substituted for fork release validation. |
| Design experiments | Previously omitted preview/challenge trees and duplicate design assets remain omitted; runtime resources are retained. |

Packaged runtime sources, compiled payloads and the file collection used by the Tizen 4 package are checked against the released tree. Normalize only generated `service/build-info.js` provenance when comparing package bytes. A history/documentation merge is not a new TV release and must not overwrite an existing versioned OTA bundle.

Reconciliation checks: both collectors produce 151 package files, with identical SHA-256 values for every file when `VETRO_SOURCE_REVISION` is fixed to the same value. App tests (167 suites), rooting tests (19 suites), launcher checks (7,093), tuner checks (441), chain tests, the Kant-M2 offline checks, log-parser tests (20) and the release audit pass locally. This verifies preservation of the released TV package, not hardware validation of the separately imported generic root-agent code.

## Future updates

1. Fetch upstream and select an explicit release tag. Inspect its changes and release notes before starting a merge; do not blindly sync upstream `main`.
2. Create a topic branch from a clean fork `main`, then run `git merge --no-commit --no-ff <upstream-tag>`.
3. Review both conflicts and cleanly merged changes. Keep the boundaries above explicit; adapt new features to Node 4/corerun 2.0 or document their exclusion.
4. Run app, rooting, chain, boot-hook, native launcher/tuner, parser and release-audit checks. Verify package contents, update signatures and compatibility with supported installed fork versions.
5. Merge the reviewed topic branch without squashing away the upstream merge parent. For selected individual fixes, `git cherry-pick -x` preserves a source reference but does not make the entire upstream branch an ancestor.
6. Publish only after a deliberate version bump and the applicable TV checks. Keep release tags and already published signed assets immutable.

GitHub's ahead/behind count against upstream `main` may remain nonzero: it includes commits after the selected tag and independent fork commits. It is not a release-compatibility check.
