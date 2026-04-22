# Tic-Tac-Toe Unity Project

A mobile Tic-Tac-Toe game built in Unity for local multiplayer (two players on a single device). Supports both Portrait and Landscape orientations.

## Project Overview

This is a homework assignment project featuring:
- Local multiplayer gameplay
- Dual orientation support (Portrait & Landscape)
- Statistics tracking with persistence
- Audio system (BGM, SFX)
- Theme selection
- Polished UI/UX with animations

## Features

### Play Scene (Main Menu)
- **Play Button**: Opens theme selection popup, then starts game
- **Stats Button**: View game statistics (total games, wins, draws, avg duration)
- **Settings Button**: Toggle background music and sound effects
- **Exit Button**: Confirmation popup to quit the game

### Game Scene
- **3x3 Grid Gameplay**: Turn-based X and O placement
- **Win Detection**: Automatic detection with strike animation
- **HUD Display**: Match duration, move count, settings button
- **Game Over Popup**: Shows result and match statistics

### Audio
- Background Music (BGM)
- Button Click SFX
- Placement SFX
- Strike/Win SFX
- Popup Animation SFX

### Statistics (Persistent)
- Total games played
- Player 1 (X) win count
- Player 2 (O) win count
- Number of draws
- Average game duration

## Project Structure

```
Assets/
├── Scenes/
│   ├── PlayScene.unity      # Main menu
│   └── GameScene.unity       # Gameplay
├── Scripts/
│   ├── GameManager.cs        # Core game logic
│   ├── AudioManager.cs       # Audio system
│   ├── StatisticsManager.cs  # Stats persistence
│   ├── GameBoard.cs          # Board controller
│   ├── GridCell.cs           # Individual cell logic
│   ├── MainMenuUI.cs         # Main menu controller
│   ├── ThemeSelectionPopup.cs
│   ├── StatisticsPopup.cs
│   ├── SettingsPopup.cs
│   ├── ExitConfirmationPopup.cs
│   ├── OrientationManager.cs # Screen orientation
│   ├── ButtonSoundEffect.cs  # Button audio helper
│   ├── ParticleEffectManager.cs # VFX system
│   └── SimpleTween.cs        # Animation fallback
├── Prefabs/
│   ├── GridCell.prefab
│   ├── StrikeLine.prefab
│   └── Particle.prefab
├── Audio/
│   ├── music.wav
│   ├── click1.wav
│   ├── click2.wav
│   ├── pop.wav
│   └── woosh.wav
├── Sprites/
│   ├── X_Icon.png
│   ├── O_Icon.png
│   ├── Button_Normal.png
│   ├── Button_Pressed.png
│   ├── Popup_Background.png
│   └── particle1-4.png
└── Resources/
    └── (Optional runtime assets)
```

## Setup Instructions

### Prerequisites
- Unity 2021.3 LTS or newer
- TextMeshPro package (imported automatically)
- LeanTween (optional, for animations - fallback available)

### Opening the Project

1. **Optional: Install LeanTween**
   ```
   Window > Package Manager > + > Add package from git URL
   https://github.com/dentedpixel/LeanTween.git
   ```

2. **Setup Scenes**
   - Create `PlayScene.unity` in `Assets/Scenes/`
   - Create `GameScene.unity` in `Assets/Scenes/`
   - Add both to Build Settings

3. **Import Graphics**
   - Export PSD files to PNG
   - Place in `Assets/Sprites/`

### Scene Setup

#### PlayScene Setup:
1. Create Canvas (UI > Canvas)
2. Add `MainMenuUI` script to Canvas
3. Create UI structure (buttons and popups)
4. Create GameManager GameObject with all manager scripts

#### GameScene Setup:
1. Create Canvas with Grid Layout Group
2. Create `GridCell` prefab
3. Add HUD elements
4. Add Game Over Popup
5. Wire up all references

### Build Settings

1. **Player Settings**
   - Set orientation to "Auto Rotation"
   - Enable: Portrait, Landscape Left, Landscape Right
   - Set Bundle Identifier

2. **Quality Settings**
   - Enable VSync for smooth animations

## Evaluation Criteria

1. **Functionality & Playability** (Highest Priority)
   - Core game loop works perfectly
   - Win detection and draw conditions
   - Turn-based gameplay
   - All buttons functional

2. **Code Quality & Readability**
   - Clean, organized C# code
   - Clear naming conventions
   - Comments where necessary
   - Singleton patterns for managers
   - Event-driven architecture

3. **Look & Feel**
   - Polished UI with animations
   - Audio feedback
   - Particle effects
   - Responsive to both orientations
   - Theme system

## Running the Game

### In Unity Editor:
1. Open `PlayScene`
2. Press Play button
3. Navigate through menus and play

### Building for Android:
```
File > Build Settings
Platform > Android > Switch Platform
Build
```

### Building for iOS:
```
File > Build Settings
Platform > iOS > Switch Platform
Build
```

## Implementation Notes

### Key Features Implemented:

**Persistence System**
- PlayerPrefs for statistics storage
- Settings persistence (music/SFX toggles)
- Theme selection saved between sessions

**Audio System**
- Centralized AudioManager
- Toggle controls for music and SFX
- Multiple sound effects for different actions

**Game Logic**
- Win detection (rows, columns, diagonals)
- Draw detection
- Move validation
- Timer and move counter

**UI/UX Polish**
- LeanTween animations (with SimpleTween fallback)
- Popup system with scale animations
- Strike line animation on win
- Cell highlight on win
- Particle effects (background floating particles)

**Orientation Support**
- OrientationManager script
- UI anchors set for responsive design
- Auto-rotation enabled

### Missing Assets to Add:
- Export X and O icons from PSD files
- Export button sprites
- Export popup background
- Create strike line sprite/UI element

## Troubleshooting

**Audio not playing?**
- Ensure audio files are in `Assets/Audio/`
- Check AudioManager script is on GameObject
- Verify audio is enabled in settings

**LeanTween errors?**
- Install LeanTween package OR
- SimpleTween fallback is implemented

**Scene not loading?**
- Add both scenes to Build Settings
- Check scene names match exactly

## License

This is a homework assignment project.

## Author

Created as part of Software Engineering course assignment.
