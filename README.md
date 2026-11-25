# Velocity 3D - Mobile Car Racing Game (Unity 6 / URP)

A professional 3D mobile car racing project built for **Unity 6 (6000.x)** and the **Universal Render Pipeline (URP)**, optimized specifically for **Android mobile devices**.

---

## 📱 Mobile Architecture & Optimization Settings

### 1. Android Player Configuration (`ProjectSettings/PlayerSettings.asset`)
- **Orientation**: Locked to **Landscape** (`LandscapeLeft` & `LandscapeRight` auto-rotation allowed; Portrait orientations disabled).
- **Color Space**: **Linear** for realistic rendering and PBR lighting.
- **Target Frame Rate**: Locked to **60 FPS** (`Application.targetFrameRate = 60`).
- **Sleep Policy**: Screen dimming disabled during active gameplay (`Screen.sleepTimeout = SleepTimeout.NeverSleep`).
- **Graphics APIs**: **Vulkan** (Primary) with **OpenGLES3** fallback.
- **Architecture**: **ARM64** + **ARMv7** (`targetArchitectures: 3`).
- **Scripting Backend**: **IL2CPP** with incremental garbage collection enabled.
- **Minimum SDK**: **Android 8.0 (API Level 26)**; Target SDK: **Android 14 (API Level 34)**.

### 2. Mobile-Friendly Quality Settings (`ProjectSettings/QualitySettings.asset`)
- **Tiers**:
  - `Mobile Performance` (Budget Android devices)
  - `Mobile Balanced (Default)` (Mainstream Android devices)
  - `Mobile High` (Flagship Snapdragon / Dimensity devices)
- **Shadows**: Single main directional light, 2 cascades with distance clamped to 45 meters (preserves mobile vertex fill-rate while giving crisp shadows ahead on the track).
- **Anti-Aliasing**: Hardware MSAA 2x (efficiently resolved on mobile tile-based GPUs like Adreno & Mali).

### 3. Decoupled Mobile Racing Input (`MobileRacingInput.cs`)
- Implements `IRacingInput`:
  - `float Steering` ($-1.0$ to $+1.0$)
  - `float Throttle` ($0.0$ to $1.0$)
  - `float Brake` ($0.0$ to $1.0$)
  - `bool Handbrake` (Drift)
  - `bool Nitro` (Boost)
  - `bool Respawn` (Track reset)
- **Multi-Input Support**:
  - Touch Screen UI buttons & virtual steering
  - Device Tilt / Gyroscope accelerometer steering
  - Modern Gamepad analog triggers and sticks
  - Keyboard fallback for editor testing (`A/D` or Arrows for steering, `W` gas, `S` brake, `Space` handbrake, `Shift` nitro, `R` respawn)

---

## 📁 Project Directory Structure

```
Assets/
  _Project/
    Art/               # Textures, UI sprites, and decals
    Audio/             # Engine sounds, tire skids, crash FX, music
    Materials/         # URP Lit asphalt, curbs, vehicle paint, glass
    Models/            # 3D car chassis, wheels, track segments
    Prefabs/           # Vehicles, track barriers, checkpoints, HUD
    Scenes/
      MainMenu.unity   # Landscape vehicle showroom & race selection
      Racing.unity     # Race track with starting grid, asphalt & lighting
    Scripts/
      Core/            # MobileQualityManager, MobileLightingConfig
      Input/           # IRacingInput, MobileRacingInput
      UI/              # SceneNavigation
      Vehicle/         # (Ready for upcoming Vehicle Controller & Physics)
      Track/           # (Ready for upcoming Waypoints, Laps & Checkpoints)
    UI/                # UI Toolkit & Canvas prefabs
    Settings/
      Input/           # MobileRacingInputActions.inputactions
      URP/             # Universal Render Pipeline Mobile profiles
```

---

## 🚦 Scenes & Build Hierarchy

1. **`MainMenu`** (`Assets/_Project/Scenes/MainMenu.unity` - Index 0):
   - Landscape mobile viewport with vehicle showroom pedestal and lighting.
   - UI navigation to launch into the race.
2. **`Racing`** (`Assets/_Project/Scenes/Racing.unity` - Index 1):
   - Asphalt racetrack segment, starting grid, vehicle chassis placeholder with physics, chase camera, and mobile lighting.

---

## 🛠️ Next Steps

When ready, the following gameplay systems will be integrated:
1. **Vehicle Physics**: Custom arcade/sim-arcade car physics (WheelColliders / Raycast suspension, drift slip curves, engine torque, gear ratios).
2. **On-Screen Mobile HUD**: Touch pedal controls, mini-map, speedometer, and lap timer.
3. **Track & Waypoint System**: Checkpoint gating, wrong-way detection, and lap counter.
