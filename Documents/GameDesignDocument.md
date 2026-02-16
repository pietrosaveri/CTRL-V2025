# CTRL-V

A 2D side-scrolling platformer where you use copy-paste mechanics to manipulate the environment and save an infected computer system.

## Changelog

1.0 base draft to have a starting point

2.0 corrected draft with team

3.0 Final version in markdown

## Overview and vision statement

**CTRL-V** is a 2D side-scrolling platformer where you enter the digital world of your corrupted computer through a newly installed antivirus program called **CTRL-V**. Your goal is to clean infected areas, battle malicious entities unleashed by a rogue digital assistant, and recover corrupted files as rewards for completing each level.

The **core mechanic** is the ability to **copy and paste objects**, allowing you to creatively alter the environment and overcome obstacles.

The shortcuts are your keys to victory: use them wisely to manipulate your surroundings, overcome threats, and restore stability to the system.

## Gameplay

CTRL-V is a 2D platformer.

The main movement mechanic is _jumping_. Players press the space bar to jump and move across platforms. No other movement mechanics are currently planned, as the game focuses on environment-altering mechanics.

However, certain environmental interactions may affect movement (e.g., a fan could push the player into the air or allow them to float).

The core mechanics revolve around the **CTRL** key.

### Core Mechanics

- **CTRL-C (Copy):**
  - Copies the closest highlighted object in the direction the player is looking.
  - It can copy environmental items or various other objects.
  - The player cannot copy an item that has already been pasted.
  - This action has no cooldown.
  - It can be used on enemies.
  - It cannot copy items that are not “reachable”
- **CTRL-V (Paste):**
  - Pastes the item currently in the clipboard.
  - It can only paste inside defined areas, such as on platforms or the ground.
- **CTRL-X (Cut):**
  - Cuts and copies an object.
  - This mechanic has a cooldown.
  - It can be used on environmental objects.
  - Can be used on the enemies which are highlighted.
- **CTRL-Z (Undo):**
  - Undoes last event
  - Player events: paste, cut
  - Enemy events: shot projectiles
  - Environment events: fallen objects

---

The **CTRL** key triggers these abilities. Based on feedback from the class presentation, we will keep the **CTRL + _key_** control scheme.

To accommodate these actions without using a mouse to select objects, we developed the following implementation.

While the **CTRL** key is pressed, items are automatically selected from those in the direction the player is facing (ideally, the closest). Since selection is automatic, we need to ensure the player's action targets the correct object. An on-screen overlay will highlight available targets in different colors while **CTRL** is held (before the second key is pressed).

For example, if the player has all abilities, they will see an item with a red* aura, indicating it can be copied or cut by pressing **C** or **X**. They will also see a blue* preview of the clipboard object in its paste position if they press **V**. Simultaneously, another object may have a yellow\* aura, indicating its status will revert to a previous state if the player presses **Z**.

Note: Since controller support is still under consideration, an alternative implementation could use a back trigger (e.g., RT or R2) with the four **ABXY** buttons (or PlayStation equivalent) as the second keys. However, this would require remapping the _jump_ action.

(\*): Colors have not been decided yet.

---

### Limitations and restrictions

Some restrictions are needed in order to avoid the player becoming so powerful that there is no challenge in this game.

- **Clipboard:**
  - The player can hold only **one** object in their copy slot.
  - Every time a new object is copied, the previous one is overwritten and therefore lost.
  - Pasting an object does not free the clipboard: objects can be reused.
  - Cutting an object will also result in a copy, just like the real _cut_ action in any OS.
  - Enemies can also be copied/cut.
    In most situations copying an enemy doesn’t have any benefit for the player.
    Cutting an enemy removes it from the environment but overwrites the clipboard’s current content, introducing a strategic trade-off.
  - While this is not a puzzle game, level design will prompt the player to plan in advance what to copy/cut in order to progress in the level, and it will also allow multiple solutions to the same problems.
- **RAM:**
  - A resource mechanic visualized as a loading bar.
  - Every time the player pastes an item, the bar increases.
  - The bar slowly goes down over time.
  - If the RAM bar is full, the player (only) freezes for less than 1s, everything else continues at normal speed.
    This is a little “punishment” for players that may abuse of their abilities, introducing an extra challenge in the way the game works.
  - While the “freeze” will not be too long (timing will need to be decided during play-test), it will be something that leaves the player briefly exposed to dangers.
  - Players should avoid reaching this punishment state, which means they should not overuse their abilities and plan when and how to use them, or wait for the RAM bar to go down before continuing using their abilities.

### Environment

Possible Items (more to be defined):

- **Fan:** an environment object that can push the player up in the air.
  - Can be static (fixed to the environment, can’t be moved, copied or cut) or dynamic.
  - Could be turned on with some environment mechanic (a button, a switch, or something else).
- **Cable:**
  - An object that can be used to climb or swing between platforms.
- **Capacitor:**
  - Can be found in the environment, it acts as a bomb.
  - Once the player approaches it, it starts emitting sparks, meaning the countdown has started. After some seconds, it explodes.
  - The player can copy or cut it, saving it into the clipboard. While in there, the object is “frozen in time”.
  - Once it’s pasted, it continues the countdown from whatever point it was when it was copied, eventually exploding.

### Enemies

- _Bug :_
  - An insect-like enemy.
  - When it attaches to the player, the player becomes unable to use their abilities.
  - Once it detects the player nearby, it moves toward them.
  - To regain their abilities, the player must rapidly press a sequence of keys (or a single key) to shake the bug off.
  - The player cannot use its abilites until it correctly shakes the bug off.
- _List:_
  - A long-distance enemy.
  - Shoots projectiles shaped like `0` and `1`.
  - Projectiles kill the player instantly on contact.

- _Trojan:_
  - A hostile entity that disguises itself as a copyable object.
  - If a player copies a Trojan, the following occurs:
    1. The Trojan is copied normally, but when the player pastes it, the Trojan reveals its true form.
    2. Once pasted, a countdown begins. When the timer reaches zero, the Trojan explodes. Any player within its blast radius is instantly killed.
  - Although a Trojan imitates other copyable platforms or objects, it always has subtle visual differences. Attentive players can spot these clues and avoid the trap.
- _Virus :_
  - An enemy that kills the player on contact.
- DeadPixel:
  - A flying enemy that disrupts the player’s visibility. If it touches the player, the screen glitches, making navigation more difficult. To recover, the player must reach a designated “fix” point.

- BOSS:
  - The evil digital assistant.

### No Player Health

There is no health bar, when the player dies the level restarts from the beginning or from a checkpoint.

On death, a BSOD-like screen is shown as the “Game Over” screen.

### Levels

- The player unlocks new abilities as they progress through the levels.
- Level concepts include:
  - **LV.1:** Tutorial / BIOS/BOOT - learn movement, CTRL-C, CTRL-V
  - **LV.2:** file explorer/speedrun - learn CTRL-X
  - **LV.3:** GPU-themed - Learn CTRL-Z
  - **LV.4:** A level possibly featuring all the mechanics together.
  - **BOSS LEVEL:** Marks the end of the game.
    Will only be implemented if the team has enough time.
    The four levels alone should provide 20 minutes of gameplay, as required.

## Characters

The player controls an avatar, currently envisioned as an antivirus program

## Story

### General description

The player’s computer gets infected by a malware disguised as a digital assistant / AI that starts corrupting and stealing its data.
To avoid losing all his data, the player downloads an antivirus program. We play as the antivirus’s avatar, moving through the player’s computer and saving it bit by bit from the malware’s corruption.

### Potential cutscenes

**Beginning of the game:**
Scene in live action where defective machine is being shown being corrupted (possibly with a narrator talking about the events that have unfolded before this moment).

The user has installed a malevolent digital assistant onto their computer. The digital assistant has begun deleting files and wrecking havoc across the entire platform, and to save their computer the user decides to install an anti-virus named CTRL-V (Control Virus)

The game unfolds as this new application tries to navigate through the system’s corruption, solving it area by area until it can rid the system of the malware.

**Ending of the game:**
We defeat the digital assistant and the system restarts. As the restart is happening we switch to live action where we see the system starting back up and the normal windows desktop showing.

Possible narrator for the live action sequences of the game.

## World

The game world is the internal environment of an infected computer.
Levels will be themed after different hardware and software components:

- **BIOS/BOOT**:
  - Acts as a tutorial for the game
  - Player learns the movement system and the **CTRL C +** **CTRL V** shortcut.
- **File Explorer**:
  - Player learns the **CTRL X** mechanic
- **GPU**:
  - Player learns the **CTRL Z** mechanic
- **System Core**:
  - Level where the player has unlocked all the shortcuts.
- **Desktop**:
  - If implemented, ends with a boss fight against the Digital Assistant.

## Media list

- 2D Controller: https://github.com/Matthew-J-Spencer/Ultimate-2D-Controller
- **Sprites**
  - Main character
  - Enemies
  - Items
- **Tiles (see World)**
  - Foreground
  - Background
- **Sounds**
  - Menu?
  - Main soundtrack
  - Actions SFX
    - Paste
    - Cut
    - Jump?
    - Death

## Technical specification

No specific requirements have been decided yet.
The game will be a 2D platformer with an art style that is still being decided.

We don't expect it to be graphically demanding, so hardware requirements should be minimal.

## Team

1. Pietro Saveri (Developer)
2. Marco Caramazza (Developer)
3. Simone Rodari (Developer)
4. Cristian Summa (Developer)
5. Elisa De Benedettis (Designer)

## Team Meetings

### October 21st

- First brainstorming session focused on game mechanics and features.
- The team came up with the set of key player actions to be implemented, their behaviors and a general idea of how they will be integrated into the level-building phase.
- Still some doubts on the control assignment for the actions, the team decided to come back on this topic once a playable build allows to playtest the various proposals.
- Defined a preliminary set of levels, what mechanic they will focus on, and a general idea of the setting that will be used for each.
- Defined the set of enemies that will populate the game, their behaviors and features.
- Discussed about ways of limiting the player’s actions so that the game can be balanced and challenging enough. The main topics were _pasting limits_ (_cooldown_, _max number of structures_, …), _copying limits, health bar_, _number of copied elements hold in memory_ (_RAM_ vs _Cache_).

### Class Presentation (October 28th)

- Presented the project to the whole class
- Received feedback on the planned mechanics
- Feedback on ability to _copy enemies_
- Feedback on ability to _paste objects on top of other (pasted) objects_

### October 28th

- Discussed the feedback from the class presentation.
- Revisited what was discussed last time based on new feedback and ideas.
- Rebalanced both player actions and enemies
- Introduced first base draft for the story

### November 3rd

- Worked on the GDD draft. See the related deadline below:
  [GDD First Submission](#gdd-first-submission-november-3rd)

### November 4th

- First implementation of CTRL+C/CTRL+V (Simone Rodari, Cristian Summa)
- First implementation of CTRL+Z (Marco Caramazza)

### November 11th

- Added object highlighted by the player (Simone Rodari, Cristian Summa)
- Implemented CTRL+X ability and integrated it with clipboard interactions (Pietro Saveri)
- Integrated CTRL+Z with new clipboard system (Marco Caramazza)

### November 18th

- Changed paste position (directly near player, no stacking) (Simone Rodari, Cristian Summa)
- Added Clipboard HUD (Cristian Summa)
- First implementation of Fans (Marco Caramazza)
- First implementation of Ropes (Marco Caramazza)
- First implementation of Falling Platforms (Marco Caramazza)

### November 25th

- Added enemy movement (Simone Rodari)
- Added virus enemy (Simone Rodari)
- Added bug enemy (Simone Rodari, Cristian Summa)
- Added turret enemy (Simone Rodari)
- Updated how to define if objects are copyable (ClipboardCapabilities) (Simone Rodari, Cristian Summa)
- Added NoPasteZone (Simone Rodari, Cristian Summa)
- Solved single frame collision (Tarodev controller) (Simone Rodari)
- Bug attaches to player (Simone Rodari)
- Added RAM bar HUD (Cristian Summa)
- Added KeyBinding remapping (Cristian Summa)
- Introduced the Capacitor object and integrated its prefab/scene setup (Pietro Saveri)
- Added first Firewall hazard implementation and related prefab setup (Pietro Saveri)
- General fixes of bugs with ropes (Marco Caramazza)
- Reworked RAM, blocks disappear over time (Marco Caramazza)

### December 2nd

- Implemented enemy follow player (Simone Rodari)
- Implemented capacitor kill enemies (Simone Rodari)
- Events refactor (EventChannels) (Simone Rodari)
- Added Action key hints HUD (Cristian Summa)
- Added Game Over screen (Cristian Summa)
- Added Pause Menu feature and UI (Cristian Summa)
- Added Settings UI (Cristian Summa)
- Added TitleScreen and Level Selector UI (Cristian Summa)
- Added Google Form scene for prototype feedback (Cristian Summa)
- Added level and menu musics (Cristian Summa)
- Implemented Trojan enemy (initial behavior, prefab integration, and first fixes) (Pietro Saveri)
- Started level design blockout and flow planning for the 3 prototype levels (Pietro Saveri)
- Added flexibility property to rope prefab (Marco Caramazza)
- Added noise to fan movements (Marco Caramazza)
- Finalized design of player character (Marco Caramazza)
- Finalized Idle and Walking animation of player character (Marco Caramazza)

### December 7th
- Released the alpha version for playtest. See more below: [Alpha release](#alpha-submission-deadline-december-7th)
- Continued design and first full implementation pass of the 3 prototype levels (Pietro Saveri)

### December 9th

- Added deadPixel/PurificationPoint (Simone Rodari)
- Added glitchEffect (prototype) (Simone Rodari)
- Hide other DeadPixels/Bugs (Simone Rodari)
- Added laser (Simone Rodari)
- Proposed some HUD concept arts (Cristian Summa)
- Decided which design to use for the HUD (all)
- Continued implementation and iteration of the 3 prototype levels (layout, hazards, traversal pacing) (Pietro Saveri)

### December 16th

- Turrets puts destroyed objects in stack (CTRL+Z) (Simone Rodari)
- Redesigned keymapping feature, added proper predefined combinations: `WASD`, `Arrows`, `IJKL` (Cristian Summa)
- Added `CTRL as Toggle` feature (Cristian Summa)
- Added `Jump with Up` feature (Cristian Summa)
- Added `Shift as CTRL` feature (Cristian Summa)
- Continued balancing and technical fixes on prototype levels (Pietro Saveri)
- Added hologram shader effects to pasted blocks (Marco Caramazza)
- Made disappearing blocks restorable with CTRLZ (Marco Caramazza)

### December 23rd
- Added Settings auto-adjusting for Web Version (Cristian Summa):
  - `Shift as CTRL` ON for Web, Off for others
- Added info popup about `Shift` button and compatibility in Web Version (Cristian Summa)
- Redesigned Settings UI (Cristian Summa)
- Added Signs (Cristian Summa)
- Created and integrated checkpoint objects across levels (Pietro Saveri)
- Finalized prototype level updates and prepared transition to demo-level production (Pietro Saveri)

### January 3rd

- Added glitchEffect (shader) (Simone Rodari)
- Added arrow for purificationPoint (Simone Rodari)
- Added RGB effect to tiles (shader) (Simone Rodari)
- Added new input handling to Cables and Fans (Cristian Summa)
- Refactored Tarodev to support new keybinding settings (Cristian Summa)
- Added glyph support in Signs to embed Keyboard icons (Cristian Summa)
- Started design blockout of the 4 demo levels and first implementation pass of all scenes (Pietro Saveri)
- Implemented firewall trigger workflow (firewall starts from a specific location after crossing a trigger object) (Pietro Saveri)
- Added an invisible camera-zone component to move the camera downward in vertical sections for better visibility (Pietro Saveri)
- Redesigned UI: including ram bar, shortcut keys, clipboard, and other visual elements (Marco Caramazza)
- Added first Cable design (Marco Caramazza)
- Designed and implemented of visuals for the arm scanner in all cardinal rotations (Marco Caramazza)

### January 8th

- Added bug dialogue (Simone Rodari, Cristian Summa)
- Updated dust trails (Simone Rodari)
- Added final level musics (Cristian Summa)
- Added and integrated sound effects (including paste and Trojan explosion SFX) (Pietro Saveri)
- Added Signs to levels (Cristian Summa)
- Added `Realistic Game Over UI`, previously mentioned in this GDD [here](#no-player-health) (Cristian Summa)
- Added Fix bug HUD (Cristian Summa)
- Continued implementation, playtesting, and balancing of the 4 demo levels (Pietro Saveri)
- Designed and added jumping animations for player character (Marco Caramazza)
- Designed and added climbing sprite for player character (Marco Caramazza)
- Fixed visual displacement when player character is on ropes (Marco Caramazza)
- Redesigned Cable sprites (Marco Caramazza)
- Designed final cutscene of the game (Marco Caramazza)
- Added RAM Overload sprite (Marco Caramazza)
- Redesigned sign sprites and textboxes (Marco Caramazza)
- Added Clipboard and Ram tutorial to first level (Marco Caramazza)
- Fixed issue with checkpoint respawns (Marco Caramazza)
- Added spawner for capacitor at the end of the 4th level (Marco Caramazza)

### January 11th
- Released the beta version for playtest. See more below: [Beta release](#beta-submission-deadline-january-11th)
- Finalized implementation and polish of the 4 demo levels before beta release (Pietro Saveri)
- Created all cutscene images (Pietro Saveri)
- Created all level preview images (Pietro Saveri)
- Prepared itch.io page text/content (Pietro Saveri)

## Deadlines

### GDD First Submission (November 3rd)

- Complete and submit the first GDD draft on GitHub.
  - The GDD is being written in Notion and will be pushed via a commit authored by all group members.

### First Mechanics and Design (November 18th)

- **Movement System Prototype:**
  - Initial implementation of player movement and controls.
- **Core Mechanics Prototypes:**
  - **CTRL-C** and **CTRL-V**: First working version of the copy-paste gameplay
  - **CTRL-X** and **CTRL-Z**: Preliminary implementation (if achievable within the timeframe)
- **Art Direction and Style Proposals**:
  - Initial mood and visual style concepts
  - Early concept arts, if available
  - Preliminary artistic and technical decisions (e.g. pixel-art resolution, color palette, animation style)

### Alpha Submission Deadline (December 7th)

The prototype is now in a playable state and has been uploaded on 'itch.io' for testing and online evaluation.

It features all key mechanics, most environmental elements such as enemies and interactive objects, a first version of game graphics and 3 test levels to showcase the gameplay and some ideas of level design.

The team split into small groups to implement all the features for this deadline:

- Graphics design (
  <a href="https://github.com/Giolti2" target="_blank">
  <img src="https://github.com/Giolti2.png?size=40" width="20" style="border-radius:50px; vertical-align:middle;" />
  <span style="vertical-align:middle;">Giolti2</span>
  </a>
  )
- Character design (
  <a href="https://github.com/DeltaCharts" target="_blank">
  <img src="https://github.com/DeltaCharts.png?size=40" width="20" style="border-radius:50px; vertical-align:middle;" />
  <span style="vertical-align:middle;">DeltaCharts</span>
  </a>
  ,
  <a href="https://github.com/Giolti2" target="_blank">
  <img src="https://github.com/Giolti2.png?size=40" width="20" style="border-radius:50px; vertical-align:middle;" />
  <span style="vertical-align:middle;">Giolti2</span>
  </a>
  )
- Level design (
  <a href="https://github.com/pietrosaveri" target="_blank">
  <img src="https://github.com/pietrosaveri.png?size=40" width="20" style="border-radius:50px; vertical-align:middle;" />
  <span style="vertical-align:middle;">pietrosaveri</span>
  </a>
  ,
  <a href="https://github.com/SimoPolimi" target="_blank">
  <img src="https://github.com/SimoPolimi.png?size=40" width="20" style="border-radius:50px; vertical-align:middle;" />
  <span style="vertical-align:middle;">SimoPolimi</span>
  </a>
  )

- Levels Implementation (  <a href="https://github.com/pietrosaveri" target="_blank">
  <img src="https://github.com/pietrosaveri.png?size=40" width="20" style="border-radius:50px; vertical-align:middle;" />
  <span style="vertical-align:middle;">pietrosaveri</span>
  </a>)


- Player abilities (
  <a href="https://github.com/SimoPolimi" target="_blank">
  <img src="https://github.com/SimoPolimi.png?size=40" width="20" style="border-radius:50px; vertical-align:middle;" />
  <span style="vertical-align:middle;">SimoPolimi</span>
  </a>
  ,
  <a href="https://github.com/summacristian" target="_blank">
  <img src="https://github.com/summacristian.png?size=40" width="20" style="border-radius:50px; vertical-align:middle;" />
  <span style="vertical-align:middle;">SummaCristian</span>
  </a>
  ,
  <a href="https://github.com/DeltaCharts" target="_blank">
  <img src="https://github.com/DeltaCharts.png?size=40" width="20" style="border-radius:50px; vertical-align:middle;" />
  <span style="vertical-align:middle;">DeltaCharts</span>
  </a>
  ,
  <a href="https://github.com/pietrosaveri" target="_blank">
  <img src="https://github.com/pietrosaveri.png?size=40" width="20" style="border-radius:50px; vertical-align:middle;" />
  <span style="vertical-align:middle;">pietrosaveri</span>
  </a>
  )
- Enemies (
  <a href="https://github.com/SimoPolimi" target="_blank">
  <img src="https://github.com/SimoPolimi.png?size=40" width="20" style="border-radius:50px; vertical-align:middle;" />
  <span style="vertical-align:middle;">SimoPolimi</span>
  </a>
  )
- Environment objects (
  <a href="https://github.com/DeltaCharts" target="_blank">
  <img src="https://github.com/DeltaCharts.png?size=40" width="20" style="border-radius:50px; vertical-align:middle;" />
  <span style="vertical-align:middle;">DeltaCharts</span>
  </a>
  ,
  <a href="https://github.com/pietrosaveri" target="_blank">
  <img src="https://github.com/pietrosaveri.png?size=40" width="20" style="border-radius:50px; vertical-align:middle;" />
  <span style="vertical-align:middle;">pietrosaveri</span>
  </a>
  )
- HUD and menus (
  <a href="https://github.com/summacristian" target="_blank">
  <img src="https://github.com/summacristian.png?size=40" width="20" style="border-radius:50px; vertical-align:middle;" />
  <span style="vertical-align:middle;">SummaCristian</span>
  </a>)
- Keyboard input handling and customization (
  <a href="https://github.com/summacristian" target="_blank">
  <img src="https://github.com/summacristian.png?size=40" width="20" style="border-radius:50px; vertical-align:middle;" />
  <span style="vertical-align:middle;">SummaCristian</span>
  </a>
  )

All features have been implemented mostly completely. A few little bugs were known at the time of submission, with others coming out during online playtesting.

### Alpha Playtest feedback (December 18th)
Received and addressed the following feedback:
- `CTRL` (and `Cmd`) button interfere with browser shortcuts
- Controls scheme can require too many buttons
- Player movement is too precise and hard to use at times
- Level design too easy, allowing players to skip obstacles and enemies without using the main game mechanics.

### Beta Submission Deadline (January 11th)
The final prototype is now playable and uploaded on `itch.io` for the final round of testing and evaluation.

It features 4 levels, all planned features and many Quality of Life improvements.
All feedbacks from the previous playtest have been addressed:
- `CTRL` key can now be set to `Shift`, as is set so by default in the Web Edition.
- Accessibility features such as `Jump with Up` and `CTRL as Toggle` have been included.
- Tweaked Tarodev parameters to improve movement control feeling
- Completely redesign the levels, making the game mechanics and player abilities central to overcoming enemies and obstacles.