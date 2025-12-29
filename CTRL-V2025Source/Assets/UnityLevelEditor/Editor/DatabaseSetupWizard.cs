#if UNITY_EDITOR
using System.Collections.Generic;
using UnityEngine;
using UnityEditor;
using UnityLevelEditor.Data;
using UnityLevelEditor.Databases;

namespace UnityLevelEditor.Editor
{
    /// <summary>
    /// Wizard for quickly creating and populating a PrefabDatabase from a project's prefabs.
    /// </summary>
    public class DatabaseSetupWizard : EditorWindow
    {
        private string databaseName = "MainPrefabDatabase";
        private List<string> prefabFolders = new List<string> { "Assets/Prefabs" };
        private bool includeSubfolders = true;
        private bool autoGenerateIds = true;
        private bool useFolderAsCategory = true;
        private Vector2 scrollPosition;
        private List<FoundPrefab> foundPrefabs = new List<FoundPrefab>();
        private bool hasScanned = false;

        private class FoundPrefab
        {
            public string path;
            public string suggestedId;
            public string category;
            public GameObject prefab;
            public bool include = true;
        }

        [MenuItem("Tools/Level Editor/Database Setup Wizard", false, 150)]
        public static void ShowWindow()
        {
            var window = GetWindow<DatabaseSetupWizard>();
            window.titleContent = new GUIContent("Database Setup");
            window.minSize = new Vector2(500, 400);
            window.Show();
        }

        private void OnGUI()
        {
            EditorGUILayout.LabelField("Prefab Database Setup Wizard", EditorStyles.boldLabel);
            EditorGUILayout.HelpBox(
                "This wizard helps you create a PrefabDatabase from your project's prefabs.",
                MessageType.Info);

            EditorGUILayout.Space(10);

            // Settings
            databaseName = EditorGUILayout.TextField("Database Name", databaseName);
            
            EditorGUILayout.Space(5);
            EditorGUILayout.LabelField("Prefab Folders", EditorStyles.boldLabel);
            
            // Folder list
            for (int i = 0; i < prefabFolders.Count; i++)
            {
                EditorGUILayout.BeginHorizontal();
                prefabFolders[i] = EditorGUILayout.TextField(prefabFolders[i]);
                
                if (GUILayout.Button("Browse", GUILayout.Width(60)))
                {
                    var folder = EditorUtility.OpenFolderPanel("Select Prefab Folder", "Assets", "");
                    if (!string.IsNullOrEmpty(folder))
                    {
                        // Convert to relative path
                        if (folder.StartsWith(Application.dataPath))
                        {
                            folder = "Assets" + folder.Substring(Application.dataPath.Length);
                        }
                        prefabFolders[i] = folder;
                    }
                }
                
                if (GUILayout.Button("-", GUILayout.Width(25)))
                {
                    prefabFolders.RemoveAt(i);
                    break;
                }
                EditorGUILayout.EndHorizontal();
            }
            
            if (GUILayout.Button("+ Add Folder"))
            {
                prefabFolders.Add("Assets/");
            }

            EditorGUILayout.Space(5);
            
            includeSubfolders = EditorGUILayout.Toggle("Include Subfolders", includeSubfolders);
            autoGenerateIds = EditorGUILayout.Toggle("Auto-Generate IDs from Names", autoGenerateIds);
            useFolderAsCategory = EditorGUILayout.Toggle("Use Folder Name as Category", useFolderAsCategory);

            EditorGUILayout.Space(10);

            // Scan button
            if (GUILayout.Button("Scan for Prefabs"))
            {
                ScanForPrefabs();
            }

            // Results
            if (hasScanned)
            {
                EditorGUILayout.Space(10);
                EditorGUILayout.LabelField($"Found {foundPrefabs.Count} Prefabs", EditorStyles.boldLabel);

                scrollPosition = EditorGUILayout.BeginScrollView(scrollPosition, GUILayout.MaxHeight(200));
                
                EditorGUILayout.BeginHorizontal();
                EditorGUILayout.LabelField("Include", GUILayout.Width(50));
                EditorGUILayout.LabelField("ID", GUILayout.Width(150));
                EditorGUILayout.LabelField("Category", GUILayout.Width(100));
                EditorGUILayout.LabelField("Prefab");
                EditorGUILayout.EndHorizontal();

                foreach (var fp in foundPrefabs)
                {
                    EditorGUILayout.BeginHorizontal();
                    fp.include = EditorGUILayout.Toggle(fp.include, GUILayout.Width(50));
                    fp.suggestedId = EditorGUILayout.TextField(fp.suggestedId, GUILayout.Width(150));
                    fp.category = EditorGUILayout.TextField(fp.category, GUILayout.Width(100));
                    GUI.enabled = false;
                    EditorGUILayout.ObjectField(fp.prefab, typeof(GameObject), false);
                    GUI.enabled = true;
                    EditorGUILayout.EndHorizontal();
                }

                EditorGUILayout.EndScrollView();

                EditorGUILayout.Space(10);

                // Select all/none
                EditorGUILayout.BeginHorizontal();
                if (GUILayout.Button("Select All"))
                {
                    foreach (var fp in foundPrefabs) fp.include = true;
                }
                if (GUILayout.Button("Select None"))
                {
                    foreach (var fp in foundPrefabs) fp.include = false;
                }
                EditorGUILayout.EndHorizontal();

                EditorGUILayout.Space(10);

                // Create button
                GUI.enabled = foundPrefabs.Exists(fp => fp.include);
                if (GUILayout.Button("Create Database", GUILayout.Height(30)))
                {
                    CreateDatabase();
                }
                GUI.enabled = true;
            }
        }

        private void ScanForPrefabs()
        {
            foundPrefabs.Clear();
            var searchPaths = prefabFolders.ToArray();
            
            foreach (var folder in prefabFolders)
            {
                if (!AssetDatabase.IsValidFolder(folder))
                    continue;

                var guids = AssetDatabase.FindAssets("t:Prefab", 
                    includeSubfolders ? new[] { folder } : null);

                foreach (var guid in guids)
                {
                    var path = AssetDatabase.GUIDToAssetPath(guid);
                    
                    // If not including subfolders, check path starts with folder
                    if (!includeSubfolders && !path.StartsWith(folder + "/") && path != folder)
                        continue;

                    var prefab = AssetDatabase.LoadAssetAtPath<GameObject>(path);
                    if (prefab == null)
                        continue;

                    // Check if already added
                    if (foundPrefabs.Exists(fp => fp.path == path))
                        continue;

                    var fp = new FoundPrefab
                    {
                        path = path,
                        prefab = prefab,
                        suggestedId = autoGenerateIds ? prefab.name : "",
                        category = useFolderAsCategory ? GetCategoryFromPath(path) : "",
                        include = true
                    };

                    foundPrefabs.Add(fp);
                }
            }

            hasScanned = true;
            Debug.Log($"[DatabaseSetupWizard] Found {foundPrefabs.Count} prefabs");
        }

        private string GetCategoryFromPath(string path)
        {
            var parts = path.Split('/');
            if (parts.Length >= 2)
            {
                // Get the immediate parent folder
                return parts[parts.Length - 2];
            }
            return "";
        }

        private void CreateDatabase()
        {
            var savePath = EditorUtility.SaveFilePanelInProject(
                "Save Prefab Database",
                databaseName,
                "asset",
                "Choose where to save the prefab database");

            if (string.IsNullOrEmpty(savePath))
                return;

            var database = ScriptableObject.CreateInstance<PrefabDatabase>();

            foreach (var fp in foundPrefabs)
            {
                if (!fp.include || fp.prefab == null)
                    continue;

                database.AddEntry(fp.suggestedId, fp.prefab, fp.category);
            }

            AssetDatabase.CreateAsset(database, savePath);
            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();

            Debug.Log($"[DatabaseSetupWizard] Created database at: {savePath}");
            EditorUtility.DisplayDialog("Database Created",
                $"Created prefab database with {foundPrefabs.FindAll(fp => fp.include).Count} entries.",
                "OK");

            Selection.activeObject = database;
            Close();
        }
    }
}
#endif
