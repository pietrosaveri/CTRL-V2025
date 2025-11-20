# Capacitor Feature - Unity Setup Guide

This guide will walk you through setting up the Capacitor feature in Unity step-by-step.

## Files Created/Modified

### New Files:
- `Assets/Enemy/Capacitor.cs` - Main Capacitor script

### Modified Files:
- `Assets/ActionController/Scripts/ClipboardSystem.cs` - Added freeze/unfreeze integration

---

## Part 1: Create the Test Scene

1. **Open Unity** and load the CTRL-V2025Source project

2. **Create a new scene:**
   - Go to `File` → `New Scene`
   - Choose `2D` template
   - Save it as `TestLevel-Capacitor.unity` in the `Assets/Scenes` folder

3. **Set up the basic level:**
   - In the Hierarchy, you should have a `Main Camera`
   - Create a ground platform:
     - Right-click in Hierarchy → `2D Object` → `Sprite` → `Square`
     - Rename it to "Ground"
     - In Inspector, scale it: X = 20, Y = 1
     - Position: X = 0, Y = -4, Z = 0
     - Add a `Box Collider 2D` component (Add Component → Physics 2D → Box Collider 2D)
     - Change the sprite color to green or brown (click on the Color field in Sprite Renderer)

4. **Add the Player:**
   - Look in `Assets/Prefabs` folder for your Player prefab
   - Drag it into the Hierarchy
   - Position it above the ground: X = -5, Y = 0, Z = 0

---

## Part 2: Create the Capacitor GameObject

1. **Create the Capacitor object:**
   - Right-click in Hierarchy → `2D Object` → `Sprite` → `Circle`
   - Rename it to "Capacitor"
   - Position: X = 3, Y = -3, Z = 0
   - Scale: X = 0.5, Y = 0.5, Z = 1
   - Change color to red (Sprite Renderer → Color)

2. **Add required components:**
   
   a. **Add Box Collider 2D:**
      - Click "Add Component" in Inspector
      - Search for "Box Collider 2D"
      - Make sure "Is Trigger" is UNCHECKED (this makes it solid)
   
   b. **Add Circle Collider 2D** (for player detection):
      - Already added by the script's RequireComponent attribute
      - This will be the trigger zone for activation
   
   c. **Add Capacitor Script:**
      - Click "Add Component"
      - Search for "Capacitor"
      - Select it (should be under Enemy namespace)
   
   d. **Add ClipboardCapabilities Script:**
      - Click "Add Component"
      - Search for "ClipboardCapabilities"
      - Select it
      - In the Inspector, make sure:
        - ✓ Can Copy = checked
        - ✓ Can Cut = checked
        - ✓ Can Undo = checked

3. **Configure the Capacitor settings in Inspector:**
   
   Under the `Capacitor` component:
   - **Countdown Time**: 5 (seconds before explosion)
   - **Explosion Radius**: 3 (how far the explosion reaches)
   - **Player Layer**: Click the dropdown → select "Default" or the layer your player is on
   - **Activation Radius**: 2 (how close player needs to be to activate)
   
   The following fields can be left empty for now (we'll add them later):
   - Sparks Effect: (leave empty or we'll create one)
   - Explosion Prefab: (leave empty)
   - Tick Sound: (leave empty)
   - Explosion Sound: (leave empty)

4. **Set the Layer:**
   - At the top of the Inspector, find the "Layer" dropdown
   - Select "Copyable" (this makes it detectable by CTRL-C/X)

---

## Part 3: Create Visual Effects (Optional but Recommended)

### A. Create Spark Particles:

1. **Add Particle System:**
   - Select the Capacitor GameObject
   - Right-click on it → `Effects` → `Particle System`
   - Rename the new child object to "Sparks"

2. **Configure the Particle System:**
   - Select "Sparks" in Hierarchy
   - In Inspector, under `Particle System` component:
     - **Duration**: 5
     - **Looping**: ✓ checked
     - **Start Lifetime**: 0.3
     - **Start Speed**: 2
     - **Start Size**: 0.1
     - **Start Color**: Yellow/Orange
     - **Max Particles**: 50
   
   - Expand `Emission`:
     - **Rate over Time**: 20
   
   - Enable `Shape` (check the box):
     - **Shape**: Circle
     - **Radius**: 0.3
   
   - Enable `Color over Lifetime`:
     - Create a gradient from yellow to transparent

3. **Reference in Capacitor:**
   - Select the main "Capacitor" GameObject
   - In the Capacitor script component
   - Drag the "Sparks" child object into the "Sparks Effect" field

### B. Create Simple Explosion Effect:

1. **Create explosion prefab:**
   - In Hierarchy, create: `2D Object` → `Sprite` → `Circle`
   - Rename it to "ExplosionEffect"
   - Set color to orange/red
   - Add a simple script to destroy it (or we can skip this for now)
   - Drag it from Hierarchy to `Assets/Prefabs` folder to make it a prefab
   - Delete it from the Hierarchy

2. **Reference in Capacitor:**
   - Select "Capacitor" in Hierarchy
   - Drag the ExplosionEffect prefab into "Explosion Prefab" field

---

## Part 4: Test the Feature

1. **Save the scene** (Ctrl+S / Cmd+S)

2. **Make sure you have all required components in the scene:**
   - ClipboardSystem (should be on a manager GameObject or find it in your existing setup)
   - RamSystem (should be referenced by ClipboardSystem)
   - DetectSettings (ScriptableObject asset)

3. **Press Play:**
   
   **Test 1 - Activation:**
   - Move your player close to the Capacitor (within 2 units)
   - You should see sparks start (if you added particles)
   - Check the Console for "Capacitor activated!" message
   - After 5 seconds, it should explode

   **Test 2 - Copy and Paste:**
   - Restart (press Play again)
   - Move close to activate the Capacitor
   - Immediately hold CTRL and press C to copy it
   - Check Console for "Capacitor frozen at X seconds remaining"
   - Move away and hold CTRL and press V to paste
   - The pasted Capacitor should continue from where it was frozen

   **Test 3 - Cut and Paste:**
   - Restart
   - Activate the Capacitor
   - Hold CTRL + X to cut it (should disappear)
   - Move somewhere else and CTRL + V to paste
   - Should continue countdown from frozen point

---

## Part 5: Create a Prefab (Recommended)

1. **Once everything works:**
   - Select the Capacitor in Hierarchy
   - Drag it into the `Assets/Prefabs` folder
   - This creates a reusable prefab

2. **Now you can add multiple capacitors:**
   - Just drag the prefab from Prefabs folder into your scene
   - Each one works independently

---

## Troubleshooting

### Player doesn't activate the Capacitor:
- Check that the Player has the tag "Player" (select Player → top of Inspector → Tag dropdown)
- Check that the Circle Collider 2D on Capacitor has "Is Trigger" checked
- Verify the Activation Radius is large enough

### Capacitor can't be copied:
- Verify the Capacitor has the Layer set to "Copyable"
- Check ClipboardCapabilities component has "Can Copy" checked
- Make sure you have a BoxCollider2D component (not just CircleCollider2D)

### Explosion doesn't kill player:
- Check that Player has the PlayerDeathHandler component
- Verify the Player Layer is selected in the Capacitor's "Player Layer" field
- Check that Explosion Radius is large enough

### Copy/Paste doesn't freeze/resume:
- Check the Console for debug messages
- The modifications to ClipboardSystem.cs should be in place
- Make sure the Capacitor.cs script compiled without errors

---

## Next Steps

1. **Add sound effects:**
   - Find or create tick and explosion sounds
   - Import them into Unity (drag into Assets folder)
   - Assign them to the Capacitor script fields

2. **Improve visual effects:**
   - Use Unity's Particle System for better sparks
   - Create a better explosion animation
   - Add screen shake on explosion

3. **Add to your actual levels:**
   - Use the prefab to place Capacitors in your game levels
   - Design puzzles around the freeze mechanic

---

## Code Overview

The system works through these interactions:

1. **Capacitor.cs** handles the countdown and explosion logic
2. **ClipboardSystem.cs** calls `OnCopiedToClipboard()` when copying/cutting
3. **ClipboardSystem.cs** calls `OnPastedFromClipboard()` when pasting
4. The Capacitor freezes its countdown while in clipboard
5. When pasted, it resumes from the frozen time

The freeze mechanism preserves the exact countdown state, creating interesting puzzle opportunities!
