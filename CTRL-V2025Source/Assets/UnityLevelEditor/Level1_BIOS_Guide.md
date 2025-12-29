# Level 1: BIOS - System Boot
## Comprehensive Tutorial Level (~20 minutes gameplay)

---

## 📋 Overview

**Level ID:** `level_01_bios`  
**Theme:** BIOS/Boot Sequence  
**Length:** ~890 units  
**Estimated Playtime:** 20 minutes  
**Tileset:** Boot  

---

## 🎯 Learning Objectives

Based on the Game Design Document, players will learn:

1. **Movement & Jumping** - Basic platforming controls
2. **CTRL-C (Copy)** - Copy the closest highlighted object in the direction you're facing
3. **CTRL-V (Paste)** - Paste the item in your clipboard onto platforms/ground
4. **Rope Climbing** - Vertical traversal using cables
5. **Fan Boosting** - Using fans for upward propulsion (environment mechanic)
6. **Bug Avoidance** - Dealing with Bugs that disable abilities
7. **Virus Avoidance** - Avoiding Viruses that cause instant death

---

## 🗺️ Level Structure (8 Sections)

### Section 1: Movement Tutorial (x: -15 to 60)
**Duration:** ~2-3 minutes  
**Focus:** Walking, Jumping, Basic Platforming

| Element | Position | Purpose |
|---------|----------|---------|
| Checkpoint | (-12, 2) | Starting checkpoint |
| Platforms | Various | Small gaps to practice jumping |
| Checkpoint | (50, 6) | Mid-section save |

**Player Experience:**
- Start in safe zone with flat ground
- Small gaps teach basic jumping
- Ascending platforms teach height navigation
- Descending section teaches controlled falling

---

### Section 2: Copy Tutorial (x: 60 to 150)
**Duration:** ~3-4 minutes  
**Focus:** CTRL-C Mechanic

| Element | Position | Purpose |
|---------|----------|---------|
| Checkpoint | (68, 2) | Section start |
| BoxBlue | (78, 2) | First copyable box |
| BoxBlue | (82, 2) | Practice box |
| BoxBlue/Red | Various | Multiple copy targets |
| Checkpoint | (152, 6) | Section end |

**Player Experience:**
- Introduced to copyable objects (blue/red boxes)
- Practice copying from different positions
- Learn that only ONE object can be in clipboard (overwrites previous)
- Copy from elevated positions

**From GDD - Copy Mechanic:**
> CTRL-C copies the closest highlighted object in the direction the player is looking. The player cannot copy an item that has already been pasted. This action has no cooldown.

---

### Section 3: Paste Tutorial (x: 150 to 260)
**Duration:** ~4-5 minutes  
**Focus:** CTRL-V Mechanic

| Element | Position | Purpose |
|---------|----------|---------|
| Checkpoint | (160, 6) | Section start |
| BoxBlue | (165, 6) | Source for first paste |
| **GAP** | x:170-180 | REQUIRES paste to cross |
| BoxRed | (198, 6) | More paste sources |
| Platforms at y:10, 15 | Various | Vertical paste targets |
| Checkpoint | (265, 6) | Section end |

**Player Experience:**
- First MANDATORY paste - gap cannot be jumped
- Learn paste placement mechanics
- Create vertical stepping stones
- Understand paste limitations

**From GDD - Paste Mechanic:**
> CTRL-V pastes the item currently in the clipboard. It can only paste inside defined areas, such as on platforms or the ground. Pasting does not free the clipboard - objects can be reused.

---

### Section 4: Rope Introduction (x: 260 to 360)
**Duration:** ~2-3 minutes  
**Focus:** Rope Climbing (called "Cable" in GDD)

| Element | Position | Purpose |
|---------|----------|---------|
| Checkpoint | (275, 6) | Section start |
| Rope | (282, 16) | First rope - simple climb |
| Rope Chain | 298, 310, 325 | Multiple ropes in sequence |
| BoxBlue | (345, 22) | Combine rope + paste |
| Checkpoint | (365, 8) | Section end |

**Player Experience:**
- Learn rope grabbing and climbing
- Practice rope-to-platform transitions
- Chain multiple ropes together
- Combine rope climbing with pasting

**From GDD - Cable/Rope:**
> An object that can be used to climb or swing between platforms.

---

### Section 5: Fan Introduction (x: 360 to 460)
**Duration:** ~2-3 minutes  
**Focus:** Fan Boosting

| Element | Position | Purpose |
|---------|----------|---------|
| Checkpoint | (375, 6) | Section start |
| Fan | (385, 6) | First fan - upward boost |
| Fan Chain | 400, 412, 428 | Sequential fans |
| Rope + Fan | (452, 16) / (462, 28) | Combo mechanics |
| Checkpoint | (472, 6) | Section end |

**Player Experience:**
- Learn fan push mechanic
- Chain multiple fan boosts
- Combine fans with ropes and paste
- Navigate complex vertical sections

**From GDD - Fan:**
> An environment object that can push the player up in the air. Can be static or dynamic. Could be turned on with some environment mechanic.

---

### Section 6: Bug Enemy (x: 460 to 560)
**Duration:** ~2-3 minutes  
**Focus:** Bug Avoidance & Removal

| Element | Position | Purpose |
|---------|----------|---------|
| Checkpoint | (483, 6) | Section start |
| Enemy_Bug | (498, 6) | First Bug - isolated |
| Enemy_Bug | (520, 6) | Patrolling bug |
| Enemy_Bug | (538, 8) | Bug on elevated platform |
| Bug Guards | (565, 6) / (570, 6) | Bugs guarding mechanics |
| Checkpoint | (585, 8) | Section end |

**Player Experience:**
- Learn Bug behavior (attaches, disables abilities)
- Practice shaking off Bugs (key mashing)
- Navigate around multiple Bugs
- Deal with Bugs while using mechanics

**From GDD - Bug Enemy:**
> An insect-like enemy. When it attaches to the player, the player becomes unable to use their abilities. Once it detects the player nearby, it moves toward them. To regain abilities, the player must rapidly press a sequence of keys to shake the bug off.

---

### Section 7: Virus Enemy (x: 560 to 660)
**Duration:** ~2-3 minutes  
**Focus:** Virus Avoidance (INSTANT DEATH)

| Element | Position | Purpose |
|---------|----------|---------|
| Checkpoint | (598, 6) | Section start |
| Enemy_Virus | (612, 6) | First Virus - avoidable |
| BoxBlue | (605, 6) | Box to help jump over |
| Virus Gauntlet | 630, 645 | Multiple Viruses |
| Fan + Virus | (683, 6) / (688, 14) | Virus in fan path |
| Bug + Virus | (708-710, 12) | Combo enemies |
| Checkpoint | (718, 6) | Section end |

**Player Experience:**
- CRITICAL: Learn Viruses kill INSTANTLY
- Use boxes/paste to create safe paths
- Careful navigation required
- Combine all skills to survive

**From GDD - Virus Enemy:**
> An enemy that kills the player on contact. There is no health bar - when the player dies, the level restarts from the beginning or from a checkpoint. On death, a BSOD-like screen is shown.

---

### Section 8: Final Challenge (x: 660 to 890)
**Duration:** ~4-5 minutes  
**Focus:** ALL MECHANICS COMBINED

| Element | Position | Purpose |
|---------|----------|---------|
| Checkpoint | (728, 6) | Challenge start |
| All Elements | Throughout | Mixed challenge |
| Checkpoint | (785, 20) | Mid-challenge |
| Checkpoint | (820, 20) | Late challenge |
| Checkpoint | (875, 10) | Pre-finish |
| FinishLevel | (882, 10) | **LEVEL COMPLETE!** |

**Final Challenge Breakdown:**
1. **Entry (722-745):** Bug + paste gap + fan
2. **Vertical Climb (745-775):** Boxes + Virus + rope
3. **Gauntlet Run (775-810):** Bug + fan chains + Virus + rope
4. **Final Stretch (810-870):** All hazards combined
5. **Exit (870+):** Safe zone + finish trigger

---

## 📊 Statistics

### Objects Count
| Type | Count | Purpose |
|------|-------|---------|
| **Checkpoints** | ~22 | Save progress frequently |
| **Fans** | 12 | Upward boost mechanic |
| **Ropes** | 10 | Vertical climbing |
| **Bugs** | 10 | Ability-disabling enemies |
| **Viruses** | 8 | Instant-kill enemies |
| **Boxes (Blue/Red)** | 16 | Copy/Paste sources |
| **FinishLevel** | 1 | Level completion |

### Platforms Count
~70 auto-generated platforms using `boot_tile`

---

## 🎮 Difficulty Curve

```
Difficulty
    ^
    |                                    ████████ Section 8
    |                              ██████         (Final Challenge)
    |                        ██████
    |                  ██████ Section 7 (Virus)
    |            ██████ Section 6 (Bug)
    |      ██████ Section 5 (Fan)
    |    ███ Section 4 (Rope)
    |  ██ Section 3 (Paste)
    | █ Section 2 (Copy)
    |█ Section 1 (Movement)
    └──────────────────────────────────────────> Progress (890 units)
```

---

## 🔧 Building Instructions

### 1. Create Tile Database
```
Tools → Level Editor → Create Example Assets → Boot Tile Database
```
- Save as `BootTileDatabase.asset`
- Verify it contains `boot_tile` entry

### 2. Create Prefab Database (if not done)
```
Tools → Level Editor → Create Example Assets → CTRL-V Prefab Database
```
- Verify it has: Player, Enemy_Bug, Enemy_Virus, Fan, Rope, BoxBlue, BoxRed, Checkpoint, FinishLevel

### 3. Generate Level 1
```
Tools → Level Editor → Create Levels → Level 1 - BIOS Tutorial (20 min)
```
- Save as `Level1_BIOS.asset`

### 4. Build Level
```
Tools → Level Builder
```
1. Assign Level1_BIOS as Level Data
2. Assign Prefab Database
3. Assign Tile Database
4. Enable **Build Tilemaps** ✅
5. Click **Build Level**

### 5. Test
- Press Play in Unity
- Verify player spawns at (-12, 3)
- Walk through entire level (~890 units)
- Test all mechanics work
- Complete level at FinishLevel trigger

---

## 📝 Design Notes

### Why This Structure?
1. **Isolated Learning:** Each mechanic taught separately before combining
2. **Safe Failure:** Checkpoints every ~30-40 units
3. **Progressive Difficulty:** Simple → Complex
4. **Mechanic Layering:** New skills build on previous ones

### Copy/Paste Design (from GDD)
- Boxes placed BEFORE gaps requiring paste
- Multiple solutions possible
- Clipboard holds only ONE object (strategic choice)
- Pasting doesn't clear clipboard - can reuse

### Enemy Placement Strategy
- **Bugs:** Near abilities player wants to use (teaches fear of losing powers)
- **Viruses:** Clear visual space (teaches instant death consequence)
- **Combos:** Only in final sections after individual mastery

### RAM Mechanic (from GDD - for future consideration)
> Every time the player pastes an item, a RAM bar increases. If full, player freezes briefly. Bar slowly decreases over time.

*Note: RAM mechanic may be introduced in later levels*

---

## 🎮 Player Tips

1. **Copy BEFORE the gap** - Always grab a box before you need it
2. **Shake quickly!** - Mash keys rapidly to remove Bugs
3. **Viruses are DEADLY** - One touch = restart from checkpoint
4. **Use fans carefully** - They push whether you're ready or not
5. **Rope = Safety** - Hang to plan your next move
6. **Clipboard is limited** - Copying overwrites previous item!

---

## 📚 Related Documents

- [README.md](README.md) - Level Editor System
- [AUTOMATIC_TILE_GENERATION_GUIDE.md](AUTOMATIC_TILE_GENERATION_GUIDE.md) - Platform painting
- [QUICKSTART.md](QUICKSTART.md) - Build your first level
- [GameDesignDocument.md](../../Documents/GameDesignDocument.md) - Full game design

---

*Level 1 - BIOS Tutorial designed for CTRL-V 2025*  
*Estimated completion time: 20 minutes for new players*  
*Based on Game Design Document v3.0*
