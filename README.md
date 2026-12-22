# TiledKnight — Unity

A clean, native Unity starter project. This is **not** a browser game or an HTML wrapper.

## Open it

1. On this GitHub page, click **Code → Download ZIP**, then extract the ZIP.
2. Install **Unity 2022.3 LTS (2022.3.76f1)** in Unity Hub.
3. In Unity Hub, choose **Add → Add project from disk** and select the extracted `tiledknight` folder.
4. Open the project and let Unity finish importing. On the first open, it creates and opens `Assets/Scenes/Main.unity` automatically.
5. Press **Play**.

There are no third-party packages to install, no menus, no HUD, and no setup steps inside the game.

## What is in the starter scene

- A centred **20 × 20** grid.
- Tile footprint and depth units taken from the previous TiltedKnight floor reference: **1 × 1 × 1 Unity units**, with up to **3 depth levels**. The initial 20×20 crop is taken from a varied section of the original 64×64 reference so all four depth states are represented.
- Black tile faces and white outlines.
- A separate green surface over each tile, raised by **0.2 tile heights**.
- The brightest explicit green pigment used by the previous forest-ground painter: **RGB(190, 214, 120) / #BED678**.
- The reference camera angle and lens: **44° pitch** and **22° vertical field of view**. The initial distance is set to frame the complete 20×20 area.

## Keep it easy to change

Select **TileKnight World** in the Hierarchy. Its Inspector exposes the grid width and height, tile size, maximum depth, depth seed, source-region X/Z, green colour, paint height, and outline thickness.

After changing a setting, click **Rebuild Floor** in that same Inspector. The generated mesh and materials are stored under `Assets/Generated` and `Assets/Materials`, so the scene is not dependent on a runtime-only web or procedural preview.

## Project structure

- `Assets/Scripts/TileKnightWorld.cs` — the floor generator and reference depth pattern.
- `Assets/Editor/TileKnightWorldEditor.cs` — the Inspector rebuild button.
- `Assets/Editor/TileKnightProjectSetup.cs` — creates the starter scene once on first import.
- `Assets/Scenes/Main.unity` — created automatically on first open.
- `Assets/Generated/` and `Assets/Materials/` — generated scene assets.

The project intentionally starts with only the floor. No gameplay, decorations, menus, or unrelated systems have been added.
