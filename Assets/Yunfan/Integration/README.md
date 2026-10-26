# Yunfan farm: integration prefab

## What it is

`Assets/Yunfan/Integration/Yunfan_Farm.prefab` is my whole farming sim in one root prefab: a 10x10 farm grid, tools, seed bags, a water canal, sprinkler build spots, and a market area with the trade stall, resource board and fertilizer barrel. Wild weeds, boulders and apple trees are spawned at random when Play starts.

All my scripts, prefabs and materials are inside `Assets/Yunfan`. The prefab adds no XR rig, camera, scene settings or project settings. It uses models from `Assets/SharedPackages` (AssetHunts, Pandazole, Veresen, Stylize Water Texture), which are already on main.

## How to add it to a scene

1. Pull the latest main first.
2. Drag `Yunfan_Farm.prefab` into the scene. Add only one instance.
3. Move it to an open, flat area and rotate it around Y if needed. Keep the scale at (1, 1, 1), otherwise the grid size changes.
4. Leave about 16 m x 12 m of free space. Around the root: the farm covers x -5 to 5 and z -5 to 5, the market sits on the +x side (x 5 to 10), and the canal runs along the -z edge (z -6 to -5).

Please don't edit anything inside `Assets/Yunfan`. If something needs to change, message me. To adjust the layout in the scene, only move or rotate the root.

## Scene requirements

- Exactly one XR Origin, with its camera tagged MainCamera. Pop-up texts and the watering can readout face `Camera.main`.
- XR Interaction Manager: XRI creates one automatically if the scene has none.
- No EventSystem is needed for my part. Everything uses grab (grip) and physical contact, with no UI canvases.
- My resources are kept by my own `PlayerResources` and shown on my resource board. They are separate from other teammates' resource systems.

Tested with Unity 6000.5.6f1, XRI 3.5.1, OpenXR 1.17.1 and URP 17.5.0, the same versions as the project.

## How to test

Grab = grip. In the simulator: `G` to grip.

1. Grab the hoe and hit bare ground: a soil plot appears, snapped to the grid.
2. Tilt the watering can over the soil to water it (darker = wetter). Dip the can in the canal to refill.
3. Touch a soil plot with the bottom of a seed bag to plant a crop. Keep the soil wet and it grows; when it shows produce, cut it with the sickle.
4. Hammer a boulder 3 times and chop a tree 3 times with the axe, then grab the pieces for Stone and Wood. Grab apples from trees.
5. Hit a grey build spot with the hammer (2 Stone + 2 Wood) to build a sprinkler. It waters the soil plots next to it.
6. At the market, press the buttons to trade (green = done, red = not enough). Grab the barrel for a fertilizer ball and touch it on a crop.

Each mechanic shows a short pop-up the first time you meet it, once per Play session.
