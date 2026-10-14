# CS-417 MP2 – VR Farm

A Unity VR farming world built by our team for CS-417 MP2. Each team member builds their own area as a self-contained root prefab under `Assets/<Name>/`, and all areas are combined in the team main scene.

## Requirements

- Unity 6000.5.6f1 (URP)
- XR Interaction Toolkit 3.5.1, OpenXR 1.17.1, Input System
- Git LFS (run `git lfs install` once per machine before cloning)
- Android Build Support (only needed to build the APK for Meta Quest)

## How to Run

1. Clone the repo and open the project folder in Unity Hub.
2. Open the team main scene: `Assets/Scenes/<MainScene>.unity`.
3. Press Play. Without a headset, the XR Device Simulator is used. With a headset, connect it through Quest Link or build the APK.

## Project Structure

    Assets/
      SharedPackages/   Third-party art packs used by more than one member
      Yunfan/           Yunfan's farm area
      <Name>/           Other members' areas
      Scenes/           Team main scene

Rules we follow:

- Each member only edits files inside their own folder.
- Only one person edits the main scene at a time.
- All changes go to `main` through Pull Requests.

---

## Yunfan – Crop Farm

**Folder:** `Assets/Yunfan/`
**Root prefab:** `Assets/Yunfan/Integration/Yunfan_root.prefab`

### Gameplay Loop

Till soil → plant seeds → water and fertilize → harvest → sell at the market → buy more seeds or craft items.

### Features

- **Tools:** Hoe, Watering Can, Sickle, Hammer, Axe. You grab a tool and hit or point it at an object to use it.
- **Farming:** Till the ground with the hoe to make a soil plot, then plant one of 5 crops (Broccoli, Carrot, Cauliflower, Corn, Sunflower) from the seed bags.
- **Crop stats:** Soil has Moisture. Crops have Growth, Health and Nutrition. A crop wilts when its soil is dry and dies if it is neglected too long.
- **Watering:** The watering can shows its Water level as floating text. You refill it in the animated water canal.
- **Fertilizer:** Throw a fertilizer pellet at a crop to raise its Nutrition. The green marker above the crop shows that it has been fertilized.
- **Wild objects:** Boulders break into Stone when you hit them with the hammer. Trees give Wood when you use the axe on them. Weeds spread over time, and cutting them gives Fiber.
- **Apple Tree:** Water the tree so it grows apples, then pick them.
- **Sprinkler:** Build a sprinkler on a sprinkler pad with the hammer (costs 2 Stone + 2 Wood). It uses its water reserve to water nearby soil automatically.
- **Market (Trade Stall):** 13 recipes. You can sell crops, apples and wood, buy seeds, and turn Fiber into Fertilizer. Each button runs one recipe.
- **Resource Board:** Shows all of your seeds, crops and materials, plus your coins.
- **Pop-ups:** 16 hint messages. They appear the first time you grab a tool or walk close to an important object.

### Controls (XR Device Simulator)

- Grip: grab a tool or object
- Trigger: press a market button
- Throw: release the grip while moving your hand

### Third-Party Assets Used

- AssetHunts!, Gridness Studios, Pandazole Ultimate Pack
- Veresen – Basic Tools (tool models)
- Stylize Water Texture (water canal)
- Unity XR Interaction Toolkit Starter Assets

---

## <Teammate Name> – <Area Name>

**Folder:** `Assets/<Name>/`
**Root prefab:** `<path>`

### Features

- <feature>

---

## Contributors

- Yunfan Zhang – Crop Farm (`Assets/Yunfan/`)
- <Name> – <area>
