#if UNITY_EDITOR
using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.Tilemaps;
using UnityEditor;
using UnityLevelEditor.Data;
using UnityLevelEditor.Databases;

namespace UnityLevelEditor.Editor
{
    /// <summary>
    /// Main Editor Window for building levels from LevelData assets.
    /// Accessible from Tools → Level Builder in the Unity menu.
    /// </summary>
    public class LevelBuilderWindow : EditorWindow
    {
        // References
        private LevelData levelData;
        private PrefabDatabase prefabDatabase;
        private TileDatabase tileDatabase;
        
        // Build settings
        private bool clearExistingLevel = true;
        private bool repositionPlayer = true;
        private bool configureCamera = true;
        private bool buildTilemaps = true;
        private bool buildPrefabs = true;
        private string levelRootName = "Level";
        
        // UI state
        private Vector2 scrollPosition;
        private bool showAdvancedSettings = false;
        private bool showValidation = true;
        private List<string> validationIssues = new List<string>();
        
        // Build results
        private int lastBuildPrefabCount = 0;
        private int lastBuildTileCount = 0;
        private string lastBuildStatus = "";

        [MenuItem("Tools/Level Builder", false, 100)]
        public static void ShowWindow()
        {
            var window = GetWindow<LevelBuilderWindow>();
            window.titleContent = new GUIContent("Level Builder", EditorGUIUtility.IconContent("d_Terrain Icon").image);
            window.minSize = new Vector2(400, 500);
            window.Show();
        }

        private void OnEnable()
        {
            // Try to auto-find databases if not set
            TryAutoFindDatabases();
        }

        private void OnGUI()
        {
            scrollPosition = EditorGUILayout.BeginScrollView(scrollPosition);
            
            DrawHeader();
            EditorGUILayout.Space(10);
            
            DrawDataReferences();
            EditorGUILayout.Space(10);
            
            DrawBuildSettings();
            EditorGUILayout.Space(10);
            
            if (showValidation)
            {
                DrawValidation();
                EditorGUILayout.Space(10);
            }
            
            DrawBuildButtons();
            EditorGUILayout.Space(10);
            
            DrawBuildResults();
            
            EditorGUILayout.EndScrollView();
        }

        private void DrawHeader()
        {
            EditorGUILayout.BeginHorizontal();
            GUILayout.FlexibleSpace();
            
            var headerStyle = new GUIStyle(EditorStyles.boldLabel)
            {
                fontSize = 18,
                alignment = TextAnchor.MiddleCenter
            };
            EditorGUILayout.LabelField("Unity Level Builder", headerStyle, GUILayout.Height(30));
            
            GUILayout.FlexibleSpace();
            EditorGUILayout.EndHorizontal();
            
            EditorGUILayout.HelpBox(
                "Build levels from structured data. Assign a LevelData asset and databases, then click Build Level.",
                MessageType.Info);
        }

        private void DrawDataReferences()
        {
            EditorGUILayout.LabelField("Data References", EditorStyles.boldLabel);
            
            using (new EditorGUILayout.VerticalScope(EditorStyles.helpBox))
            {
                // Level Data
                EditorGUI.BeginChangeCheck();
                levelData = (LevelData)EditorGUILayout.ObjectField(
                    new GUIContent("Level Data", "The level configuration to build"),
                    levelData,
                    typeof(LevelData),
                    false);
                if (EditorGUI.EndChangeCheck())
                {
                    ValidateLevelData();
                }

                // Prefab Database
                prefabDatabase = (PrefabDatabase)EditorGUILayout.ObjectField(
                    new GUIContent("Prefab Database", "Database mapping prefab IDs to prefab assets"),
                    prefabDatabase,
                    typeof(PrefabDatabase),
                    false);

                // Tile Database
                tileDatabase = (TileDatabase)EditorGUILayout.ObjectField(
                    new GUIContent("Tile Database", "Database mapping tile IDs to tile assets"),
                    tileDatabase,
                    typeof(TileDatabase),
                    false);

                EditorGUILayout.Space(5);
                
                // Quick info about loaded data
                if (levelData != null)
                {
                    EditorGUILayout.LabelField($"Level: {levelData.levelName ?? levelData.levelId}", EditorStyles.miniLabel);
                    EditorGUILayout.LabelField($"Prefabs: {levelData.prefabObjects?.Count ?? 0} | Tilemap Layers: {levelData.tilemapLayers?.Count ?? 0}", EditorStyles.miniLabel);
                }
            }
        }

        private void DrawBuildSettings()
        {
            EditorGUILayout.LabelField("Build Settings", EditorStyles.boldLabel);
            
            using (new EditorGUILayout.VerticalScope(EditorStyles.helpBox))
            {
                clearExistingLevel = EditorGUILayout.Toggle(
                    new GUIContent("Clear Existing Level", "Remove existing level objects before building"),
                    clearExistingLevel);
                
                repositionPlayer = EditorGUILayout.Toggle(
                    new GUIContent("Reposition Player", "Move player to spawn point defined in level data"),
                    repositionPlayer);
                
                configureCamera = EditorGUILayout.Toggle(
                    new GUIContent("Configure Camera", "Set up camera bounds and settings"),
                    configureCamera);
                
                buildTilemaps = EditorGUILayout.Toggle(
                    new GUIContent("Build Tilemaps", "Place tiles defined in level data"),
                    buildTilemaps);
                
                buildPrefabs = EditorGUILayout.Toggle(
                    new GUIContent("Build Prefabs", "Instantiate prefab objects"),
                    buildPrefabs);

                EditorGUILayout.Space(5);
                
                showAdvancedSettings = EditorGUILayout.Foldout(showAdvancedSettings, "Advanced Settings");
                if (showAdvancedSettings)
                {
                    EditorGUI.indentLevel++;
                    levelRootName = EditorGUILayout.TextField(
                        new GUIContent("Level Root Name", "Name of the root GameObject for level objects"),
                        levelRootName);
                    showValidation = EditorGUILayout.Toggle("Show Validation", showValidation);
                    EditorGUI.indentLevel--;
                }
            }
        }

        private void DrawValidation()
        {
            EditorGUILayout.LabelField("Validation", EditorStyles.boldLabel);
            
            using (new EditorGUILayout.VerticalScope(EditorStyles.helpBox))
            {
                if (validationIssues.Count == 0)
                {
                    EditorGUILayout.HelpBox("No issues found. Ready to build.", MessageType.None);
                }
                else
                {
                    foreach (var issue in validationIssues.Take(10))
                    {
                        EditorGUILayout.HelpBox(issue, MessageType.Warning);
                    }
                    
                    if (validationIssues.Count > 10)
                    {
                        EditorGUILayout.LabelField($"... and {validationIssues.Count - 10} more issues", EditorStyles.miniLabel);
                    }
                }
                
                if (GUILayout.Button("Refresh Validation"))
                {
                    ValidateLevelData();
                }
            }
        }

        private void DrawBuildButtons()
        {
            EditorGUILayout.LabelField("Actions", EditorStyles.boldLabel);
            
            using (new EditorGUILayout.VerticalScope(EditorStyles.helpBox))
            {
                GUI.enabled = levelData != null && prefabDatabase != null;
                
                // Main build button
                var buildButtonStyle = new GUIStyle(GUI.skin.button)
                {
                    fontSize = 14,
                    fontStyle = FontStyle.Bold
                };
                
                if (GUILayout.Button("🔨 Build Level", buildButtonStyle, GUILayout.Height(40)))
                {
                    BuildLevel();
                }
                
                EditorGUILayout.Space(5);
                
                EditorGUILayout.BeginHorizontal();
                
                if (GUILayout.Button("Clear Level Only"))
                {
                    ClearLevel();
                }
                
                if (GUILayout.Button("Build Prefabs Only"))
                {
                    BuildPrefabsOnly();
                }
                
                EditorGUILayout.EndHorizontal();
                
                GUI.enabled = true;
            }
        }

        private void DrawBuildResults()
        {
            if (!string.IsNullOrEmpty(lastBuildStatus))
            {
                EditorGUILayout.LabelField("Last Build Results", EditorStyles.boldLabel);
                
                using (new EditorGUILayout.VerticalScope(EditorStyles.helpBox))
                {
                    EditorGUILayout.LabelField(lastBuildStatus);
                    EditorGUILayout.LabelField($"Prefabs spawned: {lastBuildPrefabCount}");
                    EditorGUILayout.LabelField($"Tiles placed: {lastBuildTileCount}");
                }
            }
        }

        #region Build Methods

        private void BuildLevel()
        {
            if (levelData == null)
            {
                Debug.LogError("[LevelBuilder] No LevelData assigned!");
                return;
            }
            
            if (prefabDatabase == null)
            {
                Debug.LogError("[LevelBuilder] No PrefabDatabase assigned!");
                return;
            }

            Undo.SetCurrentGroupName("Build Level");
            int undoGroup = Undo.GetCurrentGroup();

            try
            {
                lastBuildPrefabCount = 0;
                lastBuildTileCount = 0;

                // Step 1: Clear existing level if requested
                if (clearExistingLevel)
                {
                    ClearLevelInternal();
                }

                // Step 2: Create level root
                GameObject levelRoot = GetOrCreateLevelRoot();

                // Step 3: Reposition player
                if (repositionPlayer && levelData.playerSpawn != null && levelData.playerSpawn.hasCustomSpawn)
                {
                    RepositionPlayer();
                }

                // Step 4: Configure camera
                if (configureCamera && levelData.cameraConfig != null)
                {
                    ConfigureCamera();
                }

                // Step 5: Build tilemaps
                if (buildTilemaps && levelData.tilemapLayers != null)
                {
                    BuildTilemaps(levelRoot);
                }

                // Step 5.5: Auto-generate platforms
                if (buildTilemaps && levelData.platforms != null && levelData.platforms.Count > 0)
                {
                    BuildPlatforms(levelRoot);
                }

                // Step 6: Build prefabs
                if (buildPrefabs && levelData.prefabObjects != null)
                {
                    BuildPrefabs(levelRoot);
                }

                lastBuildStatus = $"✓ Level '{levelData.levelName ?? levelData.levelId}' built successfully at {DateTime.Now:HH:mm:ss}";
                Debug.Log($"[LevelBuilder] {lastBuildStatus}");
            }
            catch (Exception ex)
            {
                lastBuildStatus = $"✗ Build failed: {ex.Message}";
                Debug.LogError($"[LevelBuilder] Build failed: {ex}");
            }

            Undo.CollapseUndoOperations(undoGroup);
        }

        private void ClearLevel()
        {
            Undo.SetCurrentGroupName("Clear Level");
            ClearLevelInternal();
            lastBuildStatus = "Level cleared";
        }

        private void ClearLevelInternal()
        {
            // Find and destroy the level root
            var existingRoot = GameObject.Find(levelRootName);
            if (existingRoot != null)
            {
                Undo.DestroyObjectImmediate(existingRoot);
            }

            // Also clear any tilemaps with level-specific layers
            var allTilemaps = FindObjectsOfType<Tilemap>();
            foreach (var tilemap in allTilemaps)
            {
                if (tilemap.name.StartsWith("Level_") || tilemap.transform.parent?.name == levelRootName)
                {
                    tilemap.ClearAllTiles();
                }
            }
        }

        private GameObject GetOrCreateLevelRoot()
        {
            var existingRoot = GameObject.Find(levelRootName);
            if (existingRoot != null)
                return existingRoot;

            var root = new GameObject(levelRootName);
            Undo.RegisterCreatedObjectUndo(root, "Create Level Root");
            return root;
        }

        private void RepositionPlayer()
        {
            var spawn = levelData.playerSpawn;
            
            // Find player by tag first, then by name
            GameObject player = GameObject.FindGameObjectWithTag(spawn.playerTag);
            if (player == null)
            {
                player = GameObject.Find(spawn.playerObjectName);
            }

            if (player == null)
            {
                Debug.LogWarning($"[LevelBuilder] Could not find player with tag '{spawn.playerTag}' or name '{spawn.playerObjectName}'");
                return;
            }

            Undo.RecordObject(player.transform, "Reposition Player");
            player.transform.position = spawn.spawnPosition;
            player.transform.rotation = Quaternion.Euler(spawn.spawnRotation);

            // Handle facing direction if player has a SpriteRenderer or scale-based flip
            if (!spawn.facingRight)
            {
                var scale = player.transform.localScale;
                scale.x = -Mathf.Abs(scale.x);
                player.transform.localScale = scale;
            }
            else
            {
                var scale = player.transform.localScale;
                scale.x = Mathf.Abs(scale.x);
                player.transform.localScale = scale;
            }

            // Try to call IPlayerSpawn if implemented
            var playerSpawnInterface = player.GetComponent<Interfaces.IPlayerSpawn>();
            if (playerSpawnInterface != null)
            {
                playerSpawnInterface.SetSpawnPosition(spawn.spawnPosition, spawn.facingRight);
            }

            Debug.Log($"[LevelBuilder] Player repositioned to {spawn.spawnPosition}");
        }

        private void ConfigureCamera()
        {
            var config = levelData.cameraConfig;
            
            // Find main camera
            Camera mainCamera = Camera.main;
            if (mainCamera == null)
            {
                var camObj = GameObject.FindGameObjectWithTag(config.cameraTag);
                if (camObj != null)
                    mainCamera = camObj.GetComponent<Camera>();
            }

            if (mainCamera == null)
            {
                Debug.LogWarning("[LevelBuilder] Could not find main camera");
                return;
            }

            // Set orthographic size if requested
            if (config.setOrthographicSize)
            {
                Undo.RecordObject(mainCamera, "Set Camera Ortho Size");
                mainCamera.orthographicSize = config.orthographicSize;
            }

            // Configure camera bounds
            if (config.useBounds)
            {
                ConfigureCameraBounds(mainCamera, config);
            }

            // Set follow target to player if needed
            if (config.followPlayer)
            {
                SetCameraFollowTarget(mainCamera.gameObject);
            }

            Debug.Log($"[LevelBuilder] Camera configured with bounds: {config.boundsMin} to {config.boundsMax}");
        }

        private void ConfigureCameraBounds(Camera mainCamera, CameraConfigData config)
        {
            // Look for confiner collider (works with Cinemachine)
            var confinerObj = FindConfinerObject(mainCamera.transform, config.confinerObjectName);
            
            if (confinerObj != null)
            {
                var boxCollider = confinerObj.GetComponent<BoxCollider2D>();
                if (boxCollider != null)
                {
                    Undo.RecordObject(boxCollider, "Set Confiner Bounds");
                    
                    var boundsCenter = config.GetBoundsCenter() + config.confinerOffset;
                    var boundsSize = config.GetBoundsSize();
                    
                    // Adjust offset relative to the confiner object's position
                    var localCenter = boundsCenter - (Vector2)confinerObj.transform.position;
                    
                    boxCollider.offset = localCenter;
                    boxCollider.size = boundsSize;
                    
                    Debug.Log($"[LevelBuilder] Confiner bounds set: center={boundsCenter}, size={boundsSize}");
                }
                else
                {
                    var polygonCollider = confinerObj.GetComponent<PolygonCollider2D>();
                    if (polygonCollider != null)
                    {
                        Undo.RecordObject(polygonCollider, "Set Confiner Bounds");
                        
                        // Create rectangle points for polygon collider
                        var min = config.boundsMin;
                        var max = config.boundsMax;
                        
                        polygonCollider.points = new Vector2[]
                        {
                            new Vector2(min.x, min.y),
                            new Vector2(max.x, min.y),
                            new Vector2(max.x, max.y),
                            new Vector2(min.x, max.y)
                        };
                    }
                }
            }

            // Try ICameraBounds interface
            var boundsInterface = mainCamera.GetComponent<Interfaces.ICameraBounds>();
            if (boundsInterface != null)
            {
                boundsInterface.SetBounds(config.GetBoundsRect());
                boundsInterface.SetBoundsEnabled(true);
            }
        }

        private GameObject FindConfinerObject(Transform cameraTransform, string confinerName)
        {
            // Search in camera hierarchy first
            var confiner = cameraTransform.Find(confinerName);
            if (confiner != null)
                return confiner.gameObject;

            // Search in parent hierarchy
            var parent = cameraTransform.parent;
            while (parent != null)
            {
                confiner = parent.Find(confinerName);
                if (confiner != null)
                    return confiner.gameObject;
                
                // Also check siblings
                foreach (Transform sibling in parent)
                {
                    if (sibling.name == confinerName)
                        return sibling.gameObject;
                    
                    var childConfiner = sibling.Find(confinerName);
                    if (childConfiner != null)
                        return childConfiner.gameObject;
                }
                
                parent = parent.parent;
            }

            // Global search as last resort
            return GameObject.Find(confinerName);
        }

        private void SetCameraFollowTarget(GameObject cameraObject)
        {
            // Find player
            var spawn = levelData.playerSpawn;
            GameObject player = GameObject.FindGameObjectWithTag(spawn?.playerTag ?? "Player");
            if (player == null)
            {
                player = GameObject.Find(spawn?.playerObjectName ?? "Player");
            }

            if (player == null)
            {
                Debug.LogWarning("[LevelBuilder] Could not find player to set as camera follow target");
                return;
            }

            // Try ICameraFollow interface
            var followInterface = cameraObject.GetComponent<Interfaces.ICameraFollow>();
            if (followInterface != null)
            {
                followInterface.SetFollowTarget(player.transform);
                return;
            }

            // Try to find Cinemachine virtual camera in hierarchy
            // We use reflection to avoid hard dependency on Cinemachine
            var virtualCameras = cameraObject.GetComponentsInChildren<MonoBehaviour>()
                .Where(c => c.GetType().Name.Contains("CinemachineCamera") || 
                           c.GetType().Name.Contains("CinemachineVirtualCamera"))
                .ToArray();

            foreach (var vcam in virtualCameras)
            {
                var targetField = vcam.GetType().GetProperty("Target") ?? 
                                  vcam.GetType().GetField("Target")?.GetValue(vcam)?.GetType().GetProperty("TrackingTarget");
                
                if (targetField != null)
                {
                    Undo.RecordObject(vcam, "Set Camera Follow Target");
                    // Try setting through serialized property
                    var so = new SerializedObject(vcam);
                    var trackingTarget = so.FindProperty("Target.TrackingTarget");
                    if (trackingTarget != null)
                    {
                        trackingTarget.objectReferenceValue = player.transform;
                        so.ApplyModifiedProperties();
                    }
                }
            }
        }

        private void BuildTilemaps(GameObject levelRoot)
        {
            if (tileDatabase == null)
            {
                Debug.LogWarning("[LevelBuilder] No TileDatabase assigned, skipping tilemap building");
                return;
            }

            foreach (var layer in levelData.tilemapLayers)
            {
                if (string.IsNullOrEmpty(layer.tilemapId))
                    continue;

                // Find or create tilemap for this layer
                var tilemap = FindOrCreateTilemap(levelRoot, layer);
                if (tilemap == null)
                    continue;

                Undo.RecordObject(tilemap, $"Build Tilemap {layer.tilemapId}");

                // Clear existing tiles in this tilemap
                tilemap.ClearAllTiles();

                // Place all tiles
                foreach (var tileData in layer.tiles)
                {
                    var tile = tileDatabase.GetTile(tileData.tileId);
                    if (tile == null)
                    {
                        Debug.LogWarning($"[LevelBuilder] Tile '{tileData.tileId}' not found in database");
                        continue;
                    }

                    tilemap.SetTile(tileData.position, tile);
                    
                    // Apply transform and color if not default
                    if (tileData.transform != Matrix4x4.identity)
                    {
                        tilemap.SetTransformMatrix(tileData.position, tileData.transform);
                    }
                    
                    if (tileData.color != Color.white)
                    {
                        tilemap.SetColor(tileData.position, tileData.color);
                    }

                    lastBuildTileCount++;
                }

                // Set sorting layer
                var tilemapRenderer = tilemap.GetComponent<TilemapRenderer>();
                if (tilemapRenderer != null)
                {
                    Undo.RecordObject(tilemapRenderer, "Set Tilemap Sorting");
                    tilemapRenderer.sortingLayerName = layer.sortingLayerName;
                    tilemapRenderer.sortingOrder = layer.sortingOrder;
                }

                Debug.Log($"[LevelBuilder] Built tilemap '{layer.tilemapId}' with {layer.tiles.Count} tiles");
            }
        }

        private void BuildPlatforms(GameObject levelRoot)
        {
            if (tileDatabase == null)
            {
                Debug.LogWarning("[LevelBuilder] No TileDatabase assigned, skipping platform building");
                return;
            }

            if (levelData.platforms == null || levelData.platforms.Count == 0)
                return;

            Debug.Log($"[LevelBuilder] Building {levelData.platforms.Count} auto-generated platforms...");

            // Group platforms by category/layer
            var platformsByLayer = new Dictionary<string, List<PlatformData>>();
            foreach (var platform in levelData.platforms)
            {
                var layerKey = string.IsNullOrEmpty(platform.category) ? "Ground" : platform.category;
                if (!platformsByLayer.ContainsKey(layerKey))
                {
                    platformsByLayer[layerKey] = new List<PlatformData>();
                }
                platformsByLayer[layerKey].Add(platform);
            }

            // Build each layer
            foreach (var kvp in platformsByLayer)
            {
                var layerName = kvp.Key;
                var platformsInLayer = kvp.Value;

                // Find or create tilemap for this layer
                var tilemap = FindOrCreateTilemapForPlatforms(levelRoot, layerName);
                if (tilemap == null)
                {
                    Debug.LogWarning($"[LevelBuilder] Could not create tilemap for platform layer '{layerName}'");
                    continue;
                }

                Undo.RecordObject(tilemap, $"Build Platforms {layerName}");

                // Generate and place tiles for all platforms in this layer
                int tilesPlaced = 0;
                foreach (var platform in platformsInLayer)
                {
                    var tiles = platform.GenerateTilePlacements();
                    
                    foreach (var tileData in tiles)
                    {
                        var tile = tileDatabase.GetTile(tileData.tileId);
                        if (tile == null)
                        {
                            Debug.LogWarning($"[LevelBuilder] Tile '{tileData.tileId}' not found in database");
                            continue;
                        }

                        tilemap.SetTile(tileData.position, tile);
                        
                        if (tileData.transform != Matrix4x4.identity)
                        {
                            tilemap.SetTransformMatrix(tileData.position, tileData.transform);
                        }
                        
                        if (tileData.color != Color.white)
                        {
                            tilemap.SetColor(tileData.position, tileData.color);
                        }

                        tilesPlaced++;
                        lastBuildTileCount++;
                    }
                }

                Debug.Log($"[LevelBuilder] Built platform layer '{layerName}' with {tilesPlaced} tiles from {platformsInLayer.Count} platforms");
            }
        }

        private Tilemap FindOrCreateTilemapForPlatforms(GameObject levelRoot, string layerName)
        {
            // Try to find existing tilemap
            var existingTilemaps = FindObjectsOfType<Tilemap>();
            foreach (var existing in existingTilemaps)
            {
                if (existing.name == layerName || existing.name == $"Tilemap_{layerName}")
                {
                    return existing;
                }
            }

            // Create new tilemap
            var tilemapGO = new GameObject($"Tilemap_{layerName}");
            tilemapGO.transform.SetParent(levelRoot.transform);
            Undo.RegisterCreatedObjectUndo(tilemapGO, $"Create Tilemap {layerName}");

            // Ensure Grid exists
            var grid = levelRoot.GetComponent<Grid>();
            if (grid == null)
            {
                grid = levelRoot.AddComponent<Grid>();
                Undo.RegisterCreatedObjectUndo(grid, "Create Grid");
            }

            var tilemap = tilemapGO.AddComponent<Tilemap>();
            var renderer = tilemapGO.AddComponent<TilemapRenderer>();

            // Set sorting layer
            renderer.sortingLayerName = "Default";
            renderer.sortingOrder = 0;

            return tilemap;
        }

        private Tilemap FindOrCreateTilemap(GameObject levelRoot, TileLayerData layer)
        {
            // First, try to find existing tilemap by name
            var existingTilemaps = FindObjectsOfType<Tilemap>();
            foreach (var existing in existingTilemaps)
            {
                if (existing.name == layer.tilemapId || existing.name == layer.displayName)
                {
                    return existing;
                }
            }

            // Create new tilemap under level root
            var tilemapGO = new GameObject(layer.displayName ?? layer.tilemapId);
            tilemapGO.transform.SetParent(levelRoot.transform);
            Undo.RegisterCreatedObjectUndo(tilemapGO, $"Create Tilemap {layer.tilemapId}");

            // Add required components
            var grid = levelRoot.GetComponent<Grid>();
            if (grid == null)
            {
                grid = levelRoot.AddComponent<Grid>();
                Undo.RegisterCreatedObjectUndo(grid, "Create Grid");
            }

            var tilemap = tilemapGO.AddComponent<Tilemap>();
            var renderer = tilemapGO.AddComponent<TilemapRenderer>();

            return tilemap;
        }

        private void BuildPrefabs(GameObject levelRoot)
        {
            // Create a container for spawned prefabs
            var prefabContainer = new GameObject("Prefabs");
            prefabContainer.transform.SetParent(levelRoot.transform);
            Undo.RegisterCreatedObjectUndo(prefabContainer, "Create Prefab Container");

            // Track positions to prevent exact duplicates
            var usedPositions = new HashSet<Vector3>();

            foreach (var objData in levelData.prefabObjects)
            {
                if (string.IsNullOrEmpty(objData.prefabId))
                {
                    Debug.LogWarning("[LevelBuilder] Skipping object with empty prefab ID");
                    continue;
                }

                var prefab = prefabDatabase.GetPrefab(objData.prefabId);
                if (prefab == null)
                {
                    Debug.LogWarning($"[LevelBuilder] Prefab '{objData.prefabId}' not found in database");
                    continue;
                }

                // Check for duplicate positions (with small tolerance)
                var roundedPos = new Vector3(
                    Mathf.Round(objData.position.x * 100) / 100,
                    Mathf.Round(objData.position.y * 100) / 100,
                    Mathf.Round(objData.position.z * 100) / 100);

                if (usedPositions.Contains(roundedPos))
                {
                    Debug.LogWarning($"[LevelBuilder] Skipping duplicate prefab '{objData.prefabId}' at {objData.position}");
                    continue;
                }
                usedPositions.Add(roundedPos);

                // Instantiate the prefab
                var instance = (GameObject)PrefabUtility.InstantiatePrefab(prefab, prefabContainer.transform);
                if (instance == null)
                {
                    // Fallback to regular instantiate if PrefabUtility fails
                    instance = Instantiate(prefab, prefabContainer.transform);
                }

                Undo.RegisterCreatedObjectUndo(instance, $"Spawn {objData.prefabId}");

                // Apply transform
                instance.transform.position = objData.position;
                instance.transform.rotation = Quaternion.Euler(objData.rotation);
                instance.transform.localScale = objData.scale;

                // Set name
                instance.name = string.IsNullOrEmpty(objData.instanceName) 
                    ? $"{objData.prefabId}_{lastBuildPrefabCount}" 
                    : objData.instanceName;

                // Set active state
                instance.SetActive(objData.activeOnSpawn);

                // Call ILevelObject interface if implemented
                var levelObject = instance.GetComponent<Interfaces.ILevelObject>();
                if (levelObject != null && objData.customParameters.Count > 0)
                {
                    var paramDict = new Dictionary<string, string>();
                    foreach (var param in objData.customParameters)
                    {
                        paramDict[param.key] = param.value;
                    }
                    levelObject.OnLevelBuilderSpawn(paramDict);
                }

                lastBuildPrefabCount++;
            }

            Debug.Log($"[LevelBuilder] Spawned {lastBuildPrefabCount} prefab instances");
        }

        private void BuildPrefabsOnly()
        {
            if (levelData == null || prefabDatabase == null)
                return;

            Undo.SetCurrentGroupName("Build Prefabs Only");
            int undoGroup = Undo.GetCurrentGroup();

            lastBuildPrefabCount = 0;
            var levelRoot = GetOrCreateLevelRoot();
            BuildPrefabs(levelRoot);

            lastBuildStatus = $"Prefabs built: {lastBuildPrefabCount}";
            Undo.CollapseUndoOperations(undoGroup);
        }

        #endregion

        #region Validation

        private void ValidateLevelData()
        {
            validationIssues.Clear();

            if (levelData == null)
            {
                validationIssues.Add("No LevelData assigned");
                return;
            }

            // Run LevelData's own validation
            validationIssues.AddRange(levelData.Validate());

            // Check prefab references
            if (prefabDatabase != null && levelData.prefabObjects != null)
            {
                foreach (var obj in levelData.prefabObjects)
                {
                    if (!string.IsNullOrEmpty(obj.prefabId) && !prefabDatabase.HasPrefab(obj.prefabId))
                    {
                        validationIssues.Add($"Prefab ID '{obj.prefabId}' not found in database");
                    }
                }
            }

            // Check tile references
            if (tileDatabase != null && levelData.tilemapLayers != null)
            {
                foreach (var layer in levelData.tilemapLayers)
                {
                    foreach (var tile in layer.tiles)
                    {
                        if (!string.IsNullOrEmpty(tile.tileId) && !tileDatabase.HasTile(tile.tileId))
                        {
                            validationIssues.Add($"Tile ID '{tile.tileId}' in layer '{layer.tilemapId}' not found in database");
                        }
                    }
                }
            }

            // Validate databases
            if (prefabDatabase != null)
            {
                validationIssues.AddRange(prefabDatabase.Validate().Select(i => $"[PrefabDB] {i}"));
            }
            if (tileDatabase != null)
            {
                validationIssues.AddRange(tileDatabase.Validate().Select(i => $"[TileDB] {i}"));
            }
        }

        private void TryAutoFindDatabases()
        {
            if (prefabDatabase == null)
            {
                var guids = AssetDatabase.FindAssets("t:PrefabDatabase");
                if (guids.Length > 0)
                {
                    prefabDatabase = AssetDatabase.LoadAssetAtPath<PrefabDatabase>(
                        AssetDatabase.GUIDToAssetPath(guids[0]));
                }
            }

            if (tileDatabase == null)
            {
                var guids = AssetDatabase.FindAssets("t:TileDatabase");
                if (guids.Length > 0)
                {
                    tileDatabase = AssetDatabase.LoadAssetAtPath<TileDatabase>(
                        AssetDatabase.GUIDToAssetPath(guids[0]));
                }
            }
        }

        #endregion
    }
}
#endif
