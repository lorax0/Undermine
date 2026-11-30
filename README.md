# Undermine

[![pipeline](https://gitlab.com/lorax0/undermine/badges/main/pipeline.svg)](https://gitlab.com/lorax0/undermine/-/pipelines)
[![Unity 6](https://img.shields.io/badge/Unity-6000.3-black?logo=unity)](https://unity.com/releases/editor/whats-new/6000.3.29)
[![license: MIT](https://img.shields.io/badge/license-MIT-blue.svg)](LICENSE)

Minesweeper set on a medieval siege field. Sappers undermined castle walls with tunnels and powder, so here
you dig up the field in front of a castle and try not to touch any of the powder kegs buried in it.

**[Play in the browser](https://lorax0.gitlab.io/undermine/)**

![Undermine gameplay](docs/gameplay.gif)

## Features

- three difficulty levels (Skirmish 9×9, Siege 16×16, Conquest 30×16) and a custom field up to 30×30
- the first dig is always safe and always opens an empty area
- "No guessing" mode: every field can be cleared by logic alone, checked by a solver while the board is generated.
  "Classic" mode keeps fully random boards
- chording: click a revealed number (or use the middle button) to dig all its neighbours once the banners match
- timer and best time per difficulty and mode, saved between sessions
- works with a mouse and on touch screens (hold a field to plant a banner)
- sound effects synthesized for the game (digging, banners, explosion, lute jingles), with a mute button
- keyboard shortcuts: `R` new field, `Esc` menu, `M` sound
- the whole board logic is plain C# without Unity dependencies, covered by EditMode tests
- UI built with UI Toolkit (UXML + USS)
- WebGL build published to GitLab Pages from CI

| Menu | Victory |
|------|---------|
| ![Menu](docs/menu.jpg) | ![Victory](docs/victory.jpg) |

## Controls

| Input | Action |
|-------|--------|
| Left click / tap | dig a field |
| Right click, or hold for a moment | plant or remove a banner |
| Left click on a number, or middle click | dig around the number when the banners around it match |
| `R` / `Esc` / `M` | new field / back to the menu / sound on or off |

## How it works

The game is split into three assemblies:

| Assembly | Folder | Contents |
|----------|--------|----------|
| `Undermine.Core` | `Assets/Scripts/Core` | `Board`, `Solver`, `Difficulty`, `TimeFormat`. No `UnityEngine` reference (`noEngineReferences`). |
| `Undermine.Game` | `Assets/Scripts/{Gameplay,Menu,Utilities}` | MonoBehaviours: board view, HUD, menu, scene loading, best times |
| `Undermine.Editor` | `Assets/Scripts/Editor` | command line builds and sprite import settings |

`Board` keeps the mines, the adjacent counts and the state of every cell in 2D arrays. Mines are placed on the
first dig, outside the clicked cell and its neighbours (or only outside the clicked cell when the board is too
full for that), so the first move never loses. Revealing an empty cell is a breadth-first flood fill with a
queue, so even a 200×200 board does not hit the stack limit. Every action returns the list of cells it
revealed, and the view only refreshes those.

In "No guessing" mode the board draws random layouts until `Solver` can clear one from the first dig without
guessing. The solver only uses deductions a player can make: a number whose hidden neighbours are all mines or all
safe, the difference between two numbers whose hidden neighbours overlap (one set inside the other), and, near the
end, the number of kegs left. On Conquest (30×16, 99 kegs) only a few percent of random boards pass, but a check
takes about 2 ms, so a board is found in tens of milliseconds. Generation stops after 1.5 s; very dense custom
fields may then fall back to a random board, and `Board.GuessFree` tells whether the guarantee holds.

`GameManager` creates a `Square` per cell, forwards clicks to the board and fits the camera to the board size.
`GameHud` and `MenuController` bind the UXML documents in `Assets/UI` to the game.

## Getting started

Requirements: Unity 6000.3.29f1 (Unity Hub), with Web Build Support for WebGL builds. The board tests also run
without Unity on the .NET SDK (10 or newer).

Open the `Undermine` folder in Unity Hub, then open `Assets/Scenes/MenuScene` and press Play.

Tests and builds from the command line:

```bash
UNITY=~/Unity/Hub/Editor/6000.3.29f1/Editor/Unity

$UNITY -batchmode -nographics -projectPath Undermine -runTests -testPlatform EditMode -testResults editmode.xml
$UNITY -batchmode -nographics -projectPath Undermine -runTests -testPlatform PlayMode -testResults playmode.xml

$UNITY -batchmode -nographics -quit -projectPath Undermine -executeMethod Undermine.EditorTools.BuildScript.BuildWebGL -buildPath Builds/WebGL
$UNITY -batchmode -nographics -quit -projectPath Undermine -executeMethod Undermine.EditorTools.BuildScript.BuildLinux
```

EditMode tests cover the board rules (first dig, flood fill, flags, chording, win and loss), the solver (it never
digs a mine, spots a 50/50, and every "No guessing" board can be solved), difficulty limits and time formatting.
PlayMode tests load the real scenes, start a game from the menu, plant a banner by holding a field and check the
HUD and the end screen.

`Undermine.Core` has no Unity references, so [`tests/`](tests) compiles it together with the EditMode tests as a
plain .NET project:

```bash
dotnet test tests
```

The GIF and screenshots above come from `Assets/Scripts/Capture`, a script that only compiles into builds made
with `-captureTool` and plays a scripted game while taking screenshots:

```bash
$UNITY -batchmode -nographics -quit -projectPath Undermine -executeMethod Undermine.EditorTools.BuildScript.BuildLinux -captureTool
Undermine/Builds/Linux/Undermine.x86_64 -screen-fullscreen 0 -screen-width 1280 -screen-height 720 -capture /tmp/undermine-capture
```

## CI

Unity Personal can't be activated on CI runners, so [`.gitlab-ci.yml`](.gitlab-ci.yml) doesn't start the editor.
Every push runs the board tests with `dotnet test` and shows them in the merge request test report. The WebGL build
is made locally and uploaded to the project's Package Registry:

```bash
scripts/publish-webgl.sh
```

On `main` the `pages` job downloads the package for `WEBGL_VERSION` and deploys it to GitLab Pages.

## Project structure

```
├── .gitlab-ci.yml
├── docs/                      GIF and screenshots for this README
├── scripts/                   publish-webgl.sh
├── tests/                     .NET project running the board tests outside Unity
└── Undermine/                 Unity project
    └── Assets/
        ├── Art/               sprites, icons, UI textures, fonts (with their licenses)
        ├── Audio/             sound effects
        ├── Prefabs/           Square, explosion effect, audio player
        ├── Scenes/            MenuScene, GameScene
        ├── Scripts/
        │   ├── Core/          board logic, no Unity dependencies
        │   ├── Gameplay/      GameManager, Square, GameHud
        │   ├── Menu/          MenuController
        │   ├── Utilities/     settings, scene loading, best times
        │   ├── Editor/        build script, sprite import rules
        │   └── Capture/       scripted run for screenshots and the GIF
        ├── Tests/             EditMode and PlayMode tests
        ├── UI/                UXML, USS, panel settings
        └── WebGLTemplates/    full-window page with a loading bar
```

## Credits

Artwork and sounds were made for this project. Fonts: [Cinzel](https://github.com/NDISCOVER/Cinzel) by The Cinzel Project
Authors and [MedievalSharp](https://github.com/google/fonts/tree/main/ofl/medievalsharp) by wmk69, both under the
SIL Open Font License (`Undermine/Assets/Art/Fonts`).
