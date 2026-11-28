# 📖 Boundary Line Cricket Game — Technical & Gameplay Documentation

## 1. Project Structure

```text
Assets/_Project/
├── Scenes/
│   ├── MainMenu.unity          # Boundary Live Home, Match Setup, Select XI, Toss, Pro Shop
│   └── CricketMatch.unity      # 3D Stadium & Live Match Scene
├── Scripts/
│   ├── Core/
│   │   ├── EconomyManager.cs   # Coins, Bat Power & Timing Upgrades, persistence
│   │   └── MobileQualityManager.cs
│   ├── Cricket/
│   │   ├── BroadcastCameraController.cs  # Broadcast, Batter, Bowler, Boundary & Wicket cams
│   │   ├── CricketAnalytics.cs           # 3D Hawk-Eye trajectory & Wagon Wheel tracking
│   │   ├── CricketAudioSynthesizer.cs    # Procedural bat crack, crowd, stump shatter audio
│   │   ├── CricketBallPhysics.cs         # Magnus swing, bounce, spin, boundary & outfield runs
│   │   ├── CricketBattingController.cs   # Footwork, swing queue, sweet-spot & edge physics
│   │   ├── CricketBowlingController.cs   # Player/AI bowling, meter, release from RightHand
│   │   ├── CricketFielderAI.cs           # Predictive interception, diving stops, throws
│   │   ├── CricketLightingAndPostFX.cs   # Day/Night lighting, Skybox, URP Volume (ACES/Bloom)
│   │   ├── CricketMatchHUD.cs            # Scaled 1280x720 broadcast HUD, DRS, Pause, Scorecard
│   │   ├── CricketMatchManager.cs        # Match loop, delivery lifecycle, innings & wickets
│   │   ├── CricketPlayerModel.cs         # Articulated player rig wrapper & kit colors
│   │   ├── CricketSquadDatabase.cs       # International squads (SL, IND, AUS, ENG)
│   │   ├── CricketStadiumBuilder.cs      # Procedural URP stadium, pitch, stands, crowd
│   │   ├── CricketTeamManager.cs         # 11v11 fielding presets, umpires & celebrations
│   │   ├── CricketUmpireController.cs    # 3D Umpire arm signals (Out, Six, Four, Wide, DRS)
│   │   ├── CricketVFXManager.cs          # Pitch dust, boundary LED flash & celebration VFX
│   │   ├── CricketerAnimator.cs          # Procedural batting, bowling, running & celebration anims
│   │   ├── CricketerModelBuilder.cs      # Articulated 3D cricketer rigs & jersey back text
│   │   ├── DRSReviewManager.cs           # Interactive 3rd Umpire DRS review workflow
│   │   ├── MatchConfig.cs                # Match settings, World Cup state & active XI
│   │   ├── MatchManager.cs               # Over completion, 2nd innings transition & win checks
│   │   ├── ReplayManager.cs              # 5-sec snapshot buffer & 0.35x slow-motion replay
│   │   └── ScoreboardManager.cs          # Live score, overs, strike rotation & summaries
│   └── UI/
│       ├── CricketUITheme.cs             # 9-slice rounded dark cards, lime/amber pills, typography
│       ├── MainMenuUI.cs                 # Main Menu, Team/XI Setup, Toss & Pro Shop UI
│       └── SceneNavigation.cs
└── Editor/
    ├── CricketSceneCleaner.cs
    └── MixamoCricketSetup.cs
```

---

## 2. Core Gameplay Loop

1. **Pre-Match (`MainMenuUI` & `MatchConfig`):**
   - Choose **Quick Match** (2, 5, or 10 Overs) or **World Cup** tournament mode.
   - Select Teams (`Sri Lanka`, `India`, `Australia`, `England`), **Conditions** (`Day`, `Day Golden Hour`, `Night Floodlights`), **Difficulty** (`Rookie`, `Pro`, `Legend`), and customize your **Playing XI**.
   - Complete the interactive **Coin Toss** (Heads / Tails -> Bat or Bowl first).
2. **Delivery Lifecycle (`CricketMatchManager`):**
   - `StartMatchLoop()` resets `CricketBattingController` and positions the ball at the bowler's end.
   - `CricketBowlingController.StartDeliverySequence()` runs either **Player Aiming + Power Meter** or **AI Bowling** with animated run-up, crease jump, and release from the bowler's `RightHand`.
   - `CricketBallPhysics` simulates aerodynamic Magnus swing (`airSwingAcceleration`) before bounce, pitch restitution/skid based on length (`Yorker`, `Good`, `Bouncer`), and post-bounce spin turn (`spinTurnAmount`).
3. **Batting & Contact (`CricketBattingController`):**
   - Features a **0.24s Swing Queue / Anticipation Window** so slightly early inputs wait until the ball enters the hitting zone instead of whiffing.
   - Evaluates timing (`Ideal`, `Early`, `Late`, `MissedOrEdge`) aligned with the HUD **PERFECT** zone, plus lateral bat reach (`1.35m`).
4. **Fielding, Boundary & Scoring (`CricketFielderAI`, `CricketBallPhysics`, `ScoreboardManager`):**
   - `CricketBallPhysics` checks `boundaryRadius = 60.0f` in both `FixedUpdate()` and `Update()` so high-speed shots never tunnel past the boundary rope (`6` if aerial, `4` if bounced).
   - `CricketFielderAI` predicts ground & aerial intercepts, dives within `diveRange`, catches or throws back to the nearest exposed crease, and respects a boundary guard (`< 58.0f`) so boundary shots aren't pulled back.
   - Outfield hits stopped/fielded before the rope award automatic outfield runs (`2` for `>= 38m`, `1` for `>= 20m`), plus manual sprinting via `R`.
5. **Wickets, Celebrations & DRS (`DRSReviewManager`, `CricketUmpireController`, `ReplayManager`):**
   - **Bowled, Caught, Run Out, LBW:** Triggers `CricketTeamManager.TriggerTeamWicketCelebration()` (bowler leap & fist-pump + keeper/fielders celebrating), Umpire `Out` signal, crowd roar, `WICKET!` banner, and `0.35x` slow-motion `ReplayManager` playback.
   - **LBW Appeals:** Opens the interactive **DRS Review** prompt with 3D Hawk-Eye ball-tracking (`Pitching`, `Impact`, `Wickets`) and 3rd Umpire verdict.

---

## 3. UI & Rendering Architecture

- **Resolution-Independent UI (`CricketUITheme` & `CricketMatchHUD`):**
  - Scales cleanly to a `1280x720` virtual reference resolution via `GUI.matrix` so all cards, scorebugs, timing meters, and action pills fit any aspect ratio without clipping.
- **URP Lighting & Post-Processing (`CricketLightingAndPostFX`):**
  - Configures `Skybox/Procedural`, directional sunlight/moonlight, `ReflectionProbe`, 4x MSAA, and a URP `Volume` with `Bloom`, `Tonemapping` (ACES), `ColorAdjustments`, and `Vignette`.
