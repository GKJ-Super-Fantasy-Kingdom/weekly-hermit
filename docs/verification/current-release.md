# Current release

- Status — Local package verified.
- Package — WeeklyHermit 0.1.8
- Game — Super Fantasy Kingdom 0.8.071
- ZIP filename — WeeklyHermit-0.1.8.zip
- ZIP SHA-256 — e893d9d4d7317cce41ab247017b7c15399c89d0ae048e99716c9ef2ebb69024d
- DLL SHA-256 — 329b2c81f51ee035a24b9d9bd043d777ca15ff14b8998805c44b8774c688e5e9
- Verified on — 2026-12-01
- Evidence scope — Installed game checks, package verification and managed-code equivalence with the live-tested candidate.

## Build and package inputs

- [Build project](../../WeeklyHermit.csproj), [package recipe](../../package.py), [manifest](../../thunderstore/manifest.json), [player guide](../../thunderstore/README.md), and [icon](../../thunderstore/icon.png).
- Source revision 621d048ea53f836f03c6ecb19302c472e7e4a347. The package was built from an isolated clean revision against Steam build 27039786 and the BepInEx 5 loader.

## Verification

- Checked manifest, plugin name and version, archive member inventory, icon, README and license bytes.
- Compared the release DLL with the candidate. Managed signatures, method bodies, exception handlers, dependency references, and embedded resources matched after allowing for version metadata.
- The prior-version DLL loaded in the combined Human and Undead gameplay and Continue checks.
