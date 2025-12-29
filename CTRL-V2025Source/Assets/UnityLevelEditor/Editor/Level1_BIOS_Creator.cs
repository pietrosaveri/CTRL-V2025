#if UNITY_EDITOR
using UnityEngine;
using UnityEditor;
using System.Collections.Generic;
using UnityLevelEditor.Data;
using UnityLevelEditor.Databases;

namespace UnityLevelEditor.Editor
{
    /// <summary>
    /// Creates Level 1: BIOS/BOOT - Comprehensive Tutorial Level (20 minutes gameplay)
    /// 
    /// LEVEL STRUCTURE:
    /// ================
    /// Section 1 (x:-15 to 60)    - MOVEMENT TUTORIAL: Walk, jump, navigate platforms
    /// Section 2 (x:60 to 150)    - COPY TUTORIAL: Learn CTRL-C mechanic
    /// Section 3 (x:150 to 260)   - PASTE TUTORIAL: Learn CTRL-V mechanic  
    /// Section 4 (x:260 to 360)   - ROPE INTRODUCTION: Vertical traversal
    /// Section 5 (x:360 to 460)   - FAN INTRODUCTION: Air boost mechanic
    /// Section 6 (x:460 to 560)   - BUG ENEMY: Enemy that disables abilities
    /// Section 7 (x:560 to 660)   - VIRUS ENEMY: Instant-kill enemy
    /// Section 8 (x:660 to 815)   - FINAL CHALLENGE: All mechanics combined
    /// 
    /// Total Length: ~830 units (approx 20 min gameplay)
    /// 
    /// Based on GameDesignDocument.md:
    /// - Copy (CTRL-C): Copy closest highlighted object
    /// - Paste (CTRL-V): Place copied object in defined areas
    /// - Bug: Attaches to player, disables abilities until shaken off
    /// - Virus: Instant kill on contact
    /// - Rope: Used for climbing and swinging
    /// - Fan: Pushes player upward
    /// </summary>
    public static class Level1_BIOS_Creator
    {
        // Tile IDs - These must match your TileDatabase
        private const string GROUND_TILE = "boot_tile";
        private const string BG_TILE = "boot_bg";
        
        [MenuItem("Tools/Level Editor/Create Levels/Level 1 - BIOS Tutorial (20 min)", false, 400)]
        public static void CreateLevel1()
        {
            var path = EditorUtility.SaveFilePanelInProject(
                "Save Level 1 - BIOS",
                "Level1_BIOS",
                "asset",
                "Choose where to save Level 1");

            if (string.IsNullOrEmpty(path))
                return;

            var levelData = ScriptableObject.CreateInstance<LevelData>();
            
            // ═══════════════════════════════════════════════════════════════════════════
            // LEVEL METADATA
            // ═══════════════════════════════════════════════════════════════════════════
            levelData.levelId = "level_01_bios";
            levelData.levelName = "Level 1: BIOS - System Boot";
            levelData.description = 
                "Welcome to CTRL-V! Navigate through the BIOS boot sequence.\n\n" +
                "Learn the basics:\n" +
                "• Movement and jumping\n" +
                "• CTRL-C (Copy) - Copy objects to your clipboard\n" +
                "• CTRL-V (Paste) - Place copied objects\n" +
                "• Use Ropes to climb\n" +
                "• Use Fans to boost upward\n" +
                "• Avoid Bugs (they disable your abilities!)\n" +
                "• Avoid Viruses (instant death!)";

            // ═══════════════════════════════════════════════════════════════════════════
            // PLAYER SPAWN - Start at the left side
            // ═══════════════════════════════════════════════════════════════════════════
            levelData.playerSpawn = new PlayerSpawnData
            {
                hasCustomSpawn = true,
                spawnPosition = new Vector3(-12f, 3f, 0f),
                spawnRotation = Vector3.zero,
                facingRight = true,
                playerTag = "Player",
                playerObjectName = "Player"
            };

            // ═══════════════════════════════════════════════════════════════════════════
            // CAMERA CONFIG - Bounds for the entire level (~830 units)
            // ═══════════════════════════════════════════════════════════════════════════
            levelData.cameraConfig = new CameraConfigData
            {
                useBounds = true,
                boundsMin = new Vector2(-18f, -15f),
                boundsMax = new Vector2(830f, 40f),
                setOrthographicSize = false,
                orthographicSize = 14.28f,
                followPlayer = true,
                cameraTag = "MainCamera",
                confinerObjectName = "Camera Confiner",
                confinerOffset = Vector2.zero
            };

            // Initialize lists
            levelData.prefabObjects = new List<LevelObjectData>();
            levelData.tilemapLayers = new List<TileLayerData>();
            levelData.platforms = new List<PlatformData>();

            // ═══════════════════════════════════════════════════════════════════════════
            // BUILD ALL 8 SECTIONS (Total: ~830 units, ~20 min gameplay)
            // ═══════════════════════════════════════════════════════════════════════════
            BuildSection1_Movement(levelData);       // x: -15 to 60   (Movement Tutorial)
            BuildSection2_Copy(levelData);           // x: 60 to 150   (CTRL-C Tutorial)
            BuildSection3_Paste(levelData);          // x: 150 to 260  (CTRL-V Tutorial)
            BuildSection4_Rope(levelData);           // x: 260 to 360  (Rope Introduction)
            BuildSection5_Fan(levelData);            // x: 360 to 460  (Fan Introduction)
            BuildSection6_Bug(levelData);            // x: 460 to 560  (Bug Enemy)
            BuildSection7_Virus(levelData);          // x: 560 to 660  (Virus Enemy)
            BuildSection8_FinalChallenge(levelData); // x: 660 to 815  (All Combined)

            // ═══════════════════════════════════════════════════════════════════════════
            // TILEMAP LAYERS CONFIGURATION
            // ═══════════════════════════════════════════════════════════════════════════
            var groundLayer = new TileLayerData
            {
                tilemapId = "Ground",
                displayName = "Ground",
                sortingLayerName = "Default",
                sortingOrder = 0,
                tiles = new List<TilePlacementData>()
            };
            levelData.tilemapLayers.Add(groundLayer);

            var bgLayer = new TileLayerData
            {
                tilemapId = "Background",
                displayName = "Background",
                sortingLayerName = "Background",
                sortingOrder = -10,
                tiles = new List<TilePlacementData>()
            };
            levelData.tilemapLayers.Add(bgLayer);

            // ═══════════════════════════════════════════════════════════════════════════
            // SAVE THE ASSET
            // ═══════════════════════════════════════════════════════════════════════════
            AssetDatabase.CreateAsset(levelData, path);
            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();

            // Count statistics
            int checkpoints = 0, fans = 0, ropes = 0, bugs = 0, viruses = 0, boxes = 0;
            foreach (var obj in levelData.prefabObjects)
            {
                if (obj.prefabId.Contains("Checkpoint")) checkpoints++;
                else if (obj.prefabId.Contains("Fan")) fans++;
                else if (obj.prefabId.Contains("Rope")) ropes++;
                else if (obj.prefabId.Contains("Bug")) bugs++;
                else if (obj.prefabId.Contains("Virus")) viruses++;
                else if (obj.prefabId.Contains("Box")) boxes++;
            }

            Debug.Log($"[Level1 Creator] ═══════════════════════════════════════════════════");
            Debug.Log($"[Level1 Creator] Created Level 1 - BIOS Tutorial (20 min) at: {path}");
            Debug.Log($"[Level1 Creator] ═══════════════════════════════════════════════════");
            Debug.Log($"[Level1 Creator] Level Statistics:");
            Debug.Log($"  - Total Length: ~830 units");
            Debug.Log($"  - Estimated Playtime: 20 minutes");
            Debug.Log($"  - Sections: 8");
            Debug.Log($"[Level1 Creator] Objects:");
            Debug.Log($"  - {levelData.prefabObjects.Count} prefab objects total");
            Debug.Log($"  - {levelData.platforms.Count} auto-generated platforms");
            Debug.Log($"  - Checkpoints: {checkpoints}");
            Debug.Log($"  - Fans: {fans}");
            Debug.Log($"  - Ropes: {ropes}");
            Debug.Log($"  - Bugs: {bugs}");
            Debug.Log($"  - Viruses: {viruses}");
            Debug.Log($"  - Copyable Boxes: {boxes}");
            
            Selection.activeObject = levelData;
            EditorGUIUtility.PingObject(levelData);
            
            EditorUtility.DisplayDialog("Level 1 Created (20 min gameplay)",
                $"Level 1 - BIOS Tutorial has been created!\n\n" +
                $"Level Length: ~830 units\n" +
                $"Estimated Playtime: 20 minutes\n" +
                $"Sections: 8\n" +
                $"Prefabs: {levelData.prefabObjects.Count}\n" +
                $"Platforms: {levelData.platforms.Count}\n\n" +
                "SECTION BREAKDOWN:\n" +
                "1. Movement Tutorial (x:-15 to 60)\n" +
                "2. Copy Tutorial (x:60 to 150)\n" +
                "3. Paste Tutorial (x:150 to 260)\n" +
                "4. Rope Introduction (x:260 to 360)\n" +
                "5. Fan Introduction (x:360 to 460)\n" +
                "6. Bug Enemy (x:460 to 560)\n" +
                "7. Virus Enemy (x:560 to 660)\n" +
                "8. Final Challenge (x:660 to 815)\n\n" +
                "Next steps:\n" +
                "1. Open Tools → Level Builder\n" +
                "2. Assign all databases and level data\n" +
                "3. Enable 'Build Tilemaps'\n" +
                "4. Click Build Level",
                "OK");
        }

        // ═══════════════════════════════════════════════════════════════════════════════
        // SECTION 1: MOVEMENT TUTORIAL (x: -15 to 60)
        // Teaches: Walking, Jumping, Basic Platforming
        // Estimated time: 2-3 minutes
        // ═══════════════════════════════════════════════════════════════════════════════
        private static void BuildSection1_Movement(LevelData level)
        {
            // ─────────────────────────────────────────────────────────────
            // Starting Area (x: -15 to 5)
            // Safe zone to learn walking
            // ─────────────────────────────────────────────────────────────
            AddPlatform(level, -15, 0, 25, 3);  // Main starting ground
            AddPrefab(level, "Checkpoint", -12f, 2f, "CP_Start");
            
            // ─────────────────────────────────────────────────────────────
            // First Jumps (x: 5 to 25)
            // Small gaps to learn jumping
            // ─────────────────────────────────────────────────────────────
            AddPlatform(level, 12, 0, 10, 3);   // First platform (small gap)
            AddPlatform(level, 25, 0, 12, 3);   // Second platform (medium gap)
            
            // ─────────────────────────────────────────────────────────────
            // Ascending Platforms (x: 25 to 45)
            // Learn to jump to higher platforms
            // ─────────────────────────────────────────────────────────────
            AddPlatform(level, 38, 2, 8, 2);    // Slightly higher
            AddPlatform(level, 48, 4, 8, 2);    // Even higher
            AddPrefab(level, "Checkpoint", 50f, 6f, "CP_Movement_Mid");
            
            // ─────────────────────────────────────────────────────────────
            // Descending + Transition (x: 45 to 60)
            // Practice controlled falling, transition to next section
            // ─────────────────────────────────────────────────────────────
            AddPlatform(level, 55, 2, 10, 2);   // Lower platform
            AddPlatform(level, 58, 0, 8, 3);    // Ground level exit
        }

        // ═══════════════════════════════════════════════════════════════════════════════
        // SECTION 2: COPY TUTORIAL (x: 60 to 150)
        // Teaches: CTRL-C mechanic - how to copy objects
        // Estimated time: 3-4 minutes
        // ═══════════════════════════════════════════════════════════════════════════════
        private static void BuildSection2_Copy(LevelData level)
        {
            // ─────────────────────────────────────────────────────────────
            // Copy Introduction Zone (x: 60 to 85)
            // First copyable box - player learns CTRL-C
            // ─────────────────────────────────────────────────────────────
            AddPlatform(level, 65, 0, 25, 3);   // Main platform
            AddPrefab(level, "Checkpoint", 68f, 2f, "CP_Copy_Start");
            
            // Tutorial boxes - prominently placed
            AddPrefab(level, "BoxBlue", 78f, 2f, "Box_Copy_Intro_01");
            AddPrefab(level, "BoxBlue", 82f, 2f, "Box_Copy_Intro_02");
            
            // ─────────────────────────────────────────────────────────────
            // Copy Practice Area (x: 85 to 115)
            // Multiple boxes to practice copying
            // ─────────────────────────────────────────────────────────────
            AddPlatform(level, 92, 0, 15, 3);   // Platform with boxes
            AddPrefab(level, "BoxBlue", 95f, 2f, "Box_Copy_Practice_01");
            AddPrefab(level, "BoxRed", 100f, 2f, "Box_Copy_Practice_02");
            
            AddPlatform(level, 110, 2, 12, 2);  // Elevated platform
            AddPrefab(level, "BoxBlue", 115f, 4f, "Box_Copy_Practice_03");
            AddPrefab(level, "Checkpoint", 118f, 4f, "CP_Copy_Mid");
            
            // ─────────────────────────────────────────────────────────────
            // Copy Mastery (x: 115 to 150)
            // Boxes at different heights, more complex
            // ─────────────────────────────────────────────────────────────
            AddPlatform(level, 125, 0, 12, 3);  // Ground
            AddPlatform(level, 128, 4, 6, 2);   // Mid platform
            AddPlatform(level, 136, 7, 8, 2);   // High platform
            
            AddPrefab(level, "BoxRed", 130f, 6f, "Box_Copy_High_01");
            AddPrefab(level, "BoxBlue", 140f, 9f, "Box_Copy_High_02");
            
            // Exit to paste section
            AddPlatform(level, 145, 4, 12, 2);
            AddPrefab(level, "Checkpoint", 152f, 6f, "CP_Copy_End");
        }

        // ═══════════════════════════════════════════════════════════════════════════════
        // SECTION 3: PASTE TUTORIAL (x: 150 to 260)
        // Teaches: CTRL-V mechanic - pasting copied objects to create platforms
        // Estimated time: 4-5 minutes
        // ═══════════════════════════════════════════════════════════════════════════════
        private static void BuildSection3_Paste(LevelData level)
        {
            // ─────────────────────────────────────────────────────────────
            // Paste Introduction (x: 155 to 185)
            // First gap that REQUIRES pasting to cross
            // ─────────────────────────────────────────────────────────────
            AddPlatform(level, 158, 4, 12, 2);  // Starting platform
            AddPrefab(level, "Checkpoint", 160f, 6f, "CP_Paste_Start");
            
            // Box to copy before the gap
            AddPrefab(level, "BoxBlue", 165f, 6f, "Box_Paste_Source_01");
            
            // GAP - Player MUST paste to create bridge (gap: x170 to x180)
            AddPlatform(level, 180, 4, 12, 2);  // Landing platform
            
            // ─────────────────────────────────────────────────────────────
            // Paste Practice - Horizontal (x: 185 to 210)
            // Multiple gaps requiring paste
            // ─────────────────────────────────────────────────────────────
            AddPlatform(level, 195, 4, 10, 2);
            AddPrefab(level, "BoxRed", 198f, 6f, "Box_Paste_Source_02");
            // Gap to x215
            AddPlatform(level, 212, 4, 8, 2);
            AddPrefab(level, "Checkpoint", 215f, 6f, "CP_Paste_Mid1");
            
            // ─────────────────────────────────────────────────────────────
            // Paste Practice - Vertical (x: 210 to 240)
            // Create stepping stones upward
            // ─────────────────────────────────────────────────────────────
            AddPlatform(level, 222, 4, 10, 2);  // Base
            AddPrefab(level, "BoxBlue", 225f, 6f, "Box_Paste_Vertical_01");
            
            // Player needs to paste boxes to climb (targets at y:10, y:15)
            AddPlatform(level, 230, 10, 8, 2);  // First step target
            AddPlatform(level, 235, 15, 10, 2); // Top platform
            AddPrefab(level, "Checkpoint", 240f, 17f, "CP_Paste_Mid2");
            
            // ─────────────────────────────────────────────────────────────
            // Paste Challenge (x: 240 to 260)
            // Descend while using paste
            // ─────────────────────────────────────────────────────────────
            AddPlatform(level, 245, 12, 8, 2);  // Descend
            AddPrefab(level, "BoxRed", 248f, 14f, "Box_Paste_Challenge_01");
            
            AddPlatform(level, 255, 8, 8, 2);   // Lower
            AddPlatform(level, 260, 4, 10, 2);  // Exit platform
            AddPrefab(level, "Checkpoint", 265f, 6f, "CP_Paste_End");
        }

        // ═══════════════════════════════════════════════════════════════════════════════
        // SECTION 4: ROPE INTRODUCTION (x: 260 to 360)
        // Teaches: Using ropes for vertical traversal and climbing
        // Estimated time: 2-3 minutes
        // ═══════════════════════════════════════════════════════════════════════════════
        private static void BuildSection4_Rope(LevelData level)
        {
            // ─────────────────────────────────────────────────────────────
            // Rope Tutorial (x: 270 to 300)
            // First rope - simple climb up
            // ─────────────────────────────────────────────────────────────
            AddPlatform(level, 272, 4, 12, 2);  // Base platform
            AddPrefab(level, "Checkpoint", 275f, 6f, "CP_Rope_Start");
            
            // First rope - positioned for easy access
            AddPrefab(level, "Rope", 282f, 16f, "Rope_Intro_01");
            
            // Landing after rope climb
            AddPlatform(level, 280, 12, 10, 2);
            
            // ─────────────────────────────────────────────────────────────
            // Rope Sequence (x: 300 to 340)
            // Multiple ropes in sequence - practice climbing
            // ─────────────────────────────────────────────────────────────
            AddPlatform(level, 292, 10, 8, 2);  // Transition platform
            
            // Rope chain
            AddPrefab(level, "Rope", 298f, 18f, "Rope_Chain_01");
            AddPlatform(level, 302, 14, 6, 2);  // Small landing
            
            AddPrefab(level, "Rope", 310f, 22f, "Rope_Chain_02");
            AddPlatform(level, 315, 18, 8, 2);  // Mid landing
            AddPrefab(level, "Checkpoint", 318f, 20f, "CP_Rope_Mid");
            
            AddPrefab(level, "Rope", 325f, 26f, "Rope_Chain_03");
            AddPlatform(level, 330, 22, 10, 2); // Top platform
            
            // ─────────────────────────────────────────────────────────────
            // Rope + Paste Combo (x: 340 to 360)
            // Combine rope with paste mechanic
            // ─────────────────────────────────────────────────────────────
            AddPlatform(level, 342, 20, 8, 2);  // Start
            AddPrefab(level, "BoxBlue", 345f, 22f, "Box_RopeCombo_01");
            
            // Gap + rope - need paste to reach, then rope to climb
            AddPrefab(level, "Rope", 358f, 28f, "Rope_Combo_01");
            AddPlatform(level, 355, 10, 10, 2); // Far landing (paste to reach)
            
            AddPlatform(level, 362, 6, 8, 2);   // Descend
            AddPrefab(level, "Checkpoint", 365f, 8f, "CP_Rope_End");
        }

        // ═══════════════════════════════════════════════════════════════════════════════
        // SECTION 5: FAN INTRODUCTION (x: 360 to 460)
        // Teaches: Using fans for upward boost - environmental traversal
        // Estimated time: 2-3 minutes
        // ═══════════════════════════════════════════════════════════════════════════════
        private static void BuildSection5_Fan(LevelData level)
        {
            // ─────────────────────────────────────────────────────────────
            // Fan Tutorial (x: 370 to 405)
            // First fan - learn the upward boost
            // ─────────────────────────────────────────────────────────────
            AddPlatform(level, 372, 4, 15, 2);  // Base platform
            AddPrefab(level, "Checkpoint", 375f, 6f, "CP_Fan_Start");
            
            // First fan - launches player upward
            AddPrefab(level, "Fan", 385f, 6f, "Fan_Intro_01");
            AddPlatform(level, 382, 14, 10, 2); // Landing above fan
            
            // ─────────────────────────────────────────────────────────────
            // Fan Sequence (x: 405 to 440)
            // Chain of fans for continuous boost
            // ─────────────────────────────────────────────────────────────
            AddPlatform(level, 395, 12, 8, 2);  // Transition
            AddPrefab(level, "Fan", 400f, 14f, "Fan_Chain_01");
            
            AddPlatform(level, 408, 20, 6, 2);  // Mid-air platform
            AddPrefab(level, "Fan", 412f, 22f, "Fan_Chain_02");
            AddPrefab(level, "Checkpoint", 410f, 22f, "CP_Fan_Mid");
            
            AddPlatform(level, 420, 26, 8, 2);  // High platform
            AddPrefab(level, "Fan", 428f, 28f, "Fan_Chain_03");
            
            AddPlatform(level, 435, 18, 10, 2); // Landing after boost
            
            // ─────────────────────────────────────────────────────────────
            // Fan + Rope + Paste Combo (x: 440 to 460)
            // Combine all environment mechanics
            // ─────────────────────────────────────────────────────────────
            AddPlatform(level, 445, 14, 8, 2);  // Descend
            AddPrefab(level, "BoxBlue", 448f, 16f, "Box_FanCombo_01");
            AddPrefab(level, "Fan", 452f, 16f, "Fan_Combo_01");
            
            AddPrefab(level, "Rope", 462f, 28f, "Rope_FanCombo_01");
            AddPlatform(level, 465, 8, 10, 2);  // Landing
            
            AddPlatform(level, 468, 4, 10, 2);  // Ground level exit
            AddPrefab(level, "Checkpoint", 472f, 6f, "CP_Fan_End");
        }

        // ═══════════════════════════════════════════════════════════════════════════════
        // SECTION 6: BUG ENEMY (x: 460 to 560)
        // Teaches: Dealing with Bug enemies - they attach and disable abilities!
        // Player must shake them off by pressing keys rapidly
        // Estimated time: 2-3 minutes
        // ═══════════════════════════════════════════════════════════════════════════════
        private static void BuildSection6_Bug(LevelData level)
        {
            // ─────────────────────────────────────────────────────────────
            // Bug Introduction (x: 478 to 510)
            // First Bug encounter - isolated, plenty of room
            // ─────────────────────────────────────────────────────────────
            AddPlatform(level, 480, 4, 30, 3);  // Wide platform for safety
            AddPrefab(level, "Checkpoint", 483f, 6f, "CP_Bug_Start");
            
            // First Bug - stationary, player approaches it
            AddPrefab(level, "Enemy_Bug", 498f, 6f, "Bug_Intro_01");
            
            // ─────────────────────────────────────────────────────────────
            // Bug Patrol Area (x: 510 to 545)
            // Multiple bugs patrolling platforms
            // ─────────────────────────────────────────────────────────────
            AddPlatform(level, 512, 4, 15, 2);  // Platform with bug
            AddPrefab(level, "Enemy_Bug", 520f, 6f, "Bug_Patrol_01");
            
            AddPlatform(level, 530, 6, 12, 2);  // Higher platform
            AddPrefab(level, "Enemy_Bug", 538f, 8f, "Bug_Patrol_02");
            AddPrefab(level, "Checkpoint", 535f, 8f, "CP_Bug_Mid");
            
            // Boxes to help navigate around bugs
            AddPrefab(level, "BoxBlue", 515f, 6f, "Box_Bug_01");
            AddPrefab(level, "BoxRed", 533f, 8f, "Box_Bug_02");
            
            AddPlatform(level, 545, 4, 12, 2);  // Safe zone
            
            // ─────────────────────────────────────────────────────────────
            // Bug + Mechanics Combo (x: 545 to 570)
            // Bugs combined with copy/paste, rope, fan
            // ─────────────────────────────────────────────────────────────
            AddPlatform(level, 555, 4, 10, 2);  // Start
            AddPrefab(level, "BoxBlue", 558f, 6f, "Box_BugCombo_01");
            AddPrefab(level, "Enemy_Bug", 565f, 6f, "Bug_Guard_01");
            
            // Fan guarded by bug
            AddPlatform(level, 568, 4, 8, 2);
            AddPrefab(level, "Fan", 572f, 6f, "Fan_BugGuard_01");
            AddPrefab(level, "Enemy_Bug", 570f, 6f, "Bug_Guard_02");
            
            AddPlatform(level, 578, 12, 10, 2); // After fan
            AddPrefab(level, "Rope", 585f, 18f, "Rope_BugSection_01");
            
            AddPlatform(level, 582, 6, 8, 2);   // Exit
            AddPrefab(level, "Checkpoint", 585f, 8f, "CP_Bug_End");
        }

        // ═══════════════════════════════════════════════════════════════════════════════
        // SECTION 7: VIRUS ENEMY (x: 560 to 660)
        // Teaches: Avoiding Virus enemies - INSTANT KILL on contact!
        // Must use all learned skills to avoid them
        // Estimated time: 2-3 minutes
        // ═══════════════════════════════════════════════════════════════════════════════
        private static void BuildSection7_Virus(LevelData level)
        {
            // ─────────────────────────────────────────────────────────────
            // Virus Introduction (x: 592 to 625)
            // First Virus - clearly visible, space to avoid
            // ─────────────────────────────────────────────────────────────
            AddPlatform(level, 595, 4, 25, 3);  // Wide platform
            AddPrefab(level, "Checkpoint", 598f, 6f, "CP_Virus_Start");
            
            // First Virus - stationary, player learns to avoid
            AddPrefab(level, "Enemy_Virus", 612f, 6f, "Virus_Intro_01");
            
            // Box to help jump over virus
            AddPrefab(level, "BoxBlue", 605f, 6f, "Box_VirusJump_01");
            
            // ─────────────────────────────────────────────────────────────
            // Virus Gauntlet (x: 625 to 665)
            // Multiple viruses requiring careful navigation
            // ─────────────────────────────────────────────────────────────
            AddPlatform(level, 622, 4, 12, 2);  // Entry
            AddPrefab(level, "Enemy_Virus", 630f, 6f, "Virus_Gauntlet_01");
            
            AddPlatform(level, 638, 6, 10, 2);  // Elevated
            AddPrefab(level, "Enemy_Virus", 645f, 8f, "Virus_Gauntlet_02");
            AddPrefab(level, "Checkpoint", 640f, 8f, "CP_Virus_Mid");
            
            AddPlatform(level, 652, 4, 10, 2);  // Lower
            AddPlatform(level, 658, 8, 8, 2);   // High safety platform
            AddPrefab(level, "BoxRed", 660f, 10f, "Box_VirusEscape_01");
            
            AddPlatform(level, 668, 4, 12, 2);  // Safe zone
            
            // ─────────────────────────────────────────────────────────────
            // Virus + Everything (x: 665 to 685)
            // Viruses combined with ALL mechanics
            // ─────────────────────────────────────────────────────────────
            AddPlatform(level, 680, 4, 8, 2);   // Start
            AddPrefab(level, "Fan", 683f, 6f, "Fan_VirusTrap_01");
            AddPrefab(level, "Enemy_Virus", 688f, 14f, "Virus_FanTrap_01");
            
            AddPlatform(level, 692, 18, 10, 2); // Above virus
            AddPrefab(level, "Rope", 700f, 24f, "Rope_VirusSection_01");
            
            AddPlatform(level, 705, 10, 10, 2); // Landing
            AddPrefab(level, "Enemy_Bug", 710f, 12f, "Bug_VirusCombo_01");
            AddPrefab(level, "Enemy_Virus", 708f, 12f, "Virus_BugCombo_01");
            
            AddPlatform(level, 712, 4, 10, 2);  // Exit
            AddPrefab(level, "Checkpoint", 718f, 6f, "CP_Virus_End");
        }

        // ═══════════════════════════════════════════════════════════════════════════════
        // SECTION 8: FINAL CHALLENGE (x: 660 to 815)
        // COMBINES ALL LEARNED MECHANICS:
        // - Movement & Jumping
        // - Copy (CTRL-C) & Paste (CTRL-V)
        // - Rope climbing
        // - Fan boosting  
        // - Avoiding Bugs
        // - Avoiding Viruses
        // Estimated time: 4-5 minutes
        // ═══════════════════════════════════════════════════════════════════════════════
        private static void BuildSection8_FinalChallenge(LevelData level)
        {
            // ─────────────────────────────────────────────────────────────
            // Final Challenge Entry (x: 722 to 745)
            // Warmup with mixed mechanics
            // ─────────────────────────────────────────────────────────────
            AddPlatform(level, 725, 4, 15, 2);  // Entry platform
            AddPrefab(level, "Checkpoint", 728f, 6f, "CP_Final_Start");
            
            AddPrefab(level, "BoxBlue", 735f, 6f, "Box_Final_01");
            AddPrefab(level, "Enemy_Bug", 740f, 6f, "Bug_Final_01");
            
            // Gap requiring paste
            AddPlatform(level, 752, 4, 10, 2);  // Landing
            AddPrefab(level, "Fan", 758f, 6f, "Fan_Final_01");
            
            // ─────────────────────────────────────────────────────────────
            // Vertical Challenge (x: 745 to 775)
            // Climb using all mechanics
            // ─────────────────────────────────────────────────────────────
            AddPlatform(level, 762, 12, 8, 2);  // After fan
            AddPrefab(level, "BoxRed", 765f, 14f, "Box_Final_02");
            AddPrefab(level, "Enemy_Virus", 770f, 14f, "Virus_Final_01");
            
            AddPrefab(level, "Rope", 778f, 22f, "Rope_Final_01");
            AddPlatform(level, 780, 18, 10, 2); // After rope
            AddPrefab(level, "Checkpoint", 785f, 20f, "CP_Final_Mid1");
            
            // ─────────────────────────────────────────────────────────────
            // Gauntlet Run (x: 775 to 810)
            // Fast-paced section with ALL hazards
            // ─────────────────────────────────────────────────────────────
            AddPlatform(level, 792, 16, 8, 2);
            AddPrefab(level, "Enemy_Bug", 795f, 18f, "Bug_Final_02");
            AddPrefab(level, "Fan", 800f, 18f, "Fan_Final_02");
            
            AddPlatform(level, 805, 22, 8, 2);
            AddPrefab(level, "Enemy_Virus", 810f, 24f, "Virus_Final_02");
            
            AddPlatform(level, 815, 18, 8, 2);
            AddPrefab(level, "BoxBlue", 818f, 20f, "Box_Final_03");
            AddPrefab(level, "Rope", 825f, 26f, "Rope_Final_02");
            AddPrefab(level, "Checkpoint", 820f, 20f, "CP_Final_Mid2");
            
            AddPlatform(level, 828, 14, 10, 2);
            
            // ─────────────────────────────────────────────────────────────
            // Final Stretch (x: 810 to 830)
            // Last challenges before victory!
            // ─────────────────────────────────────────────────────────────
            AddPlatform(level, 840, 10, 10, 2);
            AddPrefab(level, "Fan", 845f, 12f, "Fan_Final_03");
            AddPrefab(level, "Enemy_Bug", 850f, 12f, "Bug_Final_03");
            
            AddPlatform(level, 855, 18, 8, 2);
            AddPrefab(level, "BoxRed", 858f, 20f, "Box_Final_04");
            AddPrefab(level, "Enemy_Virus", 862f, 20f, "Virus_Final_03");
            
            // Final rope to exit
            AddPrefab(level, "Rope", 870f, 26f, "Rope_Final_03");
            
            // ═════════════════════════════════════════════════════════════
            // EXIT AREA - Level Complete!
            // ═════════════════════════════════════════════════════════════
            AddPlatform(level, 868, 8, 20, 3);  // Final ground (wide and safe)
            AddPrefab(level, "Checkpoint", 875f, 10f, "CP_PreFinish");
            
            // Level finish trigger
            AddPrefab(level, "FinishLevel", 882f, 10f, "LevelEnd");
        }

        // ═══════════════════════════════════════════════════════════════════════════════
        // HELPER METHODS
        // ═══════════════════════════════════════════════════════════════════════════════

        /// <summary>
        /// Helper to add a prefab to the level data
        /// </summary>
        private static void AddPrefab(LevelData level, string prefabId, float x, float y, string instanceName, 
            Vector3? rotation = null, Vector3? scale = null)
        {
            level.prefabObjects.Add(new LevelObjectData
            {
                prefabId = prefabId,
                position = new Vector3(x, y, 0f),
                rotation = rotation ?? Vector3.zero,
                scale = scale ?? Vector3.one,
                instanceName = instanceName,
                activeOnSpawn = true,
                customParameters = new List<CustomParameter>()
            });
        }

        /// <summary>
        /// Helper to add an auto-generated platform to the level data
        /// Uses the boot_tile from TileDatabase
        /// </summary>
        private static void AddPlatform(LevelData level, int startX, int startY, int width, int height)
        {
            level.platforms.Add(PlatformData.CreateHorizontal(startX, startY, width, GROUND_TILE, height));
        }
    }
}
#endif
