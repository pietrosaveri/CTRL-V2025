# CTRL-V 2025 — Asset & Code Reference

Complete index of every asset, script, image, sound, and resource in the project.
Repo base: **https://github.com/pietrosaveri/CTRL-V2025**

---

## External Packages

| Asset | Link | Usage |
|---|---|---|
| Kenney Input Prompts 1.4.1 | [kenney.nl/assets/input-prompts](https://kenney.nl/assets/input-prompts) | Keyboard/controller icons in HUD |
| 12 Player Movement SFX | [opengameart.org/content/12-player-movement-sfx](https://opengameart.org/content/12-player-movement-sfx) | Player movement sounds (jump, land, step, etc.) |
| Tarodev 2D Controller | [github.com/Matthew-J-Spencer/Ultimate-2D-Controller](https://github.com/Matthew-J-Spencer/Ultimate-2D-Controller) | Base 2D platformer controller |
| TextMesh Pro | Unity built-in | UI text rendering |
| Essentials Series NOX SOUND — Voices | Bundled in `Assets/Sounds/Essentials_Series_NOX_SOUND/` | Male voice SFX (hit, jump, pain, etc.) |

---

## Scenes

| File | Link | Description |
|---|---|---|
| Boot level | [Scenes/](https://github.com/pietrosaveri/CTRL-V2025/tree/main/CTRL-V2025Source/Assets/Scenes) | Boot zone level |
| All scenes | [Assets/Scenes/](https://github.com/pietrosaveri/CTRL-V2025/tree/main/CTRL-V2025Source/Assets/Scenes) | All game scenes folder |

---

## Scripts — ActionController

Core gameplay logic for the CTRL+key ability system.

| File | Link | Description |
|---|---|---|
| ClipboardCapabilities.cs | [link](https://github.com/pietrosaveri/CTRL-V2025/blob/main/CTRL-V2025Source/Assets/ActionController/Scripts/ClipboardCapabilities.cs) | Defines what can be copied/pasted |
| ClipboardSystem.cs | [link](https://github.com/pietrosaveri/CTRL-V2025/blob/main/CTRL-V2025Source/Assets/ActionController/Scripts/ClipboardSystem.cs) | Core CTRL+C / CTRL+V clipboard logic |
| FanBlowing.cs | [link](https://github.com/pietrosaveri/CTRL-V2025/blob/main/CTRL-V2025Source/Assets/ActionController/Scripts/FanBlowing.cs) | Fan airflow physics |
| NoPasteZone.cs | [link](https://github.com/pietrosaveri/CTRL-V2025/blob/main/CTRL-V2025Source/Assets/ActionController/Scripts/NoPasteZone.cs) | Area where paste is blocked |
| PlayerAbilities.cs | [link](https://github.com/pietrosaveri/CTRL-V2025/blob/main/CTRL-V2025Source/Assets/ActionController/Scripts/PlayerAbilities.cs) | Player ability unlock/management |
| RamSystem.cs | [link](https://github.com/pietrosaveri/CTRL-V2025/blob/main/CTRL-V2025Source/Assets/ActionController/Scripts/RamSystem.cs) | RAM resource system (ability cost) |
| ResetLevel.cs | [link](https://github.com/pietrosaveri/CTRL-V2025/blob/main/CTRL-V2025Source/Assets/ActionController/Scripts/ResetLevel.cs) | Level reset logic |
| RopeGeneration.cs | [link](https://github.com/pietrosaveri/CTRL-V2025/blob/main/CTRL-V2025Source/Assets/ActionController/Scripts/RopeGeneration.cs) | Procedural rope generation |
| RopeSegment.cs | [link](https://github.com/pietrosaveri/CTRL-V2025/blob/main/CTRL-V2025Source/Assets/ActionController/Scripts/RopeSegment.cs) | Single rope segment |
| RopeSwing.cs | [link](https://github.com/pietrosaveri/CTRL-V2025/blob/main/CTRL-V2025Source/Assets/ActionController/Scripts/RopeSwing.cs) | Rope swing physics |
| TimedDestroyUndoable.cs | [link](https://github.com/pietrosaveri/CTRL-V2025/blob/main/CTRL-V2025Source/Assets/ActionController/Scripts/TimedDestroyUndoable.cs) | Destroys object after delay, undoable |
| DetectSettings.cs | [link](https://github.com/pietrosaveri/CTRL-V2025/blob/main/CTRL-V2025Source/Assets/ActionController/Settings/DetectSettings.cs) | ScriptableObject for detection params |
| DetectSettings.asset | [link](https://github.com/pietrosaveri/CTRL-V2025/blob/main/CTRL-V2025Source/Assets/ActionController/Settings/DetectSettings.asset) | Detection settings data |
| RamSettings.cs | [link](https://github.com/pietrosaveri/CTRL-V2025/blob/main/CTRL-V2025Source/Assets/ActionController/Settings/RamSettings.cs) | ScriptableObject for RAM config |
| RamSettings.asset | [link](https://github.com/pietrosaveri/CTRL-V2025/blob/main/CTRL-V2025Source/Assets/ActionController/Settings/RamSettings.asset) | RAM settings data |

---

## Scripts — Camera

| File | Link | Description |
|---|---|---|
| CinemachineCameraZone.cs | [link](https://github.com/pietrosaveri/CTRL-V2025/blob/main/CTRL-V2025Source/Assets/Camera/CinemachineCameraZone.cs) | Triggers camera zone transitions |
| ConfinerFix.cs | [link](https://github.com/pietrosaveri/CTRL-V2025/blob/main/CTRL-V2025Source/Assets/Camera/ConfinerFix.cs) | Fixes Cinemachine confiner edge cases |
| FollowPlayerCamera.cs | [link](https://github.com/pietrosaveri/CTRL-V2025/blob/main/CTRL-V2025Source/Assets/Camera/FollowPlayerCamera.cs) | Camera follows player |
| CameraPeek.cs | [link](https://github.com/pietrosaveri/CTRL-V2025/blob/main/CTRL-V2025Source/Assets/Scripts/CameraPeek.cs) | Camera peek on player look |
| CameraZoomOut.cs | [link](https://github.com/pietrosaveri/CTRL-V2025/blob/main/CTRL-V2025Source/Assets/Scripts/CameraZoomOut.cs) | Camera zoom-out effect |

---

## Scripts — Enemy

| File | Link | Description |
|---|---|---|
| EnemyController.cs | [link](https://github.com/pietrosaveri/CTRL-V2025/blob/main/CTRL-V2025Source/Assets/Enemy/EnemyController.cs) | Base enemy controller |
| EnemyFliyingMovement.cs | [link](https://github.com/pietrosaveri/CTRL-V2025/blob/main/CTRL-V2025Source/Assets/Enemy/EnemyFliyingMovement.cs) | Flying enemy movement |
| EnemyJumpDiagonal.cs | [link](https://github.com/pietrosaveri/CTRL-V2025/blob/main/CTRL-V2025Source/Assets/Enemy/EnemyJumpDiagonal.cs) | Diagonal jumping enemy |
| EnemyPatrol.cs | [link](https://github.com/pietrosaveri/CTRL-V2025/blob/main/CTRL-V2025Source/Assets/Enemy/EnemyPatrol.cs) | Enemy patrol behavior |
| List.cs | [link](https://github.com/pietrosaveri/CTRL-V2025/blob/main/CTRL-V2025Source/Assets/Enemy/List.cs) | Enemy (List) type logic |
| MovementBehavior.cs | [link](https://github.com/pietrosaveri/CTRL-V2025/blob/main/CTRL-V2025Source/Assets/Enemy/MovementBehavior.cs) | Generic movement behavior |
| PlayerRemoveBug.cs | [link](https://github.com/pietrosaveri/CTRL-V2025/blob/main/CTRL-V2025Source/Assets/Enemy/PlayerRemoveBug.cs) | Player removes attached bug |
| Projectile.cs | [link](https://github.com/pietrosaveri/CTRL-V2025/blob/main/CTRL-V2025Source/Assets/Enemy/Projectile.cs) | Projectile fired by enemies |
| Trojan.cs | [link](https://github.com/pietrosaveri/CTRL-V2025/blob/main/CTRL-V2025Source/Assets/Enemy/Trojan.cs) | Trojan boss behavior |

---

## Scripts — Events

Event-driven scripting architecture (ScriptableObject channels).

| File | Link | Description |
|---|---|---|
| VoidEventChannelSO.cs | [link](https://github.com/pietrosaveri/CTRL-V2025/blob/main/CTRL-V2025Source/Assets/Events_CTRLV/VoidEventChannelSO.cs) | Void event channel base |
| VoidEventListener.cs | [link](https://github.com/pietrosaveri/CTRL-V2025/blob/main/CTRL-V2025Source/Assets/Events_CTRLV/VoidEventListener.cs) | Listens to void events |
| GameObjectChannelSO.cs | [link](https://github.com/pietrosaveri/CTRL-V2025/blob/main/CTRL-V2025Source/Assets/Events_CTRLV/GameObjectChannelSO.cs) | GameObject event channel |
| GameObjectEventListener.cs | [link](https://github.com/pietrosaveri/CTRL-V2025/blob/main/CTRL-V2025Source/Assets/Events_CTRLV/GameObjectEventListener.cs) | Listens to GameObject events |
| BugAttachedHandler.cs | [link](https://github.com/pietrosaveri/CTRL-V2025/blob/main/CTRL-V2025Source/Assets/Events_CTRLV/BugAttachedHandler.cs) | Handles bug-attached event |
| DirectionArrowGlitchHandler.cs | [link](https://github.com/pietrosaveri/CTRL-V2025/blob/main/CTRL-V2025Source/Assets/Events_CTRLV/DirectionArrowGlitchHandler.cs) | Glitches direction arrows |
| EnemyResetCollisionsOnAwake.cs | [link](https://github.com/pietrosaveri/CTRL-V2025/blob/main/CTRL-V2025Source/Assets/Events_CTRLV/EnemyResetCollisionsOnAwake.cs) | Resets enemy collisions on awake |
| EntityResetHandler.cs | [link](https://github.com/pietrosaveri/CTRL-V2025/blob/main/CTRL-V2025Source/Assets/Events_CTRLV/EntityResetHandler.cs) | Resets entity state on event |
| GlitchHandler.cs | [link](https://github.com/pietrosaveri/CTRL-V2025/blob/main/CTRL-V2025Source/Assets/Events_CTRLV/GlitchHandler.cs) | Handles glitch start/end events |
| PlatformFalling.cs | [link](https://github.com/pietrosaveri/CTRL-V2025/blob/main/CTRL-V2025Source/Assets/Events_CTRLV/PlatformFalling.cs) | Falling platform trigger |
| PlayerBlockAbilitiesHandler.cs | [link](https://github.com/pietrosaveri/CTRL-V2025/blob/main/CTRL-V2025Source/Assets/Events_CTRLV/PlayerBlockAbilitiesHandler.cs) | Blocks player abilities on event |
| PlayerDeathHandler.cs | [link](https://github.com/pietrosaveri/CTRL-V2025/blob/main/CTRL-V2025Source/Assets/Events_CTRLV/PlayerDeathHandler.cs) | Handles player death |
| PlayerResetClipboardHandler.cs | [link](https://github.com/pietrosaveri/CTRL-V2025/blob/main/CTRL-V2025Source/Assets/Events_CTRLV/PlayerResetClipboardHandler.cs) | Resets clipboard on event |
| PlayerTouchTrigger.cs | [link](https://github.com/pietrosaveri/CTRL-V2025/blob/main/CTRL-V2025Source/Assets/Events_CTRLV/PlayerTouchTrigger.cs) | Void event on player touch |
| PlayerTouchTriggerGO.cs | [link](https://github.com/pietrosaveri/CTRL-V2025/blob/main/CTRL-V2025Source/Assets/Events_CTRLV/PlayerTouchTriggerGO.cs) | GameObject event on player touch |
| EC_CompleteGame.asset | [link](https://github.com/pietrosaveri/CTRL-V2025/blob/main/CTRL-V2025Source/Assets/Events_CTRLV/EC_CompleteGame.asset) | Event: game completed |
| EC_PlayerDeath.asset | [link](https://github.com/pietrosaveri/CTRL-V2025/blob/main/CTRL-V2025Source/Assets/Events_CTRLV/EC_PlayerDeath.asset) | Event: player died |
| EC_ResetClipboard.asset | [link](https://github.com/pietrosaveri/CTRL-V2025/blob/main/CTRL-V2025Source/Assets/Events_CTRLV/EC_ResetClipboard.asset) | Event: reset clipboard |
| GOEC_AttachBug.asset | [link](https://github.com/pietrosaveri/CTRL-V2025/blob/main/CTRL-V2025Source/Assets/Events_CTRLV/GOEC_AttachBug.asset) | Event: bug attached to player |
| GOEC_EndGlitch.asset | [link](https://github.com/pietrosaveri/CTRL-V2025/blob/main/CTRL-V2025Source/Assets/Events_CTRLV/GOEC_EndGlitch.asset) | Event: glitch ended |
| GOEC_FallingPlatform.asset | [link](https://github.com/pietrosaveri/CTRL-V2025/blob/main/CTRL-V2025Source/Assets/Events_CTRLV/GOEC_FallingPlatform.asset) | Event: platform falling |
| GOEC_ProjectileDestroysObject.asset | [link](https://github.com/pietrosaveri/CTRL-V2025/blob/main/CTRL-V2025Source/Assets/Events_CTRLV/GOEC_ProjectileDestroysObject.asset) | Event: projectile destroys object |
| GOEC_RemoveBug.asset | [link](https://github.com/pietrosaveri/CTRL-V2025/blob/main/CTRL-V2025Source/Assets/Events_CTRLV/GOEC_RemoveBug.asset) | Event: bug removed |
| GOEC_StartGlitch.asset | [link](https://github.com/pietrosaveri/CTRL-V2025/blob/main/CTRL-V2025Source/Assets/Events_CTRLV/GOEC_StartGlitch.asset) | Event: glitch started |

---

## Scripts — GameSettings

| File | Link | Description |
|---|---|---|
| KeyBindingManager.cs | [link](https://github.com/pietrosaveri/CTRL-V2025/blob/main/CTRL-V2025Source/Assets/GameSettings/KeyBindingManager.cs) | Manages custom key bindings |

---

## Scripts — Miscellaneous

| File | Link | Description |
|---|---|---|
| DetectUtils.cs | [link](https://github.com/pietrosaveri/CTRL-V2025/blob/main/CTRL-V2025Source/Assets/Scripts/DetectUtils.cs) | Utility methods for detection |
| ForceResolution.cs | [link](https://github.com/pietrosaveri/CTRL-V2025/blob/main/CTRL-V2025Source/Assets/Scripts/ForceResolution.cs) | Forces target game resolution |
| SurfaceColor.cs | [link](https://github.com/pietrosaveri/CTRL-V2025/blob/main/CTRL-V2025Source/Assets/Scripts/SurfaceColor.cs) | Colors surfaces dynamically |
| BoxGizmo.cs | [link](https://github.com/pietrosaveri/CTRL-V2025/blob/main/CTRL-V2025Source/Assets/BoxGizmo.cs) | Editor box gizmo helper |
| WaypointGizmo.cs | [link](https://github.com/pietrosaveri/CTRL-V2025/blob/main/CTRL-V2025Source/Assets/WaypointGizmo.cs) | Editor waypoint gizmo |
| FanResizer.cs | [link](https://github.com/pietrosaveri/CTRL-V2025/blob/main/CTRL-V2025Source/Assets/FanResizer.cs) | Resizes fan zone collider |
| FIrewallResizer.cs | [link](https://github.com/pietrosaveri/CTRL-V2025/blob/main/CTRL-V2025Source/Assets/FIrewallResizer.cs) | Resizes firewall object |
| NoPasteResizer.cs | [link](https://github.com/pietrosaveri/CTRL-V2025/blob/main/CTRL-V2025Source/Assets/NoPasteResizer.cs) | Resizes no-paste zone |
| ParallaxBackground.cs | [link](https://github.com/pietrosaveri/CTRL-V2025/blob/main/CTRL-V2025Source/Assets/ParallaxBackground.cs) | Parallax scrolling background |
| RandomAnimStart.cs | [link](https://github.com/pietrosaveri/CTRL-V2025/blob/main/CTRL-V2025Source/Assets/RandomAnimStart.cs) | Starts animations at random offset |

---

## Scripts — Tutorial

| File | Link | Description |
|---|---|---|
| TutorialManager.cs | [link](https://github.com/pietrosaveri/CTRL-V2025/blob/main/CTRL-V2025Source/Assets/Sprites/Environment/Tutorial/TutorialManager.cs) | Manages tutorial sequence |
| TutorialPopup.cs | [link](https://github.com/pietrosaveri/CTRL-V2025/blob/main/CTRL-V2025Source/Assets/Sprites/Environment/Tutorial/TutorialPopup.cs) | Shows tutorial popup |
| TutorialRamController.cs | [link](https://github.com/pietrosaveri/CTRL-V2025/blob/main/CTRL-V2025Source/Assets/Sprites/Environment/Tutorial/TutorialRamController.cs) | Controls RAM tutorial step |
| TutorialTrigger.cs | [link](https://github.com/pietrosaveri/CTRL-V2025/blob/main/CTRL-V2025Source/Assets/Sprites/Environment/Tutorial/TutorialTrigger.cs) | Triggers a tutorial popup on touch |

---

## Scripts — UI

| File | Link | Description |
|---|---|---|
| AuraEffect.cs | [link](https://github.com/pietrosaveri/CTRL-V2025/blob/main/CTRL-V2025Source/Assets/UI/AuraEffect.cs) | Aura visual effect on player |
| PreviewEffect.cs | [link](https://github.com/pietrosaveri/CTRL-V2025/blob/main/CTRL-V2025Source/Assets/UI/PreviewEffect.cs) | Copy/paste preview visual |
| ScreenOverlayFade.cs | [link](https://github.com/pietrosaveri/CTRL-V2025/blob/main/CTRL-V2025Source/Assets/UI/ScreenOverlayFade.cs) | Fades screen overlay |
| AbilityIndicatorManager.cs | [link](https://github.com/pietrosaveri/CTRL-V2025/blob/main/CTRL-V2025Source/Assets/UI/Scripts/AbilityIndicatorManager.cs) | Manages HUD ability icons |
| AuraCleanupUtility.cs | [link](https://github.com/pietrosaveri/CTRL-V2025/blob/main/CTRL-V2025Source/Assets/UI/Scripts/AuraCleanupUtility.cs) | Cleans up aura effects |
| ClosePopupButtonCredits.cs | [link](https://github.com/pietrosaveri/CTRL-V2025/blob/main/CTRL-V2025Source/Assets/UI/Scripts/ClosePopupButtonCredits.cs) | Closes credits popup |
| ClosePopupButtonSettings.cs | [link](https://github.com/pietrosaveri/CTRL-V2025/blob/main/CTRL-V2025Source/Assets/UI/Scripts/ClosePopupButtonSettings.cs) | Closes settings popup |
| CopyHighlightManager.cs | [link](https://github.com/pietrosaveri/CTRL-V2025/blob/main/CTRL-V2025Source/Assets/UI/Scripts/CopyHighlightManager.cs) | Highlights copied object |
| CreditsPopupManager.cs | [link](https://github.com/pietrosaveri/CTRL-V2025/blob/main/CTRL-V2025Source/Assets/UI/Scripts/CreditsPopupManager.cs) | Opens/closes credits popup |
| CTRLOverlayVisible.cs | [link](https://github.com/pietrosaveri/CTRL-V2025/blob/main/CTRL-V2025Source/Assets/UI/Scripts/CTRLOverlayVisible.cs) | Shows CTRL overlay HUD |
| CutSceneManager.cs | [link](https://github.com/pietrosaveri/CTRL-V2025/blob/main/CTRL-V2025Source/Assets/UI/Scripts/CutSceneManager.cs) | Manages cutscene playback |
| CutscenePlayer.cs | [link](https://github.com/pietrosaveri/CTRL-V2025/blob/main/CTRL-V2025Source/Assets/UI/Scripts/CutscenePlayer.cs) | Plays image-based cutscenes |
| DraggableWindow.cs | [link](https://github.com/pietrosaveri/CTRL-V2025/blob/main/CTRL-V2025Source/Assets/UI/Scripts/DraggableWindow.cs) | Draggable UI window |
| EnableTitleScreen.cs | [link](https://github.com/pietrosaveri/CTRL-V2025/blob/main/CTRL-V2025Source/Assets/UI/Scripts/EnableTitleScreen.cs) | Shows title/splash screen |
| FixBugIndicatorManager.cs | [link](https://github.com/pietrosaveri/CTRL-V2025/blob/main/CTRL-V2025Source/Assets/UI/Scripts/FixBugIndicatorManager.cs) | HUD indicator for bug removal |
| InfoPopupCloseButton.cs | [link](https://github.com/pietrosaveri/CTRL-V2025/blob/main/CTRL-V2025Source/Assets/UI/Scripts/InfoPopupCloseButton.cs) | Closes info popup |
| KeyBindingsUIManager.cs | [link](https://github.com/pietrosaveri/CTRL-V2025/blob/main/CTRL-V2025Source/Assets/UI/Scripts/KeyBindingsUIManager.cs) | UI for key binding settings |
| LoadSceneAfterVideo.cs | [link](https://github.com/pietrosaveri/CTRL-V2025/blob/main/CTRL-V2025Source/Assets/UI/Scripts/LoadSceneAfterVideo.cs) | Loads scene when video ends |
| NavigateToScene.cs | [link](https://github.com/pietrosaveri/CTRL-V2025/blob/main/CTRL-V2025Source/Assets/UI/Scripts/NavigateToScene.cs) | Button navigates to scene |
| PastePreviewManager.cs | [link](https://github.com/pietrosaveri/CTRL-V2025/blob/main/CTRL-V2025Source/Assets/UI/Scripts/PastePreviewManager.cs) | Shows paste preview ghost |
| PauseManager.cs | [link](https://github.com/pietrosaveri/CTRL-V2025/blob/main/CTRL-V2025Source/Assets/UI/Scripts/PauseManager.cs) | Pause/resume game |
| RamFullOverlayVisible.cs | [link](https://github.com/pietrosaveri/CTRL-V2025/blob/main/CTRL-V2025Source/Assets/UI/Scripts/RamFullOverlayVisible.cs) | Shows RAM full warning |
| ShowInfoPopupManager.cs | [link](https://github.com/pietrosaveri/CTRL-V2025/blob/main/CTRL-V2025Source/Assets/UI/Scripts/ShowInfoPopupManager.cs) | Shows info popup |
| ShowSettingsPopup.cs | [link](https://github.com/pietrosaveri/CTRL-V2025/blob/main/CTRL-V2025Source/Assets/UI/Scripts/ShowSettingsPopup.cs) | Opens settings popup |
| TriggerPauseBtn.cs | [link](https://github.com/pietrosaveri/CTRL-V2025/blob/main/CTRL-V2025Source/Assets/UI/Scripts/TriggerPauseBtn.cs) | Pause button trigger |
| UIClipboardPreview.cs | [link](https://github.com/pietrosaveri/CTRL-V2025/blob/main/CTRL-V2025Source/Assets/UI/Scripts/UIClipboardPreview.cs) | Clipboard contents preview UI |
| UIGameOverMenuManager.cs | [link](https://github.com/pietrosaveri/CTRL-V2025/blob/main/CTRL-V2025Source/Assets/UI/Scripts/UIGameOverMenuManager.cs) | Game over menu |
| UIJumpWithUpToggle.cs | [link](https://github.com/pietrosaveri/CTRL-V2025/blob/main/CTRL-V2025Source/Assets/UI/Scripts/UIJumpWithUpToggle.cs) | Toggle jump-with-up setting |
| UIListenToKeyPressBtn.cs | [link](https://github.com/pietrosaveri/CTRL-V2025/blob/main/CTRL-V2025Source/Assets/UI/Scripts/UIListenToKeyPressBtn.cs) | Listens for key press to bind |
| UIMovementControlsModeButtonManager.cs | [link](https://github.com/pietrosaveri/CTRL-V2025/blob/main/CTRL-V2025Source/Assets/UI/Scripts/UIMovementControlsModeButtonManager.cs) | Movement mode toggle buttons |
| UIMovementControlsSettings.cs | [link](https://github.com/pietrosaveri/CTRL-V2025/blob/main/CTRL-V2025Source/Assets/UI/Scripts/UIMovementControlsSettings.cs) | Movement controls settings |
| UIRamBarManager.cs | [link](https://github.com/pietrosaveri/CTRL-V2025/blob/main/CTRL-V2025Source/Assets/UI/Scripts/UIRamBarManager.cs) | RAM bar HUD element |
| UIRealisticGameOverToggle.cs | [link](https://github.com/pietrosaveri/CTRL-V2025/blob/main/CTRL-V2025Source/Assets/UI/Scripts/UIRealisticGameOverToggle.cs) | Toggle realistic game-over mode |
| UISwitchCtrlShiftToggle.cs | [link](https://github.com/pietrosaveri/CTRL-V2025/blob/main/CTRL-V2025Source/Assets/UI/Scripts/UISwitchCtrlShiftToggle.cs) | Toggle CTRL+Shift mode |
| UISwitchCtrlToggleMode.cs | [link](https://github.com/pietrosaveri/CTRL-V2025/blob/main/CTRL-V2025Source/Assets/UI/Scripts/UISwitchCtrlToggleMode.cs) | Toggle CTRL hold mode |
| UIVolumeSlider.cs | [link](https://github.com/pietrosaveri/CTRL-V2025/blob/main/CTRL-V2025Source/Assets/UI/Scripts/UIVolumeSlider.cs) | Volume slider |
| UndoPreviewManager.cs | [link](https://github.com/pietrosaveri/CTRL-V2025/blob/main/CTRL-V2025Source/Assets/UI/Scripts/UndoPreviewManager.cs) | Undo (CTRL+Z) preview UI |
| VideoSetup.cs | [link](https://github.com/pietrosaveri/CTRL-V2025/blob/main/CTRL-V2025Source/Assets/UI/Scripts/VideoSetup.cs) | Prepares video player |
| ImageCutScene.cs | [link](https://github.com/pietrosaveri/CTRL-V2025/blob/main/CTRL-V2025Source/Assets/UI/Settings/ImageCutScene.cs) | ScriptableObject for image cutscene |
| UIRamBarSettings.cs | [link](https://github.com/pietrosaveri/CTRL-V2025/blob/main/CTRL-V2025Source/Assets/UI/Settings/UIRamBarSettings.cs) | RAM bar config |
| UIRamBarSettings.asset | [link](https://github.com/pietrosaveri/CTRL-V2025/blob/main/CTRL-V2025Source/Assets/UI/Settings/UIRamBarSettings.asset) | RAM bar settings data |

---

## Scripts — Tarodev 2D Controller

| File | Link | Description |
|---|---|---|
| PlayerController.cs | [link](https://github.com/pietrosaveri/CTRL-V2025/blob/main/CTRL-V2025Source/Assets/Tarodev%202D%20Controller/_Scripts/PlayerController.cs) | Main player physics controller |
| PlayerAnimator.cs | [link](https://github.com/pietrosaveri/CTRL-V2025/blob/main/CTRL-V2025Source/Assets/Tarodev%202D%20Controller/_Scripts/PlayerAnimator.cs) | Syncs animations to movement |
| ScriptableStats.cs | [link](https://github.com/pietrosaveri/CTRL-V2025/blob/main/CTRL-V2025Source/Assets/Tarodev%202D%20Controller/_Scripts/ScriptableStats.cs) | ScriptableObject for player stats |
| Player Controller.asset | [link](https://github.com/pietrosaveri/CTRL-V2025/blob/main/CTRL-V2025Source/Assets/Tarodev%202D%20Controller/Stat%20Presets/Player%20Controller.asset) | Player stat preset |

---

## Prefabs — Camera

| File | Link | Description |
|---|---|---|
| Main Camera.prefab | [link](https://github.com/pietrosaveri/CTRL-V2025/blob/main/CTRL-V2025Source/Assets/Prefabs/Camera/Main%20Camera.prefab) | Main camera |
| Main Cinecamera.prefab | [link](https://github.com/pietrosaveri/CTRL-V2025/blob/main/CTRL-V2025Source/Assets/Prefabs/Camera/Main%20Cinecamera.prefab) | Cinemachine virtual camera |
| ChangeCameraSettings.prefab | [link](https://github.com/pietrosaveri/CTRL-V2025/blob/main/CTRL-V2025Source/Assets/Prefabs/Camera/ChangeCameraSettings.prefab) | Trigger to change camera params |

---

## Prefabs — Player

| File | Link | Description |
|---|---|---|
| Player.prefab | [link](https://github.com/pietrosaveri/CTRL-V2025/blob/main/CTRL-V2025Source/Assets/Prefabs/Player.prefab) | Main player prefab |

---

## Prefabs — Enemies

| File | Link | Description |
|---|---|---|
| Enemy_Bug.prefab | [link](https://github.com/pietrosaveri/CTRL-V2025/blob/main/CTRL-V2025Source/Assets/Prefabs/Enemy/Enemy_Bug.prefab) | Bug enemy |
| Enemy_DeadPixel.prefab | [link](https://github.com/pietrosaveri/CTRL-V2025/blob/main/CTRL-V2025Source/Assets/Prefabs/Enemy/Enemy_DeadPixel.prefab) | Dead Pixel flying enemy |
| Enemy_Virus.prefab | [link](https://github.com/pietrosaveri/CTRL-V2025/blob/main/CTRL-V2025Source/Assets/Prefabs/Enemy/Enemy_Virus.prefab) | Virus enemy |
| FinalEnemy.prefab | [link](https://github.com/pietrosaveri/CTRL-V2025/blob/main/CTRL-V2025Source/Assets/Prefabs/Enemy/FinalEnemy.prefab) | Final boss enemy |
| ListEnemy.prefab | [link](https://github.com/pietrosaveri/CTRL-V2025/blob/main/CTRL-V2025Source/Assets/Prefabs/Enemy/ListEnemy.prefab) | List-type enemy |
| Projectile.prefab | [link](https://github.com/pietrosaveri/CTRL-V2025/blob/main/CTRL-V2025Source/Assets/Prefabs/Enemy/Projectile.prefab) | Enemy projectile |
| Trojan_Boot.prefab | [link](https://github.com/pietrosaveri/CTRL-V2025/blob/main/CTRL-V2025Source/Assets/Prefabs/Enemy/Trojans/Trojan_Boot.prefab) | Trojan — Boot zone variant |
| Trojan_Core.prefab | [link](https://github.com/pietrosaveri/CTRL-V2025/blob/main/CTRL-V2025Source/Assets/Prefabs/Enemy/Trojans/Trojan_Core.prefab) | Trojan — Core zone variant |
| Trojan_FileSys.prefab | [link](https://github.com/pietrosaveri/CTRL-V2025/blob/main/CTRL-V2025Source/Assets/Prefabs/Enemy/Trojans/Trojan_FileSys.prefab) | Trojan — FileSys zone variant |
| Trojan_GPU.prefab | [link](https://github.com/pietrosaveri/CTRL-V2025/blob/main/CTRL-V2025Source/Assets/Prefabs/Enemy/Trojans/Trojan_GPU.prefab) | Trojan — GPU zone variant |

---

## Prefabs — Environment

| File | Link | Description |
|---|---|---|
| Capacitor.prefab | [link](https://github.com/pietrosaveri/CTRL-V2025/blob/main/CTRL-V2025Source/Assets/Prefabs/Environment/Capacitor.prefab) | Capacitor prop |
| Checkpoint.prefab | [link](https://github.com/pietrosaveri/CTRL-V2025/blob/main/CTRL-V2025Source/Assets/Prefabs/Environment/Checkpoint.prefab) | Checkpoint save point |
| Falling_Core.prefab | [link](https://github.com/pietrosaveri/CTRL-V2025/blob/main/CTRL-V2025Source/Assets/Prefabs/Environment/Falling_Core.prefab) | Falling platform — Core zone |
| Falling_GPU.prefab | [link](https://github.com/pietrosaveri/CTRL-V2025/blob/main/CTRL-V2025Source/Assets/Prefabs/Environment/Falling_GPU.prefab) | Falling platform — GPU zone |
| FallingPlatform.prefab | [link](https://github.com/pietrosaveri/CTRL-V2025/blob/main/CTRL-V2025Source/Assets/Prefabs/Environment/FallingPlatform.prefab) | Generic falling platform |
| Fan.prefab | [link](https://github.com/pietrosaveri/CTRL-V2025/blob/main/CTRL-V2025Source/Assets/Prefabs/Environment/Fan.prefab) | Fan that blows player |
| FinishLevel.prefab | [link](https://github.com/pietrosaveri/CTRL-V2025/blob/main/CTRL-V2025Source/Assets/Prefabs/Environment/FinishLevel.prefab) | End-of-level door/portal |
| firewall.prefab | [link](https://github.com/pietrosaveri/CTRL-V2025/blob/main/CTRL-V2025Source/Assets/Prefabs/Environment/firewall.prefab) | Firewall hazard |
| FIRWALLSTARTSHERE.prefab | [link](https://github.com/pietrosaveri/CTRL-V2025/blob/main/CTRL-V2025Source/Assets/Prefabs/Environment/FIRWALLSTARTSHERE.prefab) | Firewall start marker |
| Laser.prefab | [link](https://github.com/pietrosaveri/CTRL-V2025/blob/main/CTRL-V2025Source/Assets/Prefabs/Environment/Laser.prefab) | Laser hazard |
| NoPasteZone.prefab | [link](https://github.com/pietrosaveri/CTRL-V2025/blob/main/CTRL-V2025Source/Assets/Prefabs/Environment/NoPasteZone.prefab) | Zone where CTRL+V is disabled |
| ResetClipboardWall.prefab | [link](https://github.com/pietrosaveri/CTRL-V2025/blob/main/CTRL-V2025Source/Assets/Prefabs/Environment/ResetClipboardWall.prefab) | Wall that clears clipboard |
| Rope.prefab | [link](https://github.com/pietrosaveri/CTRL-V2025/blob/main/CTRL-V2025Source/Assets/Prefabs/Environment/Rope/Rope.prefab) | Swing rope |
| RopeSegment1–3 + Final.prefab | [link](https://github.com/pietrosaveri/CTRL-V2025/blob/main/CTRL-V2025Source/Assets/Prefabs/Environment/Rope/) | Rope chain segments |
| Sign.prefab | [link](https://github.com/pietrosaveri/CTRL-V2025/blob/main/CTRL-V2025Source/Assets/Prefabs/Environment/Sign.prefab) | Interactive sign |
| Spikes.prefab | [link](https://github.com/pietrosaveri/CTRL-V2025/blob/main/CTRL-V2025Source/Assets/Prefabs/Environment/Spikes.prefab) | Spike hazard |
| Explosion.prefab | [link](https://github.com/pietrosaveri/CTRL-V2025/blob/main/CTRL-V2025Source/Assets/Prefabs/Effects/Explosion.prefab) | Explosion particle effect |

---

## Prefabs — UI & Tilemap

| File | Link | Description |
|---|---|---|
| UI.prefab | [link](https://github.com/pietrosaveri/CTRL-V2025/blob/main/CTRL-V2025Source/Assets/UI/UI.prefab) | Main HUD prefab |
| PauseMenu.prefab | [link](https://github.com/pietrosaveri/CTRL-V2025/blob/main/CTRL-V2025Source/Assets/UI/PauseMenu.prefab) | Pause menu |
| CTRL Overlay.prefab | [link](https://github.com/pietrosaveri/CTRL-V2025/blob/main/CTRL-V2025Source/Assets/UI/CTRL%20Overlay.prefab) | CTRL key HUD overlay |
| MovementSettings.prefab | [link](https://github.com/pietrosaveri/CTRL-V2025/blob/main/CTRL-V2025Source/Assets/UI/MovementSettings.prefab) | Movement settings popup |
| CutscenePlayer.prefab | [link](https://github.com/pietrosaveri/CTRL-V2025/blob/main/CTRL-V2025Source/Assets/UI/CutscenePlayer.prefab) | Cutscene player UI |
| BackgroundTilemap.prefab | [link](https://github.com/pietrosaveri/CTRL-V2025/blob/main/CTRL-V2025Source/Assets/Prefabs/Tilemap/BackgroundTilemap.prefab) | Background tilemap |
| LevelTilemap.prefab | [link](https://github.com/pietrosaveri/CTRL-V2025/blob/main/CTRL-V2025Source/Assets/Prefabs/Tilemap/LevelTilemap.prefab) | Level collision tilemap |

---

## Sprites — Character

| File | Link | Description |
|---|---|---|
| player.png | [link](https://github.com/pietrosaveri/CTRL-V2025/blob/main/CTRL-V2025Source/Assets/Sprites/Character/player.png) | Legacy player sprite |
| playerCTRLZ_IdleBody.png | [link](https://github.com/pietrosaveri/CTRL-V2025/blob/main/CTRL-V2025Source/Assets/Sprites/Character/playerCTRLZ_IdleBody.png) | Player idle body |
| playerCTRLZ_IdleArm.png | [link](https://github.com/pietrosaveri/CTRL-V2025/blob/main/CTRL-V2025Source/Assets/Sprites/Character/playerCTRLZ_IdleArm.png) | Player idle arm |
| playerCTRLZ_RunningBody.png | [link](https://github.com/pietrosaveri/CTRL-V2025/blob/main/CTRL-V2025Source/Assets/Sprites/Character/playerCTRLZ_RunningBody.png) | Player run body |
| playerCTRLZ_RunningArm.png | [link](https://github.com/pietrosaveri/CTRL-V2025/blob/main/CTRL-V2025Source/Assets/Sprites/Character/playerCTRLZ_RunningArm.png) | Player run arm |
| playerCTRLZ_JumpingBody.png | [link](https://github.com/pietrosaveri/CTRL-V2025/blob/main/CTRL-V2025Source/Assets/Sprites/Character/playerCTRLZ_JumpingBody.png) | Player jump body |
| playerCTRLZ_JumpingArm.png | [link](https://github.com/pietrosaveri/CTRL-V2025/blob/main/CTRL-V2025Source/Assets/Sprites/Character/playerCTRLZ_JumpingArm.png) | Player jump arm |
| playerCTRLZ_CTRL.png | [link](https://github.com/pietrosaveri/CTRL-V2025/blob/main/CTRL-V2025Source/Assets/Sprites/Character/playerCTRLZ_CTRL.png) | Player CTRL-hold pose |
| playerCTRLClimb.png | [link](https://github.com/pietrosaveri/CTRL-V2025/blob/main/CTRL-V2025Source/Assets/Sprites/Character/playerCTRLClimb.png) | Player climbing sprite |
| Scanner.png | [link](https://github.com/pietrosaveri/CTRL-V2025/blob/main/CTRL-V2025Source/Assets/Sprites/Character/Scanner.png) | Scanner aura around player |
| playerCTRLZ.aseprite | [link](https://github.com/pietrosaveri/CTRL-V2025/blob/main/CTRL-V2025Source/Assets/Sprites/Character/playerCTRLZ.aseprite) | Source Aseprite file |

---

## Sprites — Enemies

| File | Link | Description |
|---|---|---|
| virus.png | [link](https://github.com/pietrosaveri/CTRL-V2025/blob/main/CTRL-V2025Source/Assets/Sprites/Enemies/virus.png) | Virus enemy sprite |
| bug.png | [link](https://github.com/pietrosaveri/CTRL-V2025/blob/main/CTRL-V2025Source/Assets/Sprites/Enemies/bug.png) | Bug enemy sprite |
| stack.png | [link](https://github.com/pietrosaveri/CTRL-V2025/blob/main/CTRL-V2025Source/Assets/Sprites/Enemies/stack.png) | Stack enemy sprite |
| stack-bullet.png | [link](https://github.com/pietrosaveri/CTRL-V2025/blob/main/CTRL-V2025Source/Assets/Sprites/Enemies/stack-bullet.png) | Stack enemy projectile |
| detect.png | [link](https://github.com/pietrosaveri/CTRL-V2025/blob/main/CTRL-V2025Source/Assets/Sprites/Enemies/detect.png) | Detect effect sprite |
| detect2.png | [link](https://github.com/pietrosaveri/CTRL-V2025/blob/main/CTRL-V2025Source/Assets/Sprites/Enemies/detect2.png) | Detect effect sprite v2 |
| deadpixel.png | [link](https://github.com/pietrosaveri/CTRL-V2025/blob/main/CTRL-V2025Source/Assets/Sprites/Enemies/DeadPixel/deadpixel.png) | Dead Pixel enemy body |
| deadpixel_wings.png | [link](https://github.com/pietrosaveri/CTRL-V2025/blob/main/CTRL-V2025Source/Assets/Sprites/Enemies/DeadPixel/deadpixel_wings.png) | Dead Pixel wings |
| deadpixel_arrow.png | [link](https://github.com/pietrosaveri/CTRL-V2025/blob/main/CTRL-V2025Source/Assets/Sprites/Enemies/DeadPixel/deadpixel_arrow.png) | Dead Pixel direction arrow |
| purification.png | [link](https://github.com/pietrosaveri/CTRL-V2025/blob/main/CTRL-V2025Source/Assets/Sprites/Enemies/DeadPixel/purification.png) | Purification effect sprite |
| lampy.png | [link](https://github.com/pietrosaveri/CTRL-V2025/blob/main/CTRL-V2025Source/Assets/Sprites/Enemies/Lampy/lampy.png) | Lampy enemy head |
| lampy_base.png | [link](https://github.com/pietrosaveri/CTRL-V2025/blob/main/CTRL-V2025Source/Assets/Sprites/Enemies/Lampy/lampy_base.png) | Lampy enemy base |
| trojan.png | [link](https://github.com/pietrosaveri/CTRL-V2025/blob/main/CTRL-V2025Source/Assets/Sprites/Enemies/Trojan/trojan.png) | Trojan enemy body |
| trojan_core.png | [link](https://github.com/pietrosaveri/CTRL-V2025/blob/main/CTRL-V2025Source/Assets/Sprites/Enemies/Trojan/trojan_core.png) | Trojan core part |
| trojan_filesys.png | [link](https://github.com/pietrosaveri/CTRL-V2025/blob/main/CTRL-V2025Source/Assets/Sprites/Enemies/Trojan/trojan_filesys.png) | Trojan filesys part |
| trojan_gpu.png | [link](https://github.com/pietrosaveri/CTRL-V2025/blob/main/CTRL-V2025Source/Assets/Sprites/Enemies/Trojan/trojan_gpu.png) | Trojan GPU part |

---

## Sprites — Environment

| File | Link | Description |
|---|---|---|
| Boot_bg.png | [link](https://github.com/pietrosaveri/CTRL-V2025/blob/main/CTRL-V2025Source/Assets/Sprites/Environment/Backgrounds/Boot_bg.png) | Boot zone background |
| Core_bg.png | [link](https://github.com/pietrosaveri/CTRL-V2025/blob/main/CTRL-V2025Source/Assets/Sprites/Environment/Backgrounds/Core_bg.png) | Core zone background |
| FileSys_bg1–4.png | [link](https://github.com/pietrosaveri/CTRL-V2025/blob/main/CTRL-V2025Source/Assets/Sprites/Environment/Backgrounds/) | File System zone background layers |
| GPU_bg.png | [link](https://github.com/pietrosaveri/CTRL-V2025/blob/main/CTRL-V2025Source/Assets/Sprites/Environment/Backgrounds/GPU_bg.png) | GPU zone background |
| Boot.png (tile) | [link](https://github.com/pietrosaveri/CTRL-V2025/blob/main/CTRL-V2025Source/Assets/Sprites/Tiles/Boot.png) | Boot zone tileset |
| FileSys.png (tile) | [link](https://github.com/pietrosaveri/CTRL-V2025/blob/main/CTRL-V2025Source/Assets/Sprites/Tiles/FileSys.png) | FileSys zone tileset |
| Core.png (tile) | [link](https://github.com/pietrosaveri/CTRL-V2025/blob/main/CTRL-V2025Source/Assets/Sprites/Tiles/Core/Core.png) | Core zone tileset |
| Core_cables.png | [link](https://github.com/pietrosaveri/CTRL-V2025/blob/main/CTRL-V2025Source/Assets/Sprites/Tiles/Core/Core_cables.png) | Core cables tileset |
| Core_cables2.png | [link](https://github.com/pietrosaveri/CTRL-V2025/blob/main/CTRL-V2025Source/Assets/Sprites/Tiles/Core/Core_cables2.png) | Core cables tileset v2 |
| GPU.png (tile) | [link](https://github.com/pietrosaveri/CTRL-V2025/blob/main/CTRL-V2025Source/Assets/Sprites/Tiles/GPU/GPU.png) | GPU zone tileset |
| GPU_led.png | [link](https://github.com/pietrosaveri/CTRL-V2025/blob/main/CTRL-V2025Source/Assets/Sprites/Tiles/GPU/GPU_led.png) | GPU LED tile |
| Platform_Boot.png | [link](https://github.com/pietrosaveri/CTRL-V2025/blob/main/CTRL-V2025Source/Assets/Sprites/Tiles/Platforms/Platform_Boot.png) | Boot zone platform sprite |
| Platform_Core.png | [link](https://github.com/pietrosaveri/CTRL-V2025/blob/main/CTRL-V2025Source/Assets/Sprites/Tiles/Platforms/Platform_Core.png) | Core zone platform sprite |
| Platform_FileSys.png | [link](https://github.com/pietrosaveri/CTRL-V2025/blob/main/CTRL-V2025Source/Assets/Sprites/Tiles/Platforms/Platform_FileSys.png) | FileSys platform sprite |
| Platform_GPU.png | [link](https://github.com/pietrosaveri/CTRL-V2025/blob/main/CTRL-V2025Source/Assets/Sprites/Tiles/Platforms/Platform_GPU.png) | GPU platform sprite |
| fan.png | [link](https://github.com/pietrosaveri/CTRL-V2025/blob/main/CTRL-V2025Source/Assets/Sprites/Environment/fan.png) | Fan sprite |
| capacitor.png | [link](https://github.com/pietrosaveri/CTRL-V2025/blob/main/CTRL-V2025Source/Assets/Sprites/Environment/capacitor.png) | Capacitor prop |
| checkpoint.png | [link](https://github.com/pietrosaveri/CTRL-V2025/blob/main/CTRL-V2025Source/Assets/Sprites/Environment/Checkpoint/checkpoint.png) | Checkpoint sprite |
| door.png | [link](https://github.com/pietrosaveri/CTRL-V2025/blob/main/CTRL-V2025Source/Assets/Sprites/Environment/Door/door.png) | Level end door |
| laser.png | [link](https://github.com/pietrosaveri/CTRL-V2025/blob/main/CTRL-V2025Source/Assets/Sprites/Environment/Laser/laser.png) | Laser emitter sprite |
| laser_beam.png | [link](https://github.com/pietrosaveri/CTRL-V2025/blob/main/CTRL-V2025Source/Assets/Sprites/Environment/Laser/laser_beam.png) | Laser beam sprite |
| laser2.png | [link](https://github.com/pietrosaveri/CTRL-V2025/blob/main/CTRL-V2025Source/Assets/Sprites/Environment/Laser/laser2.png) | Laser emitter v2 |
| laser_beam2.png | [link](https://github.com/pietrosaveri/CTRL-V2025/blob/main/CTRL-V2025Source/Assets/Sprites/Environment/Laser/laser_beam2.png) | Laser beam v2 |
| Cable.png | [link](https://github.com/pietrosaveri/CTRL-V2025/blob/main/CTRL-V2025Source/Assets/Sprites/Environment/Cable/Cable.png) | Decorative cable |
| Rope.png | [link](https://github.com/pietrosaveri/CTRL-V2025/blob/main/CTRL-V2025Source/Assets/Sprites/Rope.png) | Rope texture |
| electricity_up/down/left/right.png | [link](https://github.com/pietrosaveri/CTRL-V2025/blob/main/CTRL-V2025Source/Assets/Sprites/Environment/Electricity/) | Electricity hazard sprites (4 directions) |
| Falling_boot.png | [link](https://github.com/pietrosaveri/CTRL-V2025/blob/main/CTRL-V2025Source/Assets/Sprites/Environment/FallingPlatforms/Falling_boot.png) | Falling platform — Boot zone |
| falling_core.png | [link](https://github.com/pietrosaveri/CTRL-V2025/blob/main/CTRL-V2025Source/Assets/Sprites/Environment/FallingPlatforms/falling_core.png) | Falling platform — Core zone |
| falling_gpu.png | [link](https://github.com/pietrosaveri/CTRL-V2025/blob/main/CTRL-V2025Source/Assets/Sprites/Environment/FallingPlatforms/falling_gpu.png) | Falling platform — GPU zone |
| readonly.png | [link](https://github.com/pietrosaveri/CTRL-V2025/blob/main/CTRL-V2025Source/Assets/Sprites/Environment/readonly.png) | Read-only zone indicator |
| Reset_Wall.png | [link](https://github.com/pietrosaveri/CTRL-V2025/blob/main/CTRL-V2025Source/Assets/Sprites/Environment/ResetWall/Reset_Wall.png) | Clipboard-reset wall sprite |
| Reset_Wall_tiles.png | [link](https://github.com/pietrosaveri/CTRL-V2025/blob/main/CTRL-V2025Source/Assets/Sprites/Environment/ResetWall/Reset_Wall_tiles.png) | Reset wall tileset |
| Interactable_Text_Top.png | [link](https://github.com/pietrosaveri/CTRL-V2025/blob/main/CTRL-V2025Source/Assets/Sprites/Environment/Interactable_Text_Top.png) | "Press E" indicator sprite |
| CTRLV_TXT.png | [link](https://github.com/pietrosaveri/CTRL-V2025/blob/main/CTRL-V2025Source/Assets/Sprites/Environment/CTRLV_TXT.png) | CTRL-V logo text sprite |
| Tutorial 01–09.png | [link](https://github.com/pietrosaveri/CTRL-V2025/blob/main/CTRL-V2025Source/Assets/Sprites/Environment/Tutorial/) | Tutorial popup images |
| Callout_bubble.png | [link](https://github.com/pietrosaveri/CTRL-V2025/blob/main/CTRL-V2025Source/Assets/Sprites/Dialogue/Callout_bubble.png) | Dialogue callout bubble |
| CalloutBubble.png | [link](https://github.com/pietrosaveri/CTRL-V2025/blob/main/CTRL-V2025Source/Assets/Sprites/Dialogue/CalloutBubble.png) | Dialogue callout bubble v2 |
| particle.png | [link](https://github.com/pietrosaveri/CTRL-V2025/blob/main/CTRL-V2025Source/Assets/Sprites/Effects/particle.png) | Generic particle sprite |
| firewall_black.png | [link](https://github.com/pietrosaveri/CTRL-V2025/blob/main/CTRL-V2025Source/Assets/Sprites/Effects/firewall_black.png) | Firewall effect texture |
| pixelation.png | [link](https://github.com/pietrosaveri/CTRL-V2025/blob/main/CTRL-V2025Source/Assets/Sprites/Effects/pixelation.png) | Pixelation effect texture |
| MovementParticles.png | [link](https://github.com/pietrosaveri/CTRL-V2025/blob/main/CTRL-V2025Source/Assets/Sprites/Particles/MovementParticles.png) | Movement dust particle sprite |
| BlueNoise64Magnified.png | [link](https://github.com/pietrosaveri/CTRL-V2025/blob/main/CTRL-V2025Source/Assets/Sprites/Environment/BlueNoise64Magnified.png) | Blue noise texture (shader use) |
| GlitchEffectImg.jpg | [link](https://github.com/pietrosaveri/CTRL-V2025/blob/main/CTRL-V2025Source/Assets/Sprites/VFX/Glitch/GlitchEffectImg.jpg) | Glitch overlay texture |

---

## Sprites — UI

| File | Link | Description |
|---|---|---|
| Splash_screen.png | [link](https://github.com/pietrosaveri/CTRL-V2025/blob/main/CTRL-V2025Source/Assets/Sprites/Start/Splash_screen.png) | Main menu splash screen |
| Start_Button.png | [link](https://github.com/pietrosaveri/CTRL-V2025/blob/main/CTRL-V2025Source/Assets/Sprites/Start/Start_Button.png) | Start button |
| Credits_Button.png | [link](https://github.com/pietrosaveri/CTRL-V2025/blob/main/CTRL-V2025Source/Assets/Sprites/Start/Credits_Button.png) | Credits button |
| Settings_Button.png | [link](https://github.com/pietrosaveri/CTRL-V2025/blob/main/CTRL-V2025Source/Assets/Sprites/Start/Settings_Button.png) | Settings button |
| Close_Button.png | [link](https://github.com/pietrosaveri/CTRL-V2025/blob/main/CTRL-V2025Source/Assets/Sprites/Start/Close_Button.png) | Close/quit button |
| Credits_Screen.png | [link](https://github.com/pietrosaveri/CTRL-V2025/blob/main/CTRL-V2025Source/Assets/Sprites/Start/Credits_Screen.png) | Credits panel image |
| CTRLCPress.png | [link](https://github.com/pietrosaveri/CTRL-V2025/blob/main/CTRL-V2025Source/Assets/UI/Sprites/Abilities/CTRLCPress.png) | HUD icon — CTRL+C |
| CTRLVPress.png | [link](https://github.com/pietrosaveri/CTRL-V2025/blob/main/CTRL-V2025Source/Assets/UI/Sprites/Abilities/CTRLVPress.png) | HUD icon — CTRL+V |
| CTRLXPress.png | [link](https://github.com/pietrosaveri/CTRL-V2025/blob/main/CTRL-V2025Source/Assets/UI/Sprites/Abilities/CTRLXPress.png) | HUD icon — CTRL+X |
| CTRLZPress.png | [link](https://github.com/pietrosaveri/CTRL-V2025/blob/main/CTRL-V2025Source/Assets/UI/Sprites/Abilities/CTRLZPress.png) | HUD icon — CTRL+Z |
| CTRLFPress.png | [link](https://github.com/pietrosaveri/CTRL-V2025/blob/main/CTRL-V2025Source/Assets/UI/Sprites/Abilities/CTRLFPress.png) | HUD icon — CTRL+F |
| ClipBoard.png | [link](https://github.com/pietrosaveri/CTRL-V2025/blob/main/CTRL-V2025Source/Assets/UI/Sprites/ClipBoard/ClipBoard.png) | Clipboard UI panel |
| RamBar.png | [link](https://github.com/pietrosaveri/CTRL-V2025/blob/main/CTRL-V2025Source/Assets/UI/Sprites/RAM/RamBar.png) | RAM bar fill sprite |
| RamOverload.png | [link](https://github.com/pietrosaveri/CTRL-V2025/blob/main/CTRL-V2025Source/Assets/UI/Sprites/RAM/RamOverload.png) | RAM overload warning sprite |
| UIWires.png | [link](https://github.com/pietrosaveri/CTRL-V2025/blob/main/CTRL-V2025Source/Assets/UI/Sprites/Wires/UIWires.png) | HUD wire decoration |
| UIWires2.png | [link](https://github.com/pietrosaveri/CTRL-V2025/blob/main/CTRL-V2025Source/Assets/UI/Sprites/Wires/UIWires2.png) | HUD wire decoration v2 |
| boot.png (level icon) | [link](https://github.com/pietrosaveri/CTRL-V2025/blob/main/CTRL-V2025Source/Assets/UI/LevelImgs/boot.png) | Level select — Boot icon |
| core.png (level icon) | [link](https://github.com/pietrosaveri/CTRL-V2025/blob/main/CTRL-V2025Source/Assets/UI/LevelImgs/core.png) | Level select — Core icon |
| filesystem.png (level icon) | [link](https://github.com/pietrosaveri/CTRL-V2025/blob/main/CTRL-V2025Source/Assets/UI/LevelImgs/filesystem.png) | Level select — FileSys icon |
| GPU.png (level icon) | [link](https://github.com/pietrosaveri/CTRL-V2025/blob/main/CTRL-V2025Source/Assets/UI/LevelImgs/GPU.png) | Level select — GPU icon |

---

## Sprites — Cutscenes

| File | Link | Description |
|---|---|---|
| 1desktop.png | [link](https://github.com/pietrosaveri/CTRL-V2025/blob/main/CTRL-V2025Source/Assets/UI/CutsceneImgs/Lv1/1desktop.png) | Lv1 cutscene — desktop view |
| 2DownloadProgramma.png | [link](https://github.com/pietrosaveri/CTRL-V2025/blob/main/CTRL-V2025Source/Assets/UI/CutsceneImgs/Lv1/2DownloadProgramma.png) | Lv1 cutscene — download |
| 3Glitching.png | [link](https://github.com/pietrosaveri/CTRL-V2025/blob/main/CTRL-V2025Source/Assets/UI/CutsceneImgs/Lv1/3Glitching.png) | Lv1 cutscene — computer glitching |
| 4ComputerInfettato.png | [link](https://github.com/pietrosaveri/CTRL-V2025/blob/main/CTRL-V2025Source/Assets/UI/CutsceneImgs/Lv1/4ComputerInfettato.png) | Lv1 cutscene — infected computer |
| 5InstallSoftware.png | [link](https://github.com/pietrosaveri/CTRL-V2025/blob/main/CTRL-V2025Source/Assets/UI/CutsceneImgs/Lv1/5InstallSoftware.png) | Lv1 cutscene — install antivirus |
| lv2_ending.png | [link](https://github.com/pietrosaveri/CTRL-V2025/blob/main/CTRL-V2025Source/Assets/UI/CutsceneImgs/Lv2/lv2_ending.png) | Lv2 ending cutscene |
| lv3_1.png | [link](https://github.com/pietrosaveri/CTRL-V2025/blob/main/CTRL-V2025Source/Assets/UI/CutsceneImgs/Lv3/lv3_1.png) | Lv3 cutscene |
| lv4.png | [link](https://github.com/pietrosaveri/CTRL-V2025/blob/main/CTRL-V2025Source/Assets/UI/CutsceneImgs/Lv4/lv4.png) | Lv4 cutscene |
| CTRLV.png (ending) | [link](https://github.com/pietrosaveri/CTRL-V2025/blob/main/CTRL-V2025Source/Assets/UI/CutsceneImgs/Ending/CTRLV.png) | Ending — CTRL-V logo |
| CTRLVIRUS.png | [link](https://github.com/pietrosaveri/CTRL-V2025/blob/main/CTRL-V2025Source/Assets/UI/CutsceneImgs/Ending/CTRLVIRUS.png) | Ending — CTRL-VIRUS reveal |
| CTRLV_EndThankYou.png | [link](https://github.com/pietrosaveri/CTRL-V2025/blob/main/CTRL-V2025Source/Assets/UI/CutsceneImgs/Ending/CTRLV_EndThankYou.png) | Ending — thank you screen |
| FinalLogo1.png | [link](https://github.com/pietrosaveri/CTRL-V2025/blob/main/CTRL-V2025Source/Assets/UI/CutsceneImgs/Ending/FinalLogo1.png) | Ending credits logo 1 |
| FinalLogo2.png | [link](https://github.com/pietrosaveri/CTRL-V2025/blob/main/CTRL-V2025Source/Assets/UI/CutsceneImgs/Ending/FinalLogo2.png) | Ending credits logo 2 |
| final.png | [link](https://github.com/pietrosaveri/CTRL-V2025/blob/main/CTRL-V2025Source/Assets/UI/CutsceneImgs/Ending/final.png) | Final ending frame |
| CTRLV_FinalEnd.mp4 | [link](https://github.com/pietrosaveri/CTRL-V2025/blob/main/CTRL-V2025Source/Assets/UI/CutsceneImgs/Ending/CTRLV_FinalEnd.mp4) | Final ending video |
| output_unity.mp4 | [link](https://github.com/pietrosaveri/CTRL-V2025/blob/main/CTRL-V2025Source/Assets/UI/CutsceneImgs/Ending/output_unity.mp4) | Rendered Unity video (ending) |

---

## Sounds & Music

### Custom / Game-specific

| File | Link | Description |
|---|---|---|
| Explosion.mp3 | [link](https://github.com/pietrosaveri/CTRL-V2025/blob/main/CTRL-V2025Source/Assets/Sounds/Explosion.mp3) | Explosion sound effect |
| FinalBossSound.mp3 | [link](https://github.com/pietrosaveri/CTRL-V2025/blob/main/CTRL-V2025Source/Assets/Sounds/FinalBossSound.mp3) | Final boss music/SFX |
| pasteSoundEffect.mp3 | [link](https://github.com/pietrosaveri/CTRL-V2025/blob/main/CTRL-V2025Source/Assets/Sounds/pasteSoundEffect.mp3) | CTRL+V paste sound |
| death.mp3 | [link](https://github.com/pietrosaveri/CTRL-V2025/blob/main/CTRL-V2025Source/Assets/Sounds/player_movement_samples/death.mp3) | Player death sound |
| Old/LevelMusic.mp3 | [link](https://github.com/pietrosaveri/CTRL-V2025/blob/main/CTRL-V2025Source/Assets/Sounds/Old/LevelMusic.mp3) | Legacy level background music |
| Old/MenuMusic.wav | [link](https://github.com/pietrosaveri/CTRL-V2025/blob/main/CTRL-V2025Source/Assets/Sounds/Old/MenuMusic.wav) | Legacy menu music |

### Player Movement SFX (from OpenGameArt pack)

| File | Link | Description |
|---|---|---|
| 03_Step_grass_03.wav | [link](https://github.com/pietrosaveri/CTRL-V2025/blob/main/CTRL-V2025Source/Assets/Sounds/player_movement_samples/03_Step_grass_03.wav) | Footstep — grass |
| 08_Step_rock_02.wav | [link](https://github.com/pietrosaveri/CTRL-V2025/blob/main/CTRL-V2025Source/Assets/Sounds/player_movement_samples/08_Step_rock_02.wav) | Footstep — rock |
| 12_Step_wood_03.wav | [link](https://github.com/pietrosaveri/CTRL-V2025/blob/main/CTRL-V2025Source/Assets/Sounds/player_movement_samples/12_Step_wood_03.wav) | Footstep — wood |
| 14_Step_water_02.wav | [link](https://github.com/pietrosaveri/CTRL-V2025/blob/main/CTRL-V2025Source/Assets/Sounds/player_movement_samples/14_Step_water_02.wav) | Footstep — water |
| 26_Swim_Submerged_02.wav | [link](https://github.com/pietrosaveri/CTRL-V2025/blob/main/CTRL-V2025Source/Assets/Sounds/player_movement_samples/26_Swim_Submerged_02.wav) | Swimming submerged |
| 30_Jump_03.wav | [link](https://github.com/pietrosaveri/CTRL-V2025/blob/main/CTRL-V2025Source/Assets/Sounds/player_movement_samples/30_Jump_03.wav) | Jump sound |
| 42_Cling_climb_03.wav | [link](https://github.com/pietrosaveri/CTRL-V2025/blob/main/CTRL-V2025Source/Assets/Sounds/player_movement_samples/42_Cling_climb_03.wav) | Wall cling / climb |
| 45_Landing_01.wav | [link](https://github.com/pietrosaveri/CTRL-V2025/blob/main/CTRL-V2025Source/Assets/Sounds/player_movement_samples/45_Landing_01.wav) | Landing |
| 52_Dive_02.wav | [link](https://github.com/pietrosaveri/CTRL-V2025/blob/main/CTRL-V2025Source/Assets/Sounds/player_movement_samples/52_Dive_02.wav) | Dive |
| 56_Attack_03.wav | [link](https://github.com/pietrosaveri/CTRL-V2025/blob/main/CTRL-V2025Source/Assets/Sounds/player_movement_samples/56_Attack_03.wav) | Attack |
| 61_Hit_03.wav | [link](https://github.com/pietrosaveri/CTRL-V2025/blob/main/CTRL-V2025Source/Assets/Sounds/player_movement_samples/61_Hit_03.wav) | Hit received |
| 88_Teleport_02.wav | [link](https://github.com/pietrosaveri/CTRL-V2025/blob/main/CTRL-V2025Source/Assets/Sounds/player_movement_samples/88_Teleport_02.wav) | Teleport / paste ability |

### NOX SOUND — Voices Essentials (folder)

All male voice SFX (hit, jump, land, pain, expressions, throat clearing) live under:
[Assets/Sounds/Essentials_Series_NOX_SOUND/](https://github.com/pietrosaveri/CTRL-V2025/tree/main/CTRL-V2025Source/Assets/Sounds/Essentials_Series_NOX_SOUND)

Sub-categories: `Voice_Male_Expressions`, `Voice_Male_Hit`, `Voice_Male_Jump&Land`, `Voice_Male_Pain`, `Voice_Male_Throat_Cleaning` — two voice variants (V1/V2), mono WAV files.

### Tarodev 2D Controller Audio

| File | Link | Description |
|---|---|---|
| Splat 1.wav | [link](https://github.com/pietrosaveri/CTRL-V2025/blob/main/CTRL-V2025Source/Assets/Tarodev%202D%20Controller/Audio/Splat%201.wav) | Landing splat sound 1 |
| Splat 2.wav | [link](https://github.com/pietrosaveri/CTRL-V2025/blob/main/CTRL-V2025Source/Assets/Tarodev%202D%20Controller/Audio/Splat%202.wav) | Landing splat sound 2 |
| Splat 3.wav | [link](https://github.com/pietrosaveri/CTRL-V2025/blob/main/CTRL-V2025Source/Assets/Tarodev%202D%20Controller/Audio/Splat%203.wav) | Landing splat sound 3 |

---

## Animations & Controllers

| File | Link | Description |
|---|---|---|
| Visual.controller | [link](https://github.com/pietrosaveri/CTRL-V2025/blob/main/CTRL-V2025Source/Assets/Sprites/Character/Animations/Visual.controller) | Player body animator |
| VisualArm.controller | [link](https://github.com/pietrosaveri/CTRL-V2025/blob/main/CTRL-V2025Source/Assets/Sprites/Character/Animations/VisualArm.controller) | Player arm animator |
| ScannerAnim.controller | [link](https://github.com/pietrosaveri/CTRL-V2025/blob/main/CTRL-V2025Source/Assets/Sprites/Character/Animations/ScannerAnim.controller) | Scanner aura animator |
| Idle_Body.anim | [link](https://github.com/pietrosaveri/CTRL-V2025/blob/main/CTRL-V2025Source/Assets/Sprites/Character/Animations/Idle_Body.anim) | Player idle body animation |
| Idle_Arm.anim | [link](https://github.com/pietrosaveri/CTRL-V2025/blob/main/CTRL-V2025Source/Assets/Sprites/Character/Animations/Idle_Arm.anim) | Player idle arm animation |
| Run_Body.anim | [link](https://github.com/pietrosaveri/CTRL-V2025/blob/main/CTRL-V2025Source/Assets/Sprites/Character/Animations/Run_Body.anim) | Player run body animation |
| Run_Arm.anim | [link](https://github.com/pietrosaveri/CTRL-V2025/blob/main/CTRL-V2025Source/Assets/Sprites/Character/Animations/Run_Arm.anim) | Player run arm animation |
| Walk.anim | [link](https://github.com/pietrosaveri/CTRL-V2025/blob/main/CTRL-V2025Source/Assets/Sprites/Character/Animations/Walk.anim) | Player walk animation |
| Jump_Body.anim | [link](https://github.com/pietrosaveri/CTRL-V2025/blob/main/CTRL-V2025Source/Assets/Sprites/Character/Jump_Body.anim) | Player jump body |
| Jump_Arm.anim | [link](https://github.com/pietrosaveri/CTRL-V2025/blob/main/CTRL-V2025Source/Assets/Sprites/Character/Jump_Arm.anim) | Player jump arm |
| Fall_Body.anim | [link](https://github.com/pietrosaveri/CTRL-V2025/blob/main/CTRL-V2025Source/Assets/Sprites/Character/Fall_Body.anim) | Player fall body |
| Fall_Arm.anim | [link](https://github.com/pietrosaveri/CTRL-V2025/blob/main/CTRL-V2025Source/Assets/Sprites/Character/Fall_Arm.anim) | Player fall arm |
| Land_Body.anim | [link](https://github.com/pietrosaveri/CTRL-V2025/blob/main/CTRL-V2025Source/Assets/Sprites/Character/Land_Body.anim) | Player land body |
| Land_Arm.anim | [link](https://github.com/pietrosaveri/CTRL-V2025/blob/main/CTRL-V2025Source/Assets/Sprites/Character/Land_Arm.anim) | Player land arm |
| Scanner.anim | [link](https://github.com/pietrosaveri/CTRL-V2025/blob/main/CTRL-V2025Source/Assets/Sprites/Character/Animations/Scanner.anim) | Scanner aura animation |
| virus.controller | [link](https://github.com/pietrosaveri/CTRL-V2025/blob/main/CTRL-V2025Source/Assets/Sprites/Enemies/virus.controller) | Virus enemy animator |
| virus.anim | [link](https://github.com/pietrosaveri/CTRL-V2025/blob/main/CTRL-V2025Source/Assets/Sprites/Enemies/virus.anim) | Virus enemy animation |
| deadpixel.anim | [link](https://github.com/pietrosaveri/CTRL-V2025/blob/main/CTRL-V2025Source/Assets/Sprites/Enemies/DeadPixel/deadpixel.anim) | DeadPixel enemy animation |
| deadpixel_wings.anim | [link](https://github.com/pietrosaveri/CTRL-V2025/blob/main/CTRL-V2025Source/Assets/Sprites/Enemies/DeadPixel/deadpixel_wings.anim) | DeadPixel wings flap |
| purification.anim | [link](https://github.com/pietrosaveri/CTRL-V2025/blob/main/CTRL-V2025Source/Assets/Sprites/Enemies/DeadPixel/purification.anim) | Purification/death animation |
| lampy.anim | [link](https://github.com/pietrosaveri/CTRL-V2025/blob/main/CTRL-V2025Source/Assets/Sprites/Enemies/Lampy/lampy.anim) | Lampy head animation |
| lampy_base.anim | [link](https://github.com/pietrosaveri/CTRL-V2025/blob/main/CTRL-V2025Source/Assets/Sprites/Enemies/Lampy/lampy_base.anim) | Lampy base animation |
| trojan.anim | [link](https://github.com/pietrosaveri/CTRL-V2025/blob/main/CTRL-V2025Source/Assets/Sprites/Enemies/Trojan/trojan.anim) | Trojan body animation |
| trojan_core.anim | [link](https://github.com/pietrosaveri/CTRL-V2025/blob/main/CTRL-V2025Source/Assets/Sprites/Enemies/Trojan/trojan_core.anim) | Trojan core animation |
| trojan_filesys.anim | [link](https://github.com/pietrosaveri/CTRL-V2025/blob/main/CTRL-V2025Source/Assets/Sprites/Enemies/Trojan/trojan_filesys.anim) | Trojan filesys animation |
| trojan_gpu.anim | [link](https://github.com/pietrosaveri/CTRL-V2025/blob/main/CTRL-V2025Source/Assets/Sprites/Enemies/Trojan/trojan_gpu.anim) | Trojan GPU animation |
| fan.anim | [link](https://github.com/pietrosaveri/CTRL-V2025/blob/main/CTRL-V2025Source/Assets/Sprites/Environment/fan.anim) | Fan spin animation |
| checkpoint_on.anim | [link](https://github.com/pietrosaveri/CTRL-V2025/blob/main/CTRL-V2025Source/Assets/Sprites/Environment/Checkpoint/checkpoint_on.anim) | Checkpoint activated anim |
| checkpoint_off.anim | [link](https://github.com/pietrosaveri/CTRL-V2025/blob/main/CTRL-V2025Source/Assets/Sprites/Environment/Checkpoint/checkpoint_off.anim) | Checkpoint idle anim |
| door.anim | [link](https://github.com/pietrosaveri/CTRL-V2025/blob/main/CTRL-V2025Source/Assets/Sprites/Environment/Door/door.anim) | Door opening animation |
| laser_beam.anim | [link](https://github.com/pietrosaveri/CTRL-V2025/blob/main/CTRL-V2025Source/Assets/Sprites/Environment/Laser/laser_beam.anim) | Laser beam flicker |
| laser_start.anim | [link](https://github.com/pietrosaveri/CTRL-V2025/blob/main/CTRL-V2025Source/Assets/Sprites/Environment/Laser/laser_start.anim) | Laser startup animation |
| Detect.anim / Detect2.anim | [link](https://github.com/pietrosaveri/CTRL-V2025/blob/main/CTRL-V2025Source/Assets/Sprites/Enemies/Detect.anim) | Enemy detection alert animations |
| Idle.anim / Idle2.anim | [link](https://github.com/pietrosaveri/CTRL-V2025/blob/main/CTRL-V2025Source/Assets/Sprites/Enemies/Idle.anim) | Enemy idle animations |
| RamOverload.anim | [link](https://github.com/pietrosaveri/CTRL-V2025/blob/main/CTRL-V2025Source/Assets/UI/Sprites/RAM/RamOverload.anim) | RAM overload pulse animation |
| falling_core_active.anim | [link](https://github.com/pietrosaveri/CTRL-V2025/blob/main/CTRL-V2025Source/Assets/falling_core_active.anim) | Falling core platform active state |
| falling_core_idle.anim | [link](https://github.com/pietrosaveri/CTRL-V2025/blob/main/CTRL-V2025Source/Assets/falling_core_idle.anim) | Falling core platform idle state |
| falling_gpu_active.anim | [link](https://github.com/pietrosaveri/CTRL-V2025/blob/main/CTRL-V2025Source/Assets/falling_gpu_active.anim) | Falling GPU platform active state |
| falling_gpu_idle.anim | [link](https://github.com/pietrosaveri/CTRL-V2025/blob/main/CTRL-V2025Source/Assets/falling_gpu_idle.anim) | Falling GPU platform idle state |
| laser_idle.anim | [link](https://github.com/pietrosaveri/CTRL-V2025/blob/main/CTRL-V2025Source/Assets/laser_idle.anim) | Laser idle state |

---

## Shaders & Materials

| File | Link | Description |
|---|---|---|
| GlitchEffectShader.shader | [link](https://github.com/pietrosaveri/CTRL-V2025/blob/main/CTRL-V2025Source/Assets/Sprites/VFX/Glitch/GlitchEffectShader.shader) | Glitch screen effect shader |
| GlitchEffectMaterial.mat | [link](https://github.com/pietrosaveri/CTRL-V2025/blob/main/CTRL-V2025Source/Assets/Sprites/VFX/Glitch/GlitchEffectMaterial.mat) | Glitch material |
| LedRGBShader.shader | [link](https://github.com/pietrosaveri/CTRL-V2025/blob/main/CTRL-V2025Source/Assets/Sprites/VFX/RGB/LedRGBShader.shader) | RGB LED glow shader |
| LedRGBMaterial.mat | [link](https://github.com/pietrosaveri/CTRL-V2025/blob/main/CTRL-V2025Source/Assets/Sprites/VFX/RGB/LedRGBMaterial.mat) | RGB LED material |
| SpriteHologramShader.shader | [link](https://github.com/pietrosaveri/CTRL-V2025/blob/main/CTRL-V2025Source/Assets/Sprites/Environment/SpriteHologramShader.shader) | Hologram sprite effect shader |
| Holographic.shadergraph | [link](https://github.com/pietrosaveri/CTRL-V2025/blob/main/CTRL-V2025Source/Assets/Sprites/Environment/Holographic.shadergraph) | Holographic shader graph |
| Firewall.mat | [link](https://github.com/pietrosaveri/CTRL-V2025/blob/main/CTRL-V2025Source/Assets/Sprites/Effects/Firewall.mat) | Firewall wall material |
| Particle.mat | [link](https://github.com/pietrosaveri/CTRL-V2025/blob/main/CTRL-V2025Source/Assets/Sprites/Effects/Particle.mat) | Particle system material |
| MovementParticles.mat | [link](https://github.com/pietrosaveri/CTRL-V2025/blob/main/CTRL-V2025Source/Assets/Sprites/Particles/MovementParticles.mat) | Movement dust particle material |
| Holographic.mat (TMP) | [link](https://github.com/pietrosaveri/CTRL-V2025/blob/main/CTRL-V2025Source/Assets/TextMesh%20Pro/Resources/Holographic.mat) | Holographic text material |

---

## Fonts

| File | Link | Description |
|---|---|---|
| LiberationSans.ttf | [link](https://github.com/pietrosaveri/CTRL-V2025/blob/main/CTRL-V2025Source/Assets/TextMesh%20Pro/Fonts/LiberationSans.ttf) | Liberation Sans font |
| PixelifySans-VariableFont_wght.ttf | [link](https://github.com/pietrosaveri/CTRL-V2025/blob/main/CTRL-V2025Source/Assets/TextMesh%20Pro/Resources/Fonts%20%26%20Materials/PixelifySans-VariableFont_wght.ttf) | Pixelify Sans — pixel-style UI font |

---

## Input

| File | Link | Description |
|---|---|---|
| InputSystem_Actions.inputactions | [link](https://github.com/pietrosaveri/CTRL-V2025/blob/main/CTRL-V2025Source/Assets/InputSystem_Actions.inputactions) | Unity Input System action map |
