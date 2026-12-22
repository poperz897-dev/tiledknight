# TiledKnight (Unity)

A 20 x 20 tile map, two tiles deep, with a green paint layer on top.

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
| Map | 20 x 20 tiles, 2 layers deep |
| Paint | 0.1 thick, colour #93A868 |
| Grass | TiltedKnight strokes, sprigs and clumps, part of the paint (hidden with P) |
| Top layer with paint | 1.1 |
| Camera | 44 degree pitch, 22 degree field of view (as TiltedKnight) |

Under the paint are TiltedKnight's square stone tiles in greyscale. The paint itself has no outlines.
The camera distance is chosen so the whole map fits the window.

## Making the map bigger

Edit `Assets/Scripts/TileKnightSettings.cs`: raise `Width` and `Length`. The colour patches, shading and
grass are worked out from position and `Seed`, so the existing 20 x 20 stays as it was.
The same file holds the colours, patch size, shading and grass density.
