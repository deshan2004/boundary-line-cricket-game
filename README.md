# 3D Third-Person Adventure Game (Unity 6 / URP)

A professional third-person 3D adventure foundation built for **Unity 6 (6000.x)** with the **Universal Render Pipeline (URP)**.

---

## 🎮 Controls

| Action | Keyboard / Mouse | Gamepad |
|---|---|---|
| **Move** | `W`, `A`, `S`, `D` / Arrow Keys | Left Analog Stick |
| **Sprint** | `Left Shift` / `Right Shift` | Left Stick Click (`L3`) |
| **Jump** | `Space` | South Button (`A` / `Cross`) |
| **Orbit Camera** | Mouse Movement | Right Analog Stick |
| **Toggle Cursor** | `Escape` | - |
| **Quick Respawn** | `R` | - |

---

## 🏛️ Project Architecture & Systems

### 1. Player Movement & Physics (`PlayerController.cs`)
- **CharacterController-based Motion**: Uses Unity's `CharacterController` for crisp, responsive motion without physics-engine jitter or unwanted wall friction.
- **Camera-Relative Direction**: Automatically projects input vectors onto the horizontal plane of the camera forward/right vectors so movement always matches player intent.
- **Visual Smoothing**: Smooths model yaw rotation towards movement heading using `Mathf.SmoothDampAngle`.
- **Platforming Game Feel**:
  - **Coyote Time (`0.15s`)**: Allows jumping briefly after running off edges or stairs.
  - **Jump Buffering (`0.15s`)**: Queues jump commands pressed just before landing.
  - **Physics Formula**: Vertical impulse calculated via $v = \sqrt{2 \cdot g \cdot h}$ for exact jump height.
  - **Grounding Stick Force**: Applies negative stick force on slopes to prevent unwanted bouncing down inclines.

### 2. Modular Input System (`PlayerInputHandler.cs` & `IPlayerInput.cs`)
- **Decoupled Architecture**: `PlayerController` depends on the `IPlayerInput` interface, enabling easy swapping between input schemes, AI agents, or automated test harnesses.
- **Dual Support**: Seamlessly executes with Unity's new **Input System** package while offering zero-error fallback to the Legacy Input Manager.

### 3. Smooth Third-Person Orbit Camera (`ThirdPersonCameraController.cs`)
- **Pivot Follow Damping**: Dampens camera pivot tracking using `Vector3.SmoothDamp`.
- **Occlusion & Collision Handling**: Uses `Physics.SphereCast` to detect environmental geometry (pillars, cliffs, walls) between the pivot and camera, smoothly pushing the camera forward to avoid clipping inside objects and recovering cleanly when clear.
- **Pitch Clamping**: Enforces vertical look bounds ($-30^\circ$ to $+65^\circ$).

### 4. Procedural 3D Adventure Environment (`EnvironmentBuilder.cs`)
- **Central Courtyard**: Cobblestone ground with low stone boundaries.
- **Ancient Ruins & Multi-Tier Terraces**: Heights from $2.0\text{m}$ to $7.5\text{m}$ with staircases for platforming progression.
- **Stepping Stone Pillars**: Elevated jumping pillars and floating islands.
- **Colonnades & Arches**: Classic temple architecture for visual scale and camera collision testing.
- **Mystical Crystal Shrines**: Glowing crystal obelisks featuring URP Lit emission materials and localized point lights.

### 5. Adventure Atmosphere & Lighting (`DayNightLighting.cs`)
- **Directional Sunlight**: Warm golden lighting with soft shadows, custom shadow bias, and normal bias.
- **Trilight Ambient**: Realistic outdoor gradient (Sky, Horizon, Ground).
- **Atmospheric Distance Fog**: Exponential squared distance fog to create depth.

---

## 🚀 How to Open in Unity

1. Launch **Unity Hub**.
2. Click **Add** -> **Add project from disk**.
3. Select this folder (`/Users/deshansiriwardhana/Documents/game`).
4. Open with **Unity 6 (6000.0.x)**. Unity will import packages from `Packages/manifest.json`.
5. Open the main scene located at:
   `Assets/_Project/Scenes/MainAdventureScene.unity`
6. Press **Play** ▶️ to test movement, jumping, and camera controls!
