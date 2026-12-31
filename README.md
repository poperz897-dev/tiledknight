# TiledKnight (Unity)

A 100 x 100 tile map, two tiles deep, with a green paint layer on top.

## Open it

1. Download or clone this repository.
2. In Unity Hub choose **Add > Add project from disk** and pick the `tiledknight` folder.
3. Open it with **Unity 2022.3.62f1**, the version TiltedKnight uses.
4. Press **Play**.

## Controls

| Input | Action |
|---|---|
| Tab | Show or hide the menu |
| P | Paint on / off |
| T | Straight top-down / tilted view |
| Mouse wheel | Zoom |

## Measurements

| Thing | Value |
|---|---|
| Tile | 1 x 1 x 1 Unity units |
| Map | 100 x 100 tiles, 2 layers deep |
| Paint | 0.1 thick, colour #93A868 |
| Grass | cropped sprites, placed flat on the paint; off until `PlaceGrass` is true |
| Top layer with paint | 1.1 |
| Camera | 44 degree pitch, 22 degree field of view (as TiltedKnight) |

Under the paint are TiltedKnight's square stone tiles in greyscale. The paint itself has no outlines.
The camera distance is chosen so the whole map fits the window.

## Grass

Set `PlaceGrass = true` in `Assets/Scripts/TileKnightSettings.cs` to scatter the sprites. They never overlap,
and `MaxGrass`, `MaxGrassCover` and `GrassGap` limit how many there are. The same `Seed` gives the same layout;
changing the map size gives a new grass layout, while the paint colours stay where they were.

## Floor (new)

- The floor and its grass are one painting, `Assets/Resources/floor_paint.jpg` (6400 px, made for 100×100).
- Small clumps, clovers and white blossoms are separate sprites on top. The raspberry is hidden by default (`R` shows it).
- Keys: `G` plants on/off, `R` raspberry on/off, `P` paint on/off, `T` straight top-down, `Tab` menu.
- Amounts per 100 tiles are in `Assets/Scripts/TileKnightSettings.cs` (`Clumps`, `CloverGroups`, `Blossoms`).
- Standing clumps sway a little; `WindSway` in the settings sets how far (0 = still).
- Bigger maps (up to 400×400): change `Width` and `Length`. The painting repeats every 100 tiles without a visible join.
- Not done yet: character movement and sorting behind clumps, dirt patches, paths and snow.
