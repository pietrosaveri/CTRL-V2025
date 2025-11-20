# Capacitor - Component Diagram

## GameObject Structure in Unity Hierarchy

```
📁 Hierarchy
├── Main Camera
├── Ground (Sprite - Square)
│   └── Box Collider 2D
├── Player (Prefab)
│   ├── PlayerAbilities
│   ├── ClipboardSystem (or on Manager)
│   └── PlayerDeathHandler
└── Capacitor (Sprite - Circle) ⭐ THIS IS WHAT YOU CREATE
    ├── Components:
    │   ├── Transform
    │   ├── Sprite Renderer (Color: Red)
    │   ├── Box Collider 2D (Is Trigger: OFF)
    │   ├── Circle Collider 2D (Is Trigger: ON, Radius: 2)
    │   ├── Capacitor (Script) ⭐
    │   ├── ClipboardCapabilities (Script) ⭐
    │   └── Audio Source (auto-created)
    │
    └── 🎨 Sparks (Particle System) - Child object
        └── Particle System component
```

---

## Capacitor Script Inspector Settings

```
┌─────────────────────────────────────────┐
│ 🔧 Capacitor (Script)                   │
├─────────────────────────────────────────┤
│ ⏱️  COUNTDOWN SETTINGS                  │
│   Countdown Time:      5                │
│   Explosion Radius:    3                │
│   Player Layer:        [Default ▼]      │
│                                          │
│ 🎯 DETECTION SETTINGS                   │
│   Activation Radius:   2                │
│                                          │
│ 🎨 VISUAL EFFECTS                       │
│   Sparks Effect:       [Sparks]  ←drag  │
│   Explosion Prefab:    [None]    ←opt.  │
│                                          │
│ 🔊 AUDIO                                │
│   Tick Sound:          [None]    ←opt.  │
│   Explosion Sound:     [None]    ←opt.  │
└─────────────────────────────────────────┘
```

---

## ClipboardCapabilities Inspector Settings

```
┌─────────────────────────────────────────┐
│ 📋 Clipboard Capabilities (Script)      │
├─────────────────────────────────────────┤
│   ✅ Can Copy                           │
│   ✅ Can Cut                            │
│   ✅ Can Undo                           │
└─────────────────────────────────────────┘
```

---

## Layer and Tag Settings (Top of Inspector)

```
┌─────────────────────────────────────────┐
│ Capacitor                               │
│ ─────────────────────                   │
│ Tag:    [Untagged ▼]      ← Keep this   │
│ Layer:  [Copyable ▼]      ← IMPORTANT!  │
└─────────────────────────────────────────┘
```

---

## Colliders Configuration

### Box Collider 2D (Makes object solid)
```
┌─────────────────────────────────────────┐
│ Box Collider 2D                         │
├─────────────────────────────────────────┤
│   Material:        [None]               │
│   ☐ Is Trigger     ← UNCHECKED!         │
│   Size:            X: 1    Y: 1         │
│   Offset:          X: 0    Y: 0         │
└─────────────────────────────────────────┘
```

### Circle Collider 2D (Detects player approach)
```
┌─────────────────────────────────────────┐
│ Circle Collider 2D                      │
├─────────────────────────────────────────┤
│   Material:        [None]               │
│   ✅ Is Trigger    ← CHECKED!           │
│   Radius:          2                    │
│   Offset:          X: 0    Y: 0         │
└─────────────────────────────────────────┘
```

---

## Behavior Flow Diagram

```
┌────────────────────────────────────────────────────────┐
│                    CAPACITOR LIFECYCLE                  │
└────────────────────────────────────────────────────────┘

    START (Inactive)
         │
         │ Player enters
         │ Circle Collider 2D
         │ (radius: 2 units)
         ▼
    ┌─────────────┐
    │  ACTIVATED  │ ──→ Sparks start
    │ Timer: 5s   │ ──→ Countdown begins
    └─────────────┘
         │
         ├──→ CTRL+C pressed ──→ ┌──────────────┐
         │                        │   FROZEN     │
         │                        │ in clipboard │
         │                        └──────────────┘
         │                               │
         │                               │ CTRL+V pressed
         │                               ▼
         │                        ┌──────────────┐
         │                        │   RESUMED    │
         │                        │ Timer: 2.3s  │ (example)
         │                        └──────────────┘
         │                               │
         ▼                               ▼
    Timer reaches 0
         │
         ▼
    ┌─────────────┐
    │  EXPLOSION  │ ──→ Spawn visual effect
    │             │ ──→ Play sound
    │             │ ──→ Check radius (3 units)
    └─────────────┘
         │
         └──→ Player in range? ──→ Kill Player
         └──→ Destroy GameObject
```

---

## Clipboard Integration Flow

```
COPY (CTRL+C):
1. PlayerAbilities detects CTRL+C
2. Calls ClipboardSystem.Copy(capacitor)
3. ClipboardSystem stores reference
4. ClipboardSystem calls capacitor.OnCopiedToClipboard()
5. Capacitor freezes timer and pauses particles

CUT (CTRL+X):
1. PlayerAbilities detects CTRL+X
2. Calls ClipboardSystem.Cut(capacitor)
3. ClipboardSystem creates prototype copy
4. ClipboardSystem calls prototype.OnCopiedToClipboard()
5. Original capacitor is destroyed
6. Prototype stays frozen in clipboard

PASTE (CTRL+V):
1. PlayerAbilities detects CTRL+V
2. Calls ClipboardSystem.Paste()
3. ClipboardSystem instantiates new capacitor
4. ClipboardSystem calls newCapacitor.OnPastedFromClipboard()
5. New capacitor resumes from frozen time
```

---

## Testing Scenarios

### Scenario 1: Basic Activation
```
1. Player at X=-5
2. Capacitor at X=3
3. Move right ───→
4. At X=1, capacitor activates
5. Sparks appear
6. After 5s, BOOM!
```

### Scenario 2: Freeze and Resume
```
1. Activate capacitor
2. Wait 2 seconds (3s remaining)
3. CTRL+C to copy
4. Move to X=10
5. CTRL+V to paste
6. New capacitor has 3s remaining
7. Original still exists with frozen timer
```

### Scenario 3: Cut and Escape
```
1. Activate capacitor
2. Wait 1 second (4s remaining)
3. CTRL+X to cut
4. Original disappears
5. Move far away
6. CTRL+V to paste
7. New capacitor continues with 4s
8. Player is safe from explosion
```

---

## Common Issues & Visual Debugging

### ❌ Capacitor doesn't activate
**Check in Scene View (double-click Capacitor):**
- Green circle (gizmo) shows activation radius
- Is player inside the green circle?

### ❌ Can't copy capacitor
**Check in Inspector:**
- Layer = "Copyable"
- Has Box Collider 2D component
- ClipboardCapabilities: Can Copy = ✓

### ❌ Countdown doesn't freeze
**Check in Console while playing:**
- "Capacitor frozen at X seconds" message
- If missing, ClipboardSystem.cs changes not applied

---

## Pro Tips

💡 **Visual Countdown**: Add TextMeshPro above capacitor showing time remaining

💡 **Warning System**: Change spark color from yellow→orange→red as time decreases

💡 **Chain Reaction**: Place multiple capacitors close together for chain explosions

💡 **Puzzle Design**: Use frozen capacitors to solve timing-based puzzles

💡 **Sound Design**: Add faster ticking as countdown approaches zero

---

## File Checklist Before Testing

- [ ] `Assets/Enemy/Capacitor.cs` exists
- [ ] `Assets/Enemy/ExplosionEffect.cs` exists
- [ ] `Assets/ActionController/Scripts/ClipboardSystem.cs` modified
- [ ] Scene saved as `TestLevel-Capacitor.unity`
- [ ] Player prefab in scene with tag "Player"
- [ ] Capacitor has all 6 components listed above
- [ ] Capacitor layer set to "Copyable"

**When all checked, press Play!** ▶️
