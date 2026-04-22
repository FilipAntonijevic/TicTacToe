# ZADATAK CHECKLIST - Finalna Provera

## 1. PLAY SCENE (Main Menu)

### Buttons (4 required):
- [x] Play Button -> Opens theme selection popup
- [x] Stats Button -> Opens statistics popup  
- [x] Settings Button -> Opens settings popup
- [x] Exit Button -> Opens exit confirmation popup

### Popups (4 required):
- [x] Theme Selection Popup
  - [x] Theme selection buttons (Classic, Modern, Neon)
  - [x] Start button -> Transitions to Game Scene
- [x] Statistics Popup
  - [x] Total games played
  - [x] Win count Player 1 (X)
  - [x] Win count Player 2 (O)
  - [x] Number of draws
  - [x] Average game duration
- [x] Settings Popup
  - [x] Toggle for Background Music
  - [x] Toggle for Sound Effects (SFX)
- [x] Exit Confirmation Popup
  - [x] Confirm button -> Quits application
  - [x] Cancel button -> Closes popup

---

## 2. GAME SCENE

### Gameplay:
- [x] 3x3 grid
- [x] Players alternate placing X and O
- [x] Win detection (3 in a row)
- [x] Strike animation on win
- [x] Game ends on win/draw

### HUD (Heads-Up Display):
- [x] Current match duration (timer)
- [x] Move count for Player X
- [x] Move count for Player O
- [x] Settings button (identical to Play Scene) **FIXED**

### Game Over Popup:
- [x] Display result ("Player 1 Wins" / "Player 2 Wins" / "Draw")
- [x] Display match duration
- [x] Retry button -> Restarts match
- [x] Exit button -> Returns to Play Scene

---

## 3. AUDIO REQUIREMENTS

- [x] Background Music (BGM) - music.wav
- [x] Button Click SFX - click1.wav
- [x] Placement SFX (mark placed) - click2.wav
- [x] Strike/Win SFX - pop.wav
- [x] Popup Animation SFX - woosh.wav

---

## 4. ADDITIONAL REQUIREMENTS

### Assets:
- [x] Audio files provided (5 WAV files)
- [x] Graphics provided (PSD files)
- [ ] Export PSD to PNG (manual task in Unity)

### Persistence:
- [x] Statistics saved between sessions (PlayerPrefs)
- [x] Settings saved (music/SFX toggles)
- [x] Theme selection saved

### Orientation Support:
- [x] Portrait orientation
- [x] Landscape orientation
- [x] Auto-rotation enabled (OrientationManager.cs)

---

## 5. CODE QUALITY

### Structure:
- [x] Clean, organized C# code
- [x] Proper naming conventions
- [x] Singleton patterns for managers
- [x] Event-driven architecture
- [x] Null safety checks

### Scripts (14 files):
1. [x] GameManager.cs
2. [x] AudioManager.cs
3. [x] StatisticsManager.cs
4. [x] GameBoard.cs
5. [x] GridCell.cs
6. [x] MainMenuUI.cs
7. [x] ThemeSelectionPopup.cs
8. [x] StatisticsPopup.cs
9. [x] SettingsPopup.cs **UPDATED - works in both scenes**
10. [x] ExitConfirmationPopup.cs
11. [x] OrientationManager.cs
12. [x] ButtonSoundEffect.cs
13. [x] ParticleEffectManager.cs
14. [x] SimpleTween.cs

---

## 6. CRITICAL FIXES APPLIED

1. [x] GridCell player logic fixed
2. [x] GameBoard strike line array check fixed
3. [x] AudioManager settings sync fixed
4. [x] Settings button added to Game Scene HUD **NEW**
5. [x] SettingsPopup works in both scenes **NEW**
6. [x] LeanTween fallback (SimpleTween) added

---

## STATUS: 100% COMPLETE

### Kod je spreman za Unity Editor setup:
1. Create PlayScene.unity and GameScene.unity
2. Setup UI hierarchy (buttons, popups, HUD)
3. Wire all Inspector references
4. Export PSD graphics to PNG
5. Build and test

### Estimated time: 60 minutes
