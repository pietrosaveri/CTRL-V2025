# Quick Start - Capacitor Feature

## What Was Created

### New Scripts:
1. **Capacitor.cs** (`Assets/Enemy/Capacitor.cs`)
   - Main bomb behavior
   - Countdown timer
   - Freeze/resume functionality
   - Explosion logic

2. **ExplosionEffect.cs** (`Assets/Enemy/ExplosionEffect.cs`)
   - Simple expanding/fading explosion visual

### Modified Scripts:
1. **ClipboardSystem.cs** 
   - Added freeze notifications when copying/cutting
   - Added resume notifications when pasting

---

## Minimal Setup (5 minutes)

### 1. Create Test Scene
- File → New Scene → 2D
- Save as `TestLevel-Capacitor.unity` in `Assets/Scenes`

### 2. Add Ground
- Hierarchy → Right-click → 2D Object → Sprite → Square
- Rename to "Ground"
- Scale: X=20, Y=1
- Add Component → Box Collider 2D
- Position at Y = -4

### 3. Add Player
- Drag your Player prefab from `Assets/Prefabs` into scene
- Position at X=-5, Y=0

### 4. Create Capacitor
- Hierarchy → Right-click → 2D Object → Sprite → Circle
- Rename to "Capacitor"
- Scale: X=0.5, Y=0.5
- Color: Red
- Position: X=3, Y=-3

### 5. Configure Capacitor Components
Add these components (click "Add Component" button):

a. **Box Collider 2D**
   - Is Trigger: UNCHECKED ☐

b. **Capacitor** (script)
   - Countdown Time: 5
   - Explosion Radius: 3
   - Activation Radius: 2
   - Player Layer: Default

c. **ClipboardCapabilities** (script)
   - Can Copy: CHECKED ✓
   - Can Cut: CHECKED ✓
   - Can Undo: CHECKED ✓

### 6. Set Layer
- Top of Inspector → Layer → Copyable

### 7. Test
Press Play and try:
- Walk close to Capacitor (it activates)
- CTRL + C to copy (freezes countdown)
- CTRL + V to paste (resumes countdown)

---

## How It Works

```
Player approaches Capacitor
    ↓
Countdown starts (5 seconds)
    ↓
Press CTRL+C ──→ Countdown FREEZES
    ↓
Press CTRL+V ──→ New Capacitor spawns with SAME remaining time
    ↓
Countdown continues
    ↓
BOOM! (kills player if in range)
```

---

## Testing Checklist

- [ ] Capacitor activates when player is close
- [ ] Countdown visible in Console (optional: add UI timer)
- [ ] CTRL+C copies and freezes
- [ ] CTRL+V pastes and resumes
- [ ] CTRL+X cuts, removes original, pastes elsewhere
- [ ] Explosion kills player if close enough
- [ ] Multiple capacitors can exist simultaneously

---

## Important Notes

⚠️ **Player must have tag "Player"**
⚠️ **Capacitor must be on layer "Copyable"**
⚠️ **Capacitor needs BOTH Box Collider 2D (for physics) AND Circle Collider 2D (for detection)**

---

## Optional Enhancements

### Add Particle Effects:
1. Select Capacitor
2. Right-click → Effects → Particle System
3. Name it "Sparks"
4. Drag "Sparks" to Capacitor script's "Sparks Effect" field

### Add Explosion Visual:
1. Create Circle sprite, add ExplosionEffect.cs script
2. Save as prefab in Assets/Prefabs
3. Drag prefab to Capacitor's "Explosion Prefab" field

### Add Sounds:
1. Import audio files (.wav, .mp3)
2. Drag to Capacitor's "Tick Sound" and "Explosion Sound" fields

---

## File Locations

```
Assets/
  Enemy/
    ├── Capacitor.cs          ← Main script
    └── ExplosionEffect.cs    ← Explosion visual
  
  ActionController/Scripts/
    └── ClipboardSystem.cs    ← Modified (freeze/resume logic)
  
  Scenes/
    └── TestLevel-Capacitor.unity  ← Your test scene
  
  Prefabs/
    ├── Capacitor.prefab      ← Save after setup
    └── ExplosionEffect.prefab ← Create this
```

---

## Troubleshooting Quick Fixes

| Problem | Solution |
|---------|----------|
| Capacitor doesn't activate | Check Player tag is "Player" |
| Can't copy Capacitor | Set Layer to "Copyable", add BoxCollider2D |
| Countdown doesn't freeze | Check Console for errors, verify ClipboardSystem.cs changes |
| Player doesn't die | Add PlayerDeathHandler component to Player |
| Nothing happens | Check all components are added correctly |

---

## Next Steps After Testing

1. ✓ Test basic functionality
2. Add visual polish (particles, sprites)
3. Add audio (ticking, explosion)
4. Create puzzles using the freeze mechanic
5. Add to actual game levels

**Good luck with your implementation!** 🚀
