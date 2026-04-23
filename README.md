# Tic-Tac-Toe

A mobile Tic-Tac-Toe game built in Unity 6 as an offline interview assignment. Local multiplayer for two players on a single device.

## Features

- 3x3 turn-based gameplay with win/draw detection
- Independent theme selection for X and O (3 × 3 = 9 combinations)
- Persistent statistics — total games, X/O wins, draws, average game duration
- Audio — background music + SFX for clicks, piece placement, and winning
- Responsive UI — works in both portrait and landscape orientation
- Win animation — animated strike line with particle burst

## Tech

- **Unity 6** / C#
- **TextMesh Pro** for all UI text
- **PlayerPrefs** for statistics and settings persistence
- UI built entirely in code via a custom `SceneSetup` editor tool (no manual scene wiring)

