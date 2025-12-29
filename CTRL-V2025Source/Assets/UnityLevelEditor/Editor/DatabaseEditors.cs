#if UNITY_EDITOR
using System.Collections.Generic;
using System.IO;
using UnityEngine;
using UnityEditor;
using UnityLevelEditor.Data;
using UnityLevelEditor.Databases;

namespace UnityLevelEditor.Editor
{
    /// <summary>
    /// Custom editor for PrefabDatabase that provides convenient editing features.
    /// </summary>
    [CustomEditor(typeof(PrefabDatabase))]
    public class PrefabDatabaseEditor : UnityEditor.Editor
    {
        private PrefabDatabase database;
        private string searchFilter = "";
        private string categoryFilter = "";
        private Vector2 scrollPosition;
        private bool showAddFromFolder = false;
        private Object folderToScan;

        private void OnEnable()
        {
            database = (PrefabDatabase)target;
        }

        public override void OnInspectorGUI()
        {
            serializedObject.Update();

            DrawHeader();
            EditorGUILayout.Space(10);
            
            DrawToolbar();
            EditorGUILayout.Space(5);
            
            DrawEntryList();
            EditorGUILayout.Space(10);
            
            DrawBulkOperations();
            
            serializedObject.ApplyModifiedProperties();
        }

        private void DrawHeader()
        {
            EditorGUILayout.LabelField("Prefab Database", EditorStyles.boldLabel);
            EditorGUILayout.HelpBox(
                $"Maps string IDs to prefab assets. Total entries: {database.Count}",
                MessageType.Info);
        }

        private void DrawToolbar()
        {
            EditorGUILayout.BeginHorizontal();
            
            EditorGUILayout.LabelField("Search:", GUILayout.Width(50));
            searchFilter = EditorGUILayout.TextField(searchFilter);
            
            if (GUILayout.Button("Clear", GUILayout.Width(50)))
                searchFilter = "";
            
            EditorGUILayout.EndHorizontal();
            
            EditorGUILayout.BeginHorizontal();
            
            EditorGUILayout.LabelField("Category:", GUILayout.Width(50));
            categoryFilter = EditorGUILayout.TextField(categoryFilter);
            
            if (GUILayout.Button("Clear", GUILayout.Width(50)))
                categoryFilter = "";
            
            EditorGUILayout.EndHorizontal();
        }

        private void DrawEntryList()
        {
            var entriesProperty = serializedObject.FindProperty("entries");
            
            EditorGUILayout.BeginVertical(EditorStyles.helpBox);
            
            scrollPosition = EditorGUILayout.BeginScrollView(scrollPosition, GUILayout.MaxHeight(400));
            
            for (int i = 0; i < entriesProperty.arraySize; i++)
            {
                var entry = entriesProperty.GetArrayElementAtIndex(i);
                var idProp = entry.FindPropertyRelative("id");
                var prefabProp = entry.FindPropertyRelative("prefab");
                var categoryProp = entry.FindPropertyRelative("category");
                
                // Apply filters
                if (!string.IsNullOrEmpty(searchFilter))
                {
                    var id = idProp.stringValue.ToLower();
                    var prefabName = prefabProp.objectReferenceValue?.name.ToLower() ?? "";
                    if (!id.Contains(searchFilter.ToLower()) && !prefabName.Contains(searchFilter.ToLower()))
                        continue;
                }
                
                if (!string.IsNullOrEmpty(categoryFilter))
                {
                    if (!categoryProp.stringValue.ToLower().Contains(categoryFilter.ToLower()))
                        continue;
                }
                
                EditorGUILayout.BeginHorizontal();
                
                // Entry fields
                EditorGUILayout.PropertyField(idProp, GUIContent.none, GUILayout.Width(150));
                EditorGUILayout.PropertyField(prefabProp, GUIContent.none);
                EditorGUILayout.PropertyField(categoryProp, GUIContent.none, GUILayout.Width(80));
                
                // Delete button
                if (GUILayout.Button("×", GUILayout.Width(25)))
                {
                    entriesProperty.DeleteArrayElementAtIndex(i);
                    break;
                }
                
                EditorGUILayout.EndHorizontal();
            }
            
            EditorGUILayout.EndScrollView();
            
            // Add new entry button
            EditorGUILayout.Space(5);
            if (GUILayout.Button("+ Add Entry"))
            {
                entriesProperty.InsertArrayElementAtIndex(entriesProperty.arraySize);
            }
            
            EditorGUILayout.EndVertical();
        }

        private void DrawBulkOperations()
        {
            showAddFromFolder = EditorGUILayout.Foldout(showAddFromFolder, "Bulk Operations");
            
            if (showAddFromFolder)
            {
                EditorGUILayout.BeginVertical(EditorStyles.helpBox);
                
                EditorGUILayout.LabelField("Add Prefabs from Folder", EditorStyles.boldLabel);
                
                folderToScan = EditorGUILayout.ObjectField("Folder", folderToScan, typeof(Object), false);
                
                EditorGUILayout.BeginHorizontal();
                
                if (GUILayout.Button("Scan & Add"))
                {
                    AddPrefabsFromFolder();
                }
                
                if (GUILayout.Button("Auto-ID from Names"))
                {
                    AutoGenerateIds();
                }
                
                EditorGUILayout.EndHorizontal();
                
                EditorGUILayout.Space(5);
                
                if (GUILayout.Button("Validate Database"))
                {
                    var issues = database.Validate();
                    if (issues.Count == 0)
                    {
                        Debug.Log("[PrefabDatabase] Validation passed - no issues found");
                    }
                    else
                    {
                        foreach (var issue in issues)
                            Debug.LogWarning($"[PrefabDatabase] {issue}");
                    }
                }
                
                EditorGUILayout.EndVertical();
            }
        }

        private void AddPrefabsFromFolder()
        {
            if (folderToScan == null)
            {
                Debug.LogWarning("No folder selected");
                return;
            }

            var path = AssetDatabase.GetAssetPath(folderToScan);
            if (!AssetDatabase.IsValidFolder(path))
            {
                Debug.LogWarning($"'{path}' is not a valid folder");
                return;
            }

            var guids = AssetDatabase.FindAssets("t:Prefab", new[] { path });
            int added = 0;

            foreach (var guid in guids)
            {
                var prefabPath = AssetDatabase.GUIDToAssetPath(guid);
                var prefab = AssetDatabase.LoadAssetAtPath<GameObject>(prefabPath);
                
                if (prefab != null)
                {
                    var id = prefab.name;
                    if (!database.HasPrefab(id))
                    {
                        database.AddEntry(id, prefab, GetCategoryFromPath(prefabPath));
                        added++;
                    }
                }
            }

            EditorUtility.SetDirty(database);
            Debug.Log($"[PrefabDatabase] Added {added} prefabs from folder");
        }

        private string GetCategoryFromPath(string path)
        {
            var directory = Path.GetDirectoryName(path);
            var parts = directory.Split(Path.DirectorySeparatorChar, Path.AltDirectorySeparatorChar);
            return parts.Length > 0 ? parts[parts.Length - 1] : "";
        }

        private void AutoGenerateIds()
        {
            var entries = database.GetAllEntries();
            int updated = 0;

            foreach (var entry in entries)
            {
                if (entry.prefab != null && string.IsNullOrEmpty(entry.id))
                {
                    // This will be handled by direct property modification
                }
            }

            var entriesProperty = serializedObject.FindProperty("entries");
            for (int i = 0; i < entriesProperty.arraySize; i++)
            {
                var entry = entriesProperty.GetArrayElementAtIndex(i);
                var idProp = entry.FindPropertyRelative("id");
                var prefabProp = entry.FindPropertyRelative("prefab");

                if (prefabProp.objectReferenceValue != null && string.IsNullOrEmpty(idProp.stringValue))
                {
                    idProp.stringValue = prefabProp.objectReferenceValue.name;
                    updated++;
                }
            }

            serializedObject.ApplyModifiedProperties();
            Debug.Log($"[PrefabDatabase] Auto-generated {updated} IDs from prefab names");
        }
    }

    /// <summary>
    /// Custom editor for TileDatabase with similar features.
    /// </summary>
    [CustomEditor(typeof(TileDatabase))]
    public class TileDatabaseEditor : UnityEditor.Editor
    {
        private TileDatabase database;
        private string searchFilter = "";
        private Vector2 scrollPosition;

        private void OnEnable()
        {
            database = (TileDatabase)target;
        }

        public override void OnInspectorGUI()
        {
            serializedObject.Update();

            EditorGUILayout.LabelField("Tile Database", EditorStyles.boldLabel);
            EditorGUILayout.HelpBox(
                $"Maps string IDs to TileBase assets. Total entries: {database.Count}",
                MessageType.Info);

            EditorGUILayout.Space(5);
            
            // Search
            EditorGUILayout.BeginHorizontal();
            EditorGUILayout.LabelField("Search:", GUILayout.Width(50));
            searchFilter = EditorGUILayout.TextField(searchFilter);
            if (GUILayout.Button("Clear", GUILayout.Width(50)))
                searchFilter = "";
            EditorGUILayout.EndHorizontal();

            EditorGUILayout.Space(5);

            // Draw default property with search filter
            var entriesProperty = serializedObject.FindProperty("entries");
            
            EditorGUILayout.BeginVertical(EditorStyles.helpBox);
            scrollPosition = EditorGUILayout.BeginScrollView(scrollPosition, GUILayout.MaxHeight(400));
            
            for (int i = 0; i < entriesProperty.arraySize; i++)
            {
                var entry = entriesProperty.GetArrayElementAtIndex(i);
                var idProp = entry.FindPropertyRelative("id");
                var tileProp = entry.FindPropertyRelative("tile");
                var categoryProp = entry.FindPropertyRelative("category");
                
                if (!string.IsNullOrEmpty(searchFilter))
                {
                    var id = idProp.stringValue.ToLower();
                    var tileName = tileProp.objectReferenceValue?.name.ToLower() ?? "";
                    if (!id.Contains(searchFilter.ToLower()) && !tileName.Contains(searchFilter.ToLower()))
                        continue;
                }
                
                EditorGUILayout.BeginHorizontal();
                EditorGUILayout.PropertyField(idProp, GUIContent.none, GUILayout.Width(150));
                EditorGUILayout.PropertyField(tileProp, GUIContent.none);
                EditorGUILayout.PropertyField(categoryProp, GUIContent.none, GUILayout.Width(80));
                
                if (GUILayout.Button("×", GUILayout.Width(25)))
                {
                    entriesProperty.DeleteArrayElementAtIndex(i);
                    break;
                }
                EditorGUILayout.EndHorizontal();
            }
            
            EditorGUILayout.EndScrollView();
            
            if (GUILayout.Button("+ Add Entry"))
            {
                entriesProperty.InsertArrayElementAtIndex(entriesProperty.arraySize);
            }
            
            EditorGUILayout.EndVertical();

            EditorGUILayout.Space(10);
            
            if (GUILayout.Button("Validate Database"))
            {
                var issues = database.Validate();
                if (issues.Count == 0)
                    Debug.Log("[TileDatabase] Validation passed");
                else
                    foreach (var issue in issues)
                        Debug.LogWarning($"[TileDatabase] {issue}");
            }

            serializedObject.ApplyModifiedProperties();
        }
    }

    /// <summary>
    /// Custom editor for LevelData to provide a better editing experience.
    /// </summary>
    [CustomEditor(typeof(LevelData))]
    public class LevelDataEditor : UnityEditor.Editor
    {
        private LevelData levelData;
        private bool showPlayerSettings = true;
        private bool showCameraSettings = true;
        private bool showTilemapSettings = true;
        private bool showPrefabSettings = true;

        private void OnEnable()
        {
            levelData = (LevelData)target;
        }

        public override void OnInspectorGUI()
        {
            serializedObject.Update();

            DrawHeader();
            EditorGUILayout.Space(10);

            // Metadata
            EditorGUILayout.PropertyField(serializedObject.FindProperty("levelId"));
            EditorGUILayout.PropertyField(serializedObject.FindProperty("levelName"));
            EditorGUILayout.PropertyField(serializedObject.FindProperty("description"));

            EditorGUILayout.Space(10);

            // Player Spawn
            showPlayerSettings = EditorGUILayout.Foldout(showPlayerSettings, "Player Spawn", true);
            if (showPlayerSettings)
            {
                EditorGUI.indentLevel++;
                EditorGUILayout.PropertyField(serializedObject.FindProperty("playerSpawn"), true);
                EditorGUI.indentLevel--;
            }

            EditorGUILayout.Space(5);

            // Camera Config
            showCameraSettings = EditorGUILayout.Foldout(showCameraSettings, "Camera Configuration", true);
            if (showCameraSettings)
            {
                EditorGUI.indentLevel++;
                EditorGUILayout.PropertyField(serializedObject.FindProperty("cameraConfig"), true);
                EditorGUI.indentLevel--;
            }

            EditorGUILayout.Space(5);

            // Tilemap Layers
            showTilemapSettings = EditorGUILayout.Foldout(showTilemapSettings, 
                $"Tilemap Layers ({levelData.tilemapLayers?.Count ?? 0})", true);
            if (showTilemapSettings)
            {
                EditorGUI.indentLevel++;
                EditorGUILayout.PropertyField(serializedObject.FindProperty("tilemapLayers"), true);
                EditorGUI.indentLevel--;
            }

            EditorGUILayout.Space(5);

            // Prefab Objects
            showPrefabSettings = EditorGUILayout.Foldout(showPrefabSettings, 
                $"Prefab Objects ({levelData.prefabObjects?.Count ?? 0})", true);
            if (showPrefabSettings)
            {
                EditorGUI.indentLevel++;
                EditorGUILayout.PropertyField(serializedObject.FindProperty("prefabObjects"), true);
                EditorGUI.indentLevel--;
            }

            EditorGUILayout.Space(10);

            DrawValidationButton();

            serializedObject.ApplyModifiedProperties();
        }

        private void DrawHeader()
        {
            EditorGUILayout.LabelField("Level Data", EditorStyles.boldLabel);
            
            var info = $"Player spawn: {(levelData.playerSpawn?.hasCustomSpawn == true ? "Custom" : "Default")} | " +
                       $"Camera bounds: {(levelData.cameraConfig?.useBounds == true ? "Custom" : "None")}";
            EditorGUILayout.HelpBox(info, MessageType.None);
        }

        private void DrawValidationButton()
        {
            if (GUILayout.Button("Validate Level Data"))
            {
                var issues = levelData.Validate();
                if (issues.Count == 0)
                {
                    Debug.Log($"[LevelData] '{levelData.levelId}' validation passed");
                    EditorUtility.DisplayDialog("Validation Passed", "No issues found in level data.", "OK");
                }
                else
                {
                    var message = string.Join("\n", issues);
                    Debug.LogWarning($"[LevelData] Validation issues:\n{message}");
                    EditorUtility.DisplayDialog("Validation Issues", 
                        $"Found {issues.Count} issue(s):\n\n{message}", "OK");
                }
            }
        }
    }
}
#endif
