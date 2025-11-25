# Capacitor Timer - Setup Guide

## What Was Added

### New Script:
- **`CapacitorTimer.cs`** - Displays countdown timer above each capacitor

### Modified:
- **`Capacitor.cs`** - Now automatically creates timer display on Awake

---

## How It Works

The timer **automatically creates itself** when a Capacitor is instantiated. No manual setup needed!

### Features:
- ✅ Shows seconds and milliseconds (e.g., "3.45s")
- ✅ Red color when active (counting down)
- ✅ Gray color when frozen (in clipboard)
- ✅ Hidden when capacitor is inactive and fresh
- ✅ Automatically positioned above the capacitor
- ✅ Survives copy/cut/paste operations

---

## Automatic Setup

When you create or paste a Capacitor, it will:
1. Create a child GameObject named "Timer"
2. Add TextMeshPro component
3. Add CapacitorTimer script
4. Position it 0.8 units above the capacitor
5. Start displaying immediately when activated

**No manual steps required!** 🎉

---

## Customization (Optional)

If you want to customize the timer appearance:

### In Unity Hierarchy:
1. Select your Capacitor object
2. Expand it to see the "Timer" child
3. Select "Timer"
4. In Inspector, find `Capacitor Timer (Script)` component

### Settings Available:
- **Active Color**: Color when counting down (default: Red)
- **Inactive Color**: Color when frozen (default: Gray)
- **Offset Y**: Distance above capacitor (default: 0.8)

### To Change Font or Size:
1. Select "Timer" child object
2. Find `Text Mesh Pro` component
3. Adjust:
   - **Font Asset**: Change font style
   - **Font Size**: Currently 3 (adjust as needed)
   - **Sorting Order**: Currently 10 (higher = renders on top)

---

## Timer Display Logic

### When Timer Shows:
- ✅ Capacitor is activated (countdown started)
- ✅ Capacitor is frozen (was cut/copied while active)
- ✅ Capacitor is pasted (resumes from frozen state)

### When Timer Hides:
- ❌ Capacitor is fresh and inactive (waiting for player)
- ❌ Capacitor has exploded

### Color States:
- 🔴 **Red**: Active countdown (ticking down)
- ⚪ **Gray**: Frozen (in clipboard or cut)

---

## Testing

### Test 1: Basic Activation
1. Create a Capacitor in your scene
2. Press Play
3. Move player close to capacitor
4. ✅ Timer appears showing "5.00s"
5. ✅ Counts down: "4.99s", "4.98s", etc.
6. ✅ Turns red while counting

### Test 2: Copy/Paste
1. Activate capacitor (timer shows)
2. Wait until "3.45s"
3. CTRL+C to copy
4. ✅ Original continues counting with red timer
5. CTRL+V to paste
6. ✅ New capacitor has no timer (fresh, waiting for player)
7. Approach new capacitor
8. ✅ Timer appears showing "5.00s" (independent countdown)

### Test 3: Cut/Paste
1. Activate capacitor (timer shows "5.00s")
2. Wait until "3.25s"
3. CTRL+X to cut
4. ✅ Original disappears
5. CTRL+V to paste
6. ✅ Timer appears showing "3.25s" in gray (frozen)
7. ✅ Countdown resumes: "3.24s", "3.23s" in red

---

## Format Details

The timer uses `F2` format for precision:
- `5.00s` = 5 seconds exactly
- `3.45s` = 3 seconds and 450 milliseconds
- `0.99s` = 990 milliseconds
- `0.01s` = 10 milliseconds

This gives you **centisecond precision** (hundredths of a second).

---

## Troubleshooting

### Timer not visible
- Check that TextMeshPro package is installed in Unity
- Select Timer child → verify TextMeshPro component exists
- Check Sorting Order (increase if behind other sprites)

### Timer in wrong position
- Select Capacitor → Timer (Script) → adjust "Offset Y"
- Default is 0.8 units above

### Want milliseconds only (no "s")
- Edit `CapacitorTimer.cs` line 43
- Change: `_text.text = remainingTime.ToString("F2") + "s";`
- To: `_text.text = remainingTime.ToString("F2");`

### Want more decimal places
- Change `"F2"` to `"F3"` for 3 decimals (e.g., "3.456s")
- Or `"F1"` for 1 decimal (e.g., "3.4s")

---

## Technical Notes

### Why TextMeshPro?
- Better rendering quality than legacy Text
- Supports rich formatting
- Better performance
- Standard in modern Unity projects

### Automatic Creation
The timer is created in `Awake()` to ensure:
- It exists before first frame
- It survives Instantiate() calls
- It works with copy/paste/cut operations

### Child Object Structure
```
Capacitor (GameObject)
├── Components: SpriteRenderer, Colliders, Capacitor script
├── Sparks (ParticleSystem) - Optional
└── Timer (GameObject) ← Auto-created
    ├── TextMeshPro component
    └── CapacitorTimer script
```

---

## All Done! ✅

Your capacitors now have automatic countdown timers showing seconds and milliseconds. Just press Play and activate a capacitor to see it in action!

**No Unity setup required - it's all automatic!** 🚀
