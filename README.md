# Rhythm+ • By Allvexn

Windows-only desktop companion for the Rhythm Plus vertical-scrolling rhythm game.

## Build
Install the .NET 8 SDK on Windows and run `dotnet publish RhythmPlus.csproj -c Release -r win-x64 --self-contained true`.

## Included
- Dark WPF interface, always-on-top main window and Windows capture-exclusion request.
- Insert key toggles the detector.
- Selectable playfield region and 4K–8K key layouts.
- Screen-color sampling near the hit line and simultaneous lane key input.
- Timing-delay setting saved locally.
- GitHub release updater that downloads the Windows ZIP, replaces the executable and restarts.
- GitHub Actions builds Windows binaries on pushes and creates downloadable releases for `v*` tags.

## Accuracy and testing notice
The screen detector is a first-pass color heuristic. It has not been validated against real gameplay and is not guaranteed to achieve perfect accuracy. It currently expects visible colored note pixels at 86% of the selected region height. Note skins, backgrounds, visual effects, scaling, lane geometry, holds, and scroll speed can cause false positives or missed notes. Lane count is selected manually; automatic mode recognition, motion-based timing prediction, hold-tail-specific handling, and automatic calibration still need work. Test in practice mode before relying on it.

The app is a source/build project until a tagged release is published. The updater requires a GitHub release containing `RhythmPlus-win-x64.zip`.

Repository: https://github.com/Allvexn/Rhythm-
