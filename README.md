# 🏏 Boundary Line Cricket Game — 3D International Cricket (Unity 6 URP)

A broadcast-style 3D Cricket game built in **Unity 6 (`6000.6.10f1` URP)** featuring realistic batting & bowling physics, 11v11 AI fielding, 3rd Umpire DRS reviews, dynamic Day/Night floodlights, and a sleek **Boundary Live** broadcast HUD.

---

## ✨ Key Features

- **3D International Cricket Stadium (`CricketStadiumBuilder`)**
  - Procedural 360° disc outfield with mowed grass stripes & normal maps
  - 30-yard inner circle, boundary ropes, LED sponsor hoardings, 22-yard clay pitch, and ICC-proportioned wooden stumps & Zing LED bails
  - Multi-tiered circular grandstands, Members' Pavilion, Sight Screens, Digital Scoreboard, Floodlight Towers, and GPU-instanced Crowd (`CrowdInstancer`)
- **Realistic Batting, Bowling & Ball Physics**
  - **Bowling (`CricketBowlingController`):** Fast seam & spin variations (`Standard`, `Out-Swing / Off-Break`, `In-Swing / Leg-Break`, `Yorker / Googly`), interactive pitch landing marker, and oscillating timing/power meter
  - **Batting (`CricketBattingController`):** Front-foot & back-foot footwork, smart swing-queue anticipation window, sweet-spot & edge physics (`Drive`, `Pull`, `Cut`, `Sweep`, `Loft`, `Helicopter`, `Defend`), and running between wickets (`R`)
  - **Ball Physics (`CricketBallPhysics`):** Magnus air-swing, post-bounce spin turn, grass drag, boundary 4/6 detection, and outfield auto-runs
- **Full Match Rules, 11v11 AI & 3rd Umpire DRS**
  - 2-Innings Quick Match & World Cup Tournament modes (`Sri Lanka`, `India`, `Australia`, `England`)
  - Custom Playing XI selection, interactive Coin Toss, Pro Shop upgrades, and full post-match scorecard
  - 9 AI fielders + Wicketkeeper + Bowler + 2 On-Field Umpires with animated signals & full-team wicket celebrations
  - Interactive **3rd Umpire DRS Review** (`DRSReviewManager`) with 3D Hawk-Eye ball-tracking trajectory
- **Broadcast Presentation**
  - Contextual `BroadcastCameraController`, `0.35x` slow-motion `ReplayManager`, procedural `AudioManager` + `CricketAudioSynthesizer`, and `CricketVFXManager`

---

## 🎮 Controls

### Batting
| Action | Input |
|---|---|
| Aim Shot Direction | `A` / `D` or `←` / `→` (`W` / `↑` to center) |
| Ground Shot (Drive / Pull / Cut) | `J` or `Left Click` |
| Lofted Shot (Sixes) | `K` or `Right Click` |
| Defend | `Space` |
| Sweep / Cut / Helicopter | `Q` / `E` / `H` |
| Front-Foot / Back-Foot | `F` / `B` |
| Run Between Wickets | `R` |

### Bowling
| Action | Input |
|---|---|
| Move Pitch Target | `W` `A` `S` `D` or `Arrow Keys` |
| Lock Speed & Release | `Space` |
| Delivery Variation | `1` – `4` or HUD buttons |

### Match & Camera
| Action | Input |
|---|---|
| Pause / Match Menu | `Esc` |
| Skip Replay | `Space` |

---

## 🛠️ Tech Stack & Requirements

- **Engine:** Unity `6000.6.10f1` (Unity 6)
- **Render Pipeline:** Universal Render Pipeline (URP) + ACES Tonemapping & Bloom
- **Input:** Unity Input System (`ENABLE_INPUT_SYSTEM`)
- **Language:** C# (`.NET Standard 2.1`)

---

## 🚀 Getting Started

1. Clone the repository:
   ```bash
   git clone https://github.com/deshan2004/boundary-line-cricket-game.git
   ```
2. Open the project folder in **Unity Hub** using **Unity `6000.6.10f1`**.
3. Open `Assets/_Project/Scenes/MainMenu.unity` (or `Assets/_Project/Scenes/CricketMatch.unity`) and press **Play**.

---

## 📚 Documentation

See [DOCUMENTATION.md](DOCUMENTATION.md) for the full architecture overview, script reference, physics parameters, and scene setup details.
