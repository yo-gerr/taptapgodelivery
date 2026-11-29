# TapTapGo Delivery Rider

![TapTapGo Delivery Rider title artwork](site/assets/home.png)

TapTapGo Delivery Rider is a 2D tap-timing delivery game built with Unity 6. The motorcycle moves automatically through winding routes, and the player taps or clicks to steer, jump hazards, and reach the delivery destination.

**[▶ Play in your browser](https://rogercabaylo.web.app/project/taptapgodelivery.html)** — no install needed. Desktop: click. Mobile: tap. Audio starts on the first interaction.

The project includes ten Unity gameplay levels and a static WebGL wrapper with a responsive game information page and browser-hosted play page.

## Play

**[▶ Play TapTapGo Delivery Rider in your browser](https://rogercabaylo.web.app/project/taptapgodelivery.html)**

The live build is hosted on Firebase Hosting as part of my portfolio. This repository contains the Unity project source and the static wrapper; the WebGL build itself is generated locally and is not committed.

### Run the site locally

Build the project into `site/Build` (see [Build From Unity](#build-from-unity)), then serve the [`site`](site) directory over HTTP or HTTPS and open:

- [`site/index.html`](site/index.html) for the game overview and controls
- [`site/play.html`](site/play.html) to load the Unity WebGL build directly

Do not open the pages with `file://`. Unity WebGL requires a local or hosted HTTP server.

Example using Node.js:

```powershell
npx serve site
```

The browser wrapper expects these Unity build files:

```text
site/Build/webbuild.loader.js
site/Build/webbuild.data.unityweb
site/Build/webbuild.framework.js.unityweb
site/Build/webbuild.wasm.unityweb
```

## Gameplay

The rider travels forward continuously. Tap or click anywhere to steer toward the upcoming route:

- Direction zones use the `Left`, `Right`, `Up`, and `Down` trigger tags.
- Taps work anywhere: before the first arrow they steer toward the nearest arrow to spawn, afterwards toward the last-entered arrow.
- Entering a `Jump` zone arms a jump; the next tap performs it.
- Entering a `GameOver` trigger causes a crash and opens the retry screen.
- Reaching a `Finish` trigger completes the delivery and unlocks the next level.

### Controls

| Platform | Input |
| --- | --- |
| Desktop | Left mouse click |
| Mobile/WebGL | Screen tap |
| Audio | Click or tap once to satisfy browser autoplay policy |
| Mute | `MUTE` button on the play page (persisted per browser) |
| Restart | `RESTART LEVEL` button reloads the current level in place |
| Reboot | `RELOAD GAME` button restarts the whole WebGL instance |

The browser wrapper also provides fullscreen support. The game canvas is designed around a 960x600 layout and scales responsively in the page.

## Features

- Ten playable delivery routes
- Tap-to-ready intro card with 3-2-1-GO countdown on every level
- Free tap-to-turn steering toward the upcoming arrow
- Timed jumps over holes and manholes
- Crash, retry, delivery, and next-level flows
- Upright victory celebration (camera and rider ease level at the finish)
- Locked and unlocked level selection
- Local browser progression through Unity `PlayerPrefs`
- Full-map soil scenery on every level
- Animated motorcycle, roads, backgrounds, and delivery effects
- Sound effects for taps, jumps, crashes, and deliveries
- Rebalanced volumes with looping music and engine beds
- Global mute control, persisted per browser
- Smooth camera follow
- Alternating camera rotation on Levels 2, 6, 7, and 10
- Looping demo video through Unity `VideoPlayer`
- Unity WebGL/WebAssembly export
- Responsive neo-brutalist HTML/CSS game wrapper
- Live site HUD: level dots, current-level chip, and crash counters wired to the game
- In-page restart and full engine reboot controls

## Project Architecture

### Unity scenes

The build order is defined in [`ProjectSettings/EditorBuildSettings.asset`](ProjectSettings/EditorBuildSettings.asset):

1. `LoadingScreen`
2. `HomeScreen`
3. `SelectLevel`
4. `DemoVideo`
5. `Level 1` through `Level 10`
6. `TryAgain`
7. `WinInterface`

Gameplay art, audio, scenes, prefabs, materials, and UI assets live under [`Assets`](Assets).

### Main scripts

- [`TapBehaviour.cs`](Assets/Script/TapBehaviour.cs) controls automatic movement, mouse/touch input, free tap-to-turn steering, jump state, crash handling, delivery completion, the upright victory sequence, level restart, HUD event reporting, audio, and progression writes.
- [`LevelIntro.cs`](Assets/Script/LevelIntro.cs) builds the per-level tap-to-ready intro card and countdown UI at runtime.
- [`WebAudio.cs`](Assets/Script/WebAudio.cs) and [`WebAudioHook.cs`](Assets/Script/WebAudioHook.cs) provide the persisted global mute switch callable from the website.
- [`TapTapGoHud.jslib`](Assets/Plugins/WebGL/TapTapGoHud.jslib) bridges Unity gameplay events (level, crash, win, mute) to the browser HUD.
- [`LevelSelectionManager.cs`](Assets/Script/LevelSelectionManager.cs) configures level buttons, locked/unlocked sprites, and scene loading.
- [`WinTryAgain.cs`](Assets/Script/WinTryAgain.cs) handles retry, next-level, and level-selection actions.
- [`HomeScreenManager.cs`](Assets/Script/HomeScreenManager.cs) handles home navigation, demo navigation, tap sounds, and WebGL exit behavior.
- [`BackButton.cs`](Assets/Script/BackButton.cs) provides shared back navigation.
- [`CameraFollowPlayer.cs`](Assets/Script/CameraFollowPlayer.cs) follows the rider with frame-rate independent damping, rotates the camera on selected levels, and eases back level for victory moments.
- [`Demo.cs`](Assets/Script/Demo.cs) configures looping demo playback and uses a URL in WebGL builds.
- [`LevelBgAnimation.cs`](Assets/Script/LevelBgAnimation.cs), [`LoadingBgRoad.cs`](Assets/Script/LoadingBgRoad.cs), and [`MotorMoving.cs`](Assets/Script/MotorMoving.cs) provide animated presentation elements.

### Scene flow

```text
LoadingScreen
    -> HomeScreen
        -> SelectLevel
            -> Level 1 ... Level 10
                -> WinInterface -> next level or SelectLevel
                -> TryAgain -> last played level
        -> DemoVideo
```

## Progression

Progress is stored locally with Unity `PlayerPrefs`:

- `Level1Unlocked` through `Level10Unlocked` control level availability.
- Level 1 is unlocked by default.
- Completing a level unlocks the next level.
- `LastLevel` stores the most recently played level for retry behavior.

This is browser/device-local storage. There is no account system, cloud save, multiplayer service, leaderboard, or backend persistence.

## Technology

- Unity `6000.6.0f1`
- C# `MonoBehaviour` scripts
- Unity 2D, sprites, tilemaps, SpriteShape, animation, and uGUI
- Unity `VideoPlayer`
- Unity Timeline and Visual Scripting packages
- WebGL/WebAssembly
- Static HTML, CSS, and JavaScript wrapper

Package configuration is in [`Packages/manifest.json`](Packages/manifest.json). Product metadata identifies the project as `TapTapGoDeliveryRider` from `Progcrammers` in [`ProjectSettings/ProjectSettings.asset`](ProjectSettings/ProjectSettings.asset).

## Build From Unity

1. Install Unity `6000.6.0f1`.
2. Open the project root in Unity Hub or the Unity Editor.
3. Open [`Assets/Scenes/GameInterface/LoadingScreen.unity`](Assets/Scenes/GameInterface/LoadingScreen.unity).
4. Confirm the scenes in [`ProjectSettings/EditorBuildSettings.asset`](ProjectSettings/EditorBuildSettings.asset) are enabled.
5. Select the Web platform (Build Profiles) in `6000.6.0f1`.
6. Build into the [`site/Build`](site/Build) directory, preserving the filenames expected by [`site/play.html`](site/play.html).
7. Serve the `site` directory over HTTP or HTTPS.

Current WebGL settings include the Default template, 64 MB initial memory, disabled threads, and data caching. The build uses Brotli with decompression fallback enabled, so it runs on static hosts that do not send `Content-Encoding` headers; enabling server-side compression still reduces the initial download.

## Browser Wrapper

The browser-facing site is separate from the Unity gameplay code:

- [`site/index.html`](site/index.html) presents the game, rules, controls, live level grid, and demo dialog.
- [`site/play.html`](site/play.html) hosts the Unity canvas, loading status, fullscreen/audio/mute controls, restart and reboot controls, live level dots, session crash counter, and troubleshooting information.
- [`site/styles.css`](site/styles.css) defines the responsive neo-brutalist visual system, light/dark themes, HUD panels, level tiles, and cabinet layout.
- [`site/site.js`](site/site.js) handles theme persistence, the demo dialog (which always stops and rewinds the video on close), the practice tap pad, and shared page behavior.
- [`site/assets`](site/assets) contains web-ready sprites, the VT323 font, the title artwork, the demo video, and the generated web icons.

The wrapper's level tiles and progress dots mirror real Unity unlock state through a `localStorage` mirror fed by game events. Unity remains the source of truth for real level unlock state. The wrapper restart button reloads the current level through a Unity `SendMessage` hook, and the reboot button tears down and restarts the whole WebGL instance.

## Visual Assets

Gameplay assets can be found in these folders:

- [Motorcycle sprites](Assets/GamePlay/Motorcycle)
- [Road and level backgrounds](Assets/GamePlay/Road)
- [Directional arrows](Assets/GamePlay/Directions)
- [Hole and manhole hazards](Assets/GamePlay/HOLE-MANHOLE)
- [Delivery warehouse and house](Assets/GamePlay/WAREHOUSE%26HOUSE)
- [Level-selection buttons](Assets/Buttons/Gamelevelbuttons)
- [Win and retry UI](Assets/Buttons)
- [Audio clips](Assets/Resources)

Useful visual references:

![Delivery motorcycle](site/assets/bike.png)

![Turn arrow](site/assets/arrow-left.png)

![Delivery destination](site/assets/house.png)

The full demo video is available at [`site/StreamingAssets/demo-ttd.mp4`](site/StreamingAssets/demo-ttd.mp4). GitHub README rendering is more reliable with a poster image or screenshot, so the title artwork above is used as the primary preview.

## Known Limitations

- Progress is local to the browser/device and is not synchronized to an account.
- There is no networking, multiplayer, leaderboard, or backend service.
- Browser audio requires an initial user interaction.
- WebGL applications cannot reliably quit the browser; exit controls are hidden in WebGL builds.
- Demo playback depends on browser-compatible MP4 support and correct HTTP hosting.
- No automated gameplay test suite is included.
- The Brotli build uses decompression fallback, so no server headers are required; hosts that compress on the fly still cut transfer size.

## Credits and License

Project identity: **Progcrammers** — a student team.

The root [`LICENSE`](LICENSE) is the standard MIT text and applies to the source code only. Everything else is described below and in [`CREDITS.md`](CREDITS.md), which takes precedence for those assets.

- **Code** (C# gameplay scripts, WebGL bridge, site wrapper): MIT — see [LICENSE](LICENSE)
- **Art, sprites, tilemaps, scenes, prefabs**: original work by the Progcrammers team; all rights reserved, not covered by MIT
- **Sound effects and music**: royalty-free clips sourced online; not covered by MIT
- **Fonts**: VT323 and Liberation Sans (SIL OFL 1.1); TextMesh Pro (Unity Companion License)
- **Award artwork**: issued by PLV and Let's Roll: GameCon 2025

See [CREDITS.md](CREDITS.md) for full provenance and reuse guidance.
