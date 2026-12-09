# Dipl2 — XML-Moddable 2D Space Shooter (MonoGame / .NET)

A classic 2D vertical/arcade space shooter originally created as a university diploma thesis project and revived in **2026** with modern **.NET / MonoGame** cross-platform targets.

---

### ✨ Key Features
* **XML-Driven Data & Modding Architecture:** Ships, player vessels, weapons/bullets (including homing missiles), power-ups, levels/waves, sprite animations, sound effects, and music are loaded dynamically via dedicated XML parsers (`Dipl2_game.Core/Loader/`) rather than hardcoded.
* **Custom 2D Arcade Engine:**
  * Two-stage collision detection (`RectangleCollision` broad-phase + `PerPixelCollision` precision).
  * Enemy AI behaviors, wave/level progression, and multi-layer parallax space backgrounds.
  * Screen state management with Main Menu, Options, High Scores, Pause, Loading Screen, and Autosave support.

---

### 🧩 XML Modding & Extensibility
Originally engineered so new ships, weapons, power-ups, animations, and enemy waves could be added or rebalanced purely by editing or dropping XML files into `Dipl2_game.Core/Content/Data/`:
* `Content/Data/Ships/` & `PlayerShip/` — Hull stats, textures, shields, and exhaust emitters.
* `Content/Data/Bullets/` — Projectile speed, damage, homing behavior, and animations.
* `Content/Data/PowerUps/` — Pickup effects and spawn definitions.
* `Content/Data/Levels/` — Enemy waves, formations, and stage progression.
* `Content/Data/Animations/`, `Sounds/`, `Music/` — Sprite sheet frame counts, FPS, looping, and audio bindings.

*(Note: After the 2026 cross-platform port and MonoGame Content Pipeline updates, some platform targets bundle content through `Dipl2_game.mgcb`, so hot-swapping external XML files without rebuilding content may vary by platform.)*

---

### 🖥️ Platform Ports (2026 Revival)

| Project | Target Platform | Status |
| :--- | :--- | :--- |
| **`Dipl2_game.Core`** | Shared C# / MonoGame Engine & XML Loaders | ✅ Working |
| **`Dipl2_game.WindowsDX`** | Windows (DirectX) | ✅ Working |
| **`Dipl2_game.DesktopGL`** | Linux / macOS / Windows (OpenGL) | ✅ Working |
| **`Dipl2_game.Android`** | Android | ✅ Working |
| **`Dipl2_game.Browser`** | Web Browser (WebAssembly) | ✅ Working |
| **`Dipl2_game.iOS`** | iOS | 🚧 Stub / Incomplete |

---

### 🚀 Building & Running

**Prerequisites:** [.NET SDK](https://microsoft.com) (with MonoGame workloads/templates for mobile or browser targets).

```bash
# Run the cross-platform OpenGL desktop build (Linux / macOS / Windows)
dotnet run --project Dipl2_game.DesktopGL/Dipl2_game.DesktopGL.csproj

# Run the Windows DirectX build (Windows)
dotnet run --project Dipl2_game.WindowsDX/Dipl2_game.WindowsDX.csproj
```
