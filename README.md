# Rhythm+ • By Allvexn

Windows-only desktop companion for the Rhythm Plus vertical-scrolling rhythm game.

## Build
Install the .NET 8 SDK on Windows and run `dotnet publish RhythmPlus.csproj -c Release -r win-x64 --self-contained true`.

## Included
- Dark WPF interface, always-on-top main window and floating status indicator.
- Main window, selector and indicator request Windows capture exclusion.
- Insert key toggles the detector.
- Drag-to-select playfield overlay.
- Initial automatic 4K–8K lane-count guess from vertical lane separators, with manual override.
- 4K–8K keyboard layouts and simultaneous lane key input.
- Screen-color sampling near the hit line; keys release when note pixels leave the line.
- Timing-delay setting saved locally.
- GitHub release updater downloads the Windows ZIP, replaces the executable and restarts.
- GitHub Actions builds self-contained Windows binaries on pushes and creates releases for `v*` tags.

## Accuracy and testing notice
This is an early alpha. The screen detector is a first-pass color heuristic, not a validated game-specific vision model. It has not been tested against live gameplay and is not guaranteed to achieve perfect accuracy. It assumes visible colored note pixels at 86% of the selected region height. Note skins, background effects, scaling, lane geometry, overlapping notes, hold-note tails, and scroll speed can cause false positives or missed notes. Automatic lane detection is heuristic and may need manual correction. Timing delay is a simple post-detection delay, not automatic latency calibration. Real-game testing, motion-based timing prediction, robust hold-tail handling and calibration remain outstanding.

## Downloads and updates
The latest successful push build is available from its GitHub Actions run artifact. To publish the first permanent in-app update, open Actions → Build Rhythm+ → Run workflow, enter `v0.1.0` in `release_version`, and run it. Later releases can be published by pushing a version tag such as `v0.1.1`. The workflow attaches `RhythmPlus-win-x64.zip` to each GitHub release. The updater expects that exact asset name.

Repository: https://github.com/Allvexn/Rhythm-
