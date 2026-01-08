using UnityEngine;
using UnityEditor;
using System.Collections.Generic;
using System.Linq;

namespace AudioSystem.Editor
{
    /// <summary>
    /// Editor window to view and manage which sounds belong to each audio category.
    /// Provides a visual overview and allows reassigning sounds between categories.
    /// </summary>
    public class AudioCategoryManager : EditorWindow
    {
        private Vector2 scrollPosition;
        private Dictionary<AutoAudioMixerAssigner.AudioCategory, List<AudioSource>> categorizedSounds;
        private Dictionary<AutoAudioMixerAssigner.AudioCategory, List<AudioClip>> categorizedClips;
        private Dictionary<AutoAudioMixerAssigner.AudioCategory, bool> categoryFoldouts;
        private List<AudioSource> unassignedSounds;
        private List<AudioClip> allProjectClips;
        private List<AudioClip> unassignedClips;
        private Dictionary<string, AutoAudioMixerAssigner.AudioCategory?> clipAssignments; // null = unassigned
        private bool showUnassigned = true;
        private bool showProjectClips = true;
        private bool autoRefresh = true;
        private string searchFilter = "";
        private AutoAudioMixerAssigner.AudioCategory? selectedCategory = null;
        private int viewMode = 0; // 0 = AudioSources, 1 = Audio Files, 2 = Both
        private const string PREFS_KEY = "AudioCategoryManager_Assignments";

        [MenuItem("Tools/Audio System/Category Manager")]
        public static void ShowWindow()
        {
            var window = GetWindow<AudioCategoryManager>("Audio Category Manager");
            window.minSize = new Vector2(400, 300);
            window.Show();
        }

        private void OnEnable()
        {
            InitializeFoldouts();
            LoadClipAssignments();
            RefreshSoundList();
        }

        private void OnDisable()
        {
            SaveClipAssignments();
        }

        private void OnGUI()
        {
            DrawToolbar();
            EditorGUILayout.Space();

            if (categorizedSounds == null || autoRefresh)
            {
                RefreshSoundList();
            }

            DrawStatistics();
            EditorGUILayout.Space();

            scrollPosition = EditorGUILayout.BeginScrollView(scrollPosition);
            
            DrawCategoryGroups();
            
            if (showUnassigned && unassignedSounds != null && unassignedSounds.Count > 0)
            {
                DrawUnassignedGroup();
            }

            if (viewMode == 1 || viewMode == 2) // Show unassigned audio files
            {
                if (unassignedClips != null && unassignedClips.Count > 0)
                {
                    DrawUnassignedClipsGroup();
                }
            }

            EditorGUILayout.EndScrollView();
        }

        private void DrawToolbar()
        {
            EditorGUILayout.BeginHorizontal(EditorStyles.toolbar);

            if (GUILayout.Button("Refresh", EditorStyles.toolbarButton, GUILayout.Width(60)))
            {
                RefreshSoundList();
            }

            GUILayout.Space(10);

            // View mode selector
            string[] viewModeOptions = { "AudioSources", "Audio Files", "Both" };
            EditorGUI.BeginChangeCheck();
            viewMode = GUILayout.SelectionGrid(viewMode, viewModeOptions, 3, EditorStyles.toolbarButton, GUILayout.Width(280));
            if (EditorGUI.EndChangeCheck())
            {
                RefreshSoundList();
            }

            GUILayout.Space(10);

            EditorGUI.BeginChangeCheck();
            autoRefresh = GUILayout.Toggle(autoRefresh, "Auto-Refresh", EditorStyles.toolbarButton, GUILayout.Width(100));
            if (EditorGUI.EndChangeCheck() && autoRefresh)
            {
                RefreshSoundList();
            }

            GUILayout.FlexibleSpace();

            GUILayout.Label("Search:", GUILayout.Width(50));
            EditorGUI.BeginChangeCheck();
            searchFilter = GUILayout.TextField(searchFilter, EditorStyles.toolbarSearchField, GUILayout.Width(150));
            if (EditorGUI.EndChangeCheck() || string.IsNullOrEmpty(searchFilter))
            {
                Repaint();
            }

            if (GUILayout.Button("×", EditorStyles.toolbarButton, GUILayout.Width(20)))
            {
                searchFilter = "";
                GUI.FocusControl(null);
            }

            EditorGUILayout.EndHorizontal();
        }

        private void DrawStatistics()
        {
            if (categorizedSounds == null)
                return;

            EditorGUILayout.BeginVertical(EditorStyles.helpBox);
            
            EditorGUILayout.LabelField("Audio Statistics", EditorStyles.boldLabel);
            
            if (viewMode == 0 || viewMode == 2) // AudioSources or Both
            {
                int totalAssigned = categorizedSounds.Sum(kvp => kvp.Value.Count);
                int totalUnassigned = unassignedSounds?.Count ?? 0;
                int totalSounds = totalAssigned + totalUnassigned;

                EditorGUILayout.LabelField($"Total AudioSources: {totalSounds}");
                EditorGUILayout.LabelField($"Assigned: {totalAssigned} | Unassigned: {totalUnassigned}");

                if (totalSounds > 0)
                {
                    float percentage = (float)totalAssigned / totalSounds * 100f;
                    EditorGUILayout.LabelField($"Assignment Rate: {percentage:F1}%");
                }
            }

            if (viewMode == 1 || viewMode == 2) // Audio Files or Both
            {
                if (viewMode == 2) EditorGUILayout.Space();
                
                int totalClips = allProjectClips?.Count ?? 0;
                int categorizedClipsCount = categorizedClips?.Sum(kvp => kvp.Value.Count) ?? 0;
                
                EditorGUILayout.LabelField($"Total Audio Files in Project: {totalClips}");
                EditorGUILayout.LabelField($"Files by Category: {categorizedClipsCount}");
            }

            EditorGUILayout.EndVertical();
        }

        private void DrawCategoryGroups()
        {
            foreach (var category in System.Enum.GetValues(typeof(AutoAudioMixerAssigner.AudioCategory))
                .Cast<AutoAudioMixerAssigner.AudioCategory>())
            {
                if (viewMode == 0 || viewMode == 2) // Show AudioSources
                {
                    if (categorizedSounds != null && categorizedSounds.ContainsKey(category))
                    {
                        var soundsInCategory = categorizedSounds[category];
                        
                        // Apply search filter
                        var filteredSounds = string.IsNullOrEmpty(searchFilter) 
                            ? soundsInCategory 
                            : soundsInCategory.Where(s => s != null && s.gameObject.name.ToLower().Contains(searchFilter.ToLower())).ToList();

                        if (filteredSounds.Count > 0 || string.IsNullOrEmpty(searchFilter))
                        {
                            DrawCategoryGroup(category, filteredSounds);
                        }
                    }
                }

                if (viewMode == 1 || viewMode == 2) // Show Audio Files
                {
                    if (categorizedClips != null && categorizedClips.ContainsKey(category))
                    {
                        var clipsInCategory = categorizedClips[category];
                        
                        // Apply search filter
                        var filteredClips = string.IsNullOrEmpty(searchFilter) 
                            ? clipsInCategory 
                            : clipsInCategory.Where(c => c != null && c.name.ToLower().Contains(searchFilter.ToLower())).ToList();

                        if (filteredClips.Count > 0 || string.IsNullOrEmpty(searchFilter))
                        {
                            DrawAudioClipsGroup(category, filteredClips);
                        }
                    }
                }
            }

            // Show unassigned audio clips
            if ((viewMode == 1 || viewMode == 2) && unassignedClips != null && unassignedClips.Count > 0)
            {
                // Apply search filter
                var filteredUnassigned = string.IsNullOrEmpty(searchFilter)
                    ? unassignedClips
                    : unassignedClips.Where(c => c != null && c.name.ToLower().Contains(searchFilter.ToLower())).ToList();

                if (filteredUnassigned.Count > 0)
                {
                    DrawUnassignedClipsGroup();
                }
            }
        }

        private void DrawCategoryGroup(AutoAudioMixerAssigner.AudioCategory category, List<AudioSource> sounds)
        {
            EditorGUILayout.BeginVertical(EditorStyles.helpBox);

            // Category header with icon and count
            EditorGUILayout.BeginHorizontal();

            string icon = GetCategoryIcon(category);
            Color categoryColor = GetCategoryColor(category);
            
            GUI.color = categoryColor;
            bool foldout = categoryFoldouts[category];
            foldout = EditorGUILayout.Foldout(foldout, $"{icon} {category} ({sounds.Count})", true, EditorStyles.foldoutHeader);
            categoryFoldouts[category] = foldout;
            GUI.color = Color.white;

            if (GUILayout.Button("Select All", EditorStyles.miniButton, GUILayout.Width(70)))
            {
                Selection.objects = sounds.Where(s => s != null).Select(s => s.gameObject).ToArray();
            }

            EditorGUILayout.EndHorizontal();

            if (foldout)
            {
                EditorGUI.indentLevel++;

                if (sounds.Count == 0)
                {
                    EditorGUILayout.LabelField("No sounds in this category", EditorStyles.miniLabel);
                }
                else
                {
                    foreach (var audioSource in sounds)
                    {
                        if (audioSource == null)
                            continue;

                        DrawAudioSourceItem(audioSource, category);
                    }
                }

                // Add sound button
                EditorGUILayout.Space(5);
                if (GUILayout.Button($"+ Add AudioSource to {category}", EditorStyles.miniButton))
                {
                    ShowAddSoundMenu(category);
                }

                EditorGUI.indentLevel--;
            }

            EditorGUILayout.EndVertical();
            EditorGUILayout.Space(5);
        }

        private void DrawAudioClipsGroup(AutoAudioMixerAssigner.AudioCategory category, List<AudioClip> clips)
        {
            EditorGUILayout.BeginVertical(EditorStyles.helpBox);

            // Category header with icon and count
            EditorGUILayout.BeginHorizontal();

            string icon = GetCategoryIcon(category);
            Color categoryColor = GetCategoryColor(category);
            
            GUI.color = categoryColor;
            bool foldout = categoryFoldouts[category];
            foldout = EditorGUILayout.Foldout(foldout, $"{icon} {category} - Audio Files ({clips.Count})", true, EditorStyles.foldoutHeader);
            categoryFoldouts[category] = foldout;
            GUI.color = Color.white;

            EditorGUILayout.EndHorizontal();

            if (foldout)
            {
                EditorGUI.indentLevel++;

                if (clips.Count == 0)
                {
                    EditorGUILayout.LabelField("No audio files detected in this category", EditorStyles.miniLabel);
                }
                else
                {
                    foreach (var clip in clips)
                    {
                        if (clip == null)
                            continue;

                        DrawAudioClipItem(clip, category);
                    }
                }

                EditorGUI.indentLevel--;
            }

            EditorGUILayout.EndVertical();
            EditorGUILayout.Space(5);
        }

        private void DrawAudioClipItem(AudioClip clip, AutoAudioMixerAssigner.AudioCategory currentCategory)
        {
            EditorGUILayout.BeginHorizontal();

            // Ping button
            if (GUILayout.Button("◉", EditorStyles.miniButtonLeft, GUILayout.Width(25)))
            {
                EditorGUIUtility.PingObject(clip);
                Selection.activeObject = clip;
            }

            // Clip info
            EditorGUILayout.BeginVertical();
            EditorGUILayout.LabelField(clip.name, EditorStyles.boldLabel);
            
            string path = AssetDatabase.GetAssetPath(clip);
            EditorGUILayout.LabelField($"  Path: {path}", EditorStyles.miniLabel);
            
            // Show duration and format
            float duration = clip.length;
            int minutes = Mathf.FloorToInt(duration / 60f);
            int seconds = Mathf.FloorToInt(duration % 60f);
            EditorGUILayout.LabelField($"  Duration: {minutes}:{seconds:00} | Channels: {clip.channels} | {clip.frequency}Hz", EditorStyles.miniLabel);
            
            EditorGUILayout.EndVertical();

            GUILayout.FlexibleSpace();

            // Category dropdown to change category
            EditorGUI.BeginChangeCheck();
            var newCategory = (AutoAudioMixerAssigner.AudioCategory)EditorGUILayout.EnumPopup(
                currentCategory, GUILayout.Width(100));
            if (EditorGUI.EndChangeCheck())
            {
                AssignClipToCategory(clip, newCategory);
            }

            // Unassign button
            if (GUILayout.Button("Unassign", EditorStyles.miniButtonMid, GUILayout.Width(70)))
            {
                UnassignClip(clip);
            }

            // Play/Stop button
            if (GUILayout.Button("▶", EditorStyles.miniButtonRight, GUILayout.Width(30)))
            {
                PlayClip(clip);
            }

            EditorGUILayout.EndHorizontal();
            EditorGUILayout.Space(2);
        }

        private void PlayClip(AudioClip clip)
        {
            // Use reflection to access internal Unity audio preview functionality
            var unityEditorAssembly = typeof(AudioImporter).Assembly;
            var audioUtilClass = unityEditorAssembly.GetType("UnityEditor.AudioUtil");
            var method = audioUtilClass.GetMethod(
                "PlayPreviewClip",
                System.Reflection.BindingFlags.Static | System.Reflection.BindingFlags.Public,
                null,
                new System.Type[] { typeof(AudioClip), typeof(int), typeof(bool) },
                null
            );
            
            if (method != null)
            {
                method.Invoke(null, new object[] { clip, 0, false });
            }
        }

        private void DrawAudioSourceItem(AudioSource audioSource, AutoAudioMixerAssigner.AudioCategory currentCategory)
        {
            EditorGUILayout.BeginHorizontal();

            // Ping button
            if (GUILayout.Button("◉", EditorStyles.miniButtonLeft, GUILayout.Width(25)))
            {
                EditorGUIUtility.PingObject(audioSource.gameObject);
                Selection.activeGameObject = audioSource.gameObject;
            }

            // Sound name and clip info
            EditorGUILayout.BeginVertical();
            EditorGUILayout.LabelField(audioSource.gameObject.name, EditorStyles.boldLabel);
            
            if (audioSource.clip != null)
            {
                EditorGUILayout.LabelField($"  Clip: {audioSource.clip.name}", EditorStyles.miniLabel);
            }
            else
            {
                EditorGUILayout.LabelField("  No clip assigned", EditorStyles.miniLabel);
            }
            EditorGUILayout.EndVertical();

            GUILayout.FlexibleSpace();

            // Category dropdown to change category
            EditorGUI.BeginChangeCheck();
            var newCategory = (AutoAudioMixerAssigner.AudioCategory)EditorGUILayout.EnumPopup(
                currentCategory, GUILayout.Width(100));
            if (EditorGUI.EndChangeCheck())
            {
                ChangeSoundCategory(audioSource, newCategory);
            }

            // Remove button
            if (GUILayout.Button("×", EditorStyles.miniButtonRight, GUILayout.Width(25)))
            {
                RemoveCategoryAssigner(audioSource);
            }

            EditorGUILayout.EndHorizontal();
            EditorGUILayout.Space(2);
        }

        private void DrawUnassignedGroup()
        {
            EditorGUILayout.BeginVertical(EditorStyles.helpBox);

            EditorGUILayout.BeginHorizontal();
            
            GUI.color = new Color(1f, 0.7f, 0.3f);
            showUnassigned = EditorGUILayout.Foldout(showUnassigned, $"⚠ Unassigned AudioSources ({unassignedSounds.Count})", true, EditorStyles.foldoutHeader);
            GUI.color = Color.white;

            if (GUILayout.Button("Assign All to SFX", EditorStyles.miniButton, GUILayout.Width(120)))
            {
                AssignAllUnassigned(AutoAudioMixerAssigner.AudioCategory.SFX);
            }

            EditorGUILayout.EndHorizontal();

            if (showUnassigned)
            {
                EditorGUI.indentLevel++;

                foreach (var audioSource in unassignedSounds)
                {
                    if (audioSource == null)
                        continue;

                    EditorGUILayout.BeginHorizontal();

                    if (GUILayout.Button("◉", EditorStyles.miniButtonLeft, GUILayout.Width(25)))
                    {
                        EditorGUIUtility.PingObject(audioSource.gameObject);
                        Selection.activeGameObject = audioSource.gameObject;
                    }

                    EditorGUILayout.LabelField(audioSource.gameObject.name);

                    GUILayout.FlexibleSpace();

                    // Add to category dropdown
                    if (GUILayout.Button("Assign to...", EditorStyles.miniButton, GUILayout.Width(80)))
                    {
                        ShowAssignToCategoryMenu(audioSource);
                    }

                    EditorGUILayout.EndHorizontal();
                }

                EditorGUI.indentLevel--;
            }

            EditorGUILayout.EndVertical();
        }

        private void RefreshSoundList()
        {
            categorizedSounds = new Dictionary<AutoAudioMixerAssigner.AudioCategory, List<AudioSource>>();
            categorizedClips = new Dictionary<AutoAudioMixerAssigner.AudioCategory, List<AudioClip>>();
            unassignedSounds = new List<AudioSource>();
            unassignedClips = new List<AudioClip>();
            allProjectClips = new List<AudioClip>();

            // Initialize categories
            foreach (AutoAudioMixerAssigner.AudioCategory category in System.Enum.GetValues(typeof(AutoAudioMixerAssigner.AudioCategory)))
            {
                categorizedSounds[category] = new List<AudioSource>();
                categorizedClips[category] = new List<AudioClip>();
            }

            // Find all AudioSources in the scene (including inactive)
            if (viewMode == 0 || viewMode == 2)
            {
                AudioSource[] allAudioSources = FindObjectsOfType<AudioSource>(true);

                foreach (var audioSource in allAudioSources)
                {
                    var assigner = audioSource.GetComponent<AutoAudioMixerAssigner>();
                    
                    if (assigner != null)
                    {
                        var category = assigner.Category;
                        categorizedSounds[category].Add(audioSource);
                    }
                    else
                    {
                        unassignedSounds.Add(audioSource);
                    }
                }
            }

            // Find all AudioClips in the project
            if (viewMode == 1 || viewMode == 2)
            {
                string[] guids = AssetDatabase.FindAssets("t:AudioClip");
                foreach (string guid in guids)
                {
                    string path = AssetDatabase.GUIDToAssetPath(guid);
                    AudioClip clip = AssetDatabase.LoadAssetAtPath<AudioClip>(path);
                    if (clip != null)
                    {
                        allProjectClips.Add(clip);
                        
                        // Check if manually assigned
                        string clipKey = AssetDatabase.AssetPathToGUID(path);
                        if (clipAssignments != null && clipAssignments.ContainsKey(clipKey))
                        {
                            var assignment = clipAssignments[clipKey];
                            if (assignment.HasValue)
                            {
                                categorizedClips[assignment.Value].Add(clip);
                            }
                            else
                            {
                                unassignedClips.Add(clip);
                            }
                        }
                        else
                        {
                            // Not manually assigned - leave unassigned
                            unassignedClips.Add(clip);
                        }
                    }
                }
            }

            Repaint();
        }

        private AutoAudioMixerAssigner.AudioCategory DetectCategoryFromName(string clipName, string path)
        {
            string lowerName = clipName.ToLower();
            string lowerPath = path.ToLower();

            // Check by name patterns
            if (lowerName.Contains("music") || lowerName.Contains("theme") || lowerName.Contains("bgm") || 
                lowerPath.Contains("/music/") || lowerName.Contains("level") && lowerName.Contains("music"))
            {
                return AutoAudioMixerAssigner.AudioCategory.Music;
            }
            else if (lowerName.Contains("ambient") || lowerName.Contains("atmosphere") || lowerPath.Contains("/ambient/"))
            {
                return AutoAudioMixerAssigner.AudioCategory.Ambient;
            }
            else if (lowerName.Contains("ui") || lowerName.Contains("button") || lowerName.Contains("click") || 
                     lowerName.Contains("menu") || lowerPath.Contains("/ui/"))
            {
                return AutoAudioMixerAssigner.AudioCategory.UI;
            }
            else if (lowerName.Contains("voice") || lowerName.Contains("dialogue") || lowerName.Contains("speech") || 
                     lowerPath.Contains("/voice/"))
            {
                return AutoAudioMixerAssigner.AudioCategory.Voice;
            }
            else
            {
                // Default to SFX
                return AutoAudioMixerAssigner.AudioCategory.SFX;
            }
        }

        private void InitializeFoldouts()
        {
            categoryFoldouts = new Dictionary<AutoAudioMixerAssigner.AudioCategory, bool>();
            
            foreach (AutoAudioMixerAssigner.AudioCategory category in System.Enum.GetValues(typeof(AutoAudioMixerAssigner.AudioCategory)))
            {
                categoryFoldouts[category] = true; // All expanded by default
            }
        }

        private void ChangeSoundCategory(AudioSource audioSource, AutoAudioMixerAssigner.AudioCategory newCategory)
        {
            var assigner = audioSource.GetComponent<AutoAudioMixerAssigner>();
            
            if (assigner != null)
            {
                Undo.RecordObject(assigner, "Change Audio Category");
                assigner.SetCategory(newCategory);
                EditorUtility.SetDirty(assigner);
                RefreshSoundList();
            }
        }

        private void RemoveCategoryAssigner(AudioSource audioSource)
        {
            if (EditorUtility.DisplayDialog("Remove Category Assignment", 
                $"Remove AutoAudioMixerAssigner from '{audioSource.gameObject.name}'?\n\n" +
                "The AudioSource will become unassigned.", 
                "Remove", "Cancel"))
            {
                var assigner = audioSource.GetComponent<AutoAudioMixerAssigner>();
                if (assigner != null)
                {
                    Undo.DestroyObjectImmediate(assigner);
                    RefreshSoundList();
                }
            }
        }

        private void ShowAddSoundMenu(AutoAudioMixerAssigner.AudioCategory category)
        {
            GenericMenu menu = new GenericMenu();

            if (unassignedSounds.Count > 0)
            {
                foreach (var audioSource in unassignedSounds)
                {
                    if (audioSource != null)
                    {
                        menu.AddItem(new GUIContent(audioSource.gameObject.name), false, () =>
                        {
                            AddSoundToCategory(audioSource, category);
                        });
                    }
                }
            }
            else
            {
                menu.AddDisabledItem(new GUIContent("No unassigned AudioSources"));
            }

            menu.ShowAsContext();
        }

        private void ShowAssignToCategoryMenu(AudioSource audioSource)
        {
            GenericMenu menu = new GenericMenu();

            foreach (AutoAudioMixerAssigner.AudioCategory category in System.Enum.GetValues(typeof(AutoAudioMixerAssigner.AudioCategory)))
            {
                menu.AddItem(new GUIContent(category.ToString()), false, () =>
                {
                    AddSoundToCategory(audioSource, category);
                });
            }

            menu.ShowAsContext();
        }

        private void AddSoundToCategory(AudioSource audioSource, AutoAudioMixerAssigner.AudioCategory category)
        {
            var assigner = audioSource.GetComponent<AutoAudioMixerAssigner>();
            
            if (assigner == null)
            {
                assigner = Undo.AddComponent<AutoAudioMixerAssigner>(audioSource.gameObject);
            }

            // Set the category
            var categoryField = typeof(AutoAudioMixerAssigner).GetField("category", 
                System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance);
            
            if (categoryField != null)
            {
                Undo.RecordObject(assigner, "Assign Audio Category");
                categoryField.SetValue(assigner, category);
                EditorUtility.SetDirty(assigner);
            }

            RefreshSoundList();
        }

        private void AssignAllUnassigned(AutoAudioMixerAssigner.AudioCategory category)
        {
            if (EditorUtility.DisplayDialog(
                "Assign All Unassigned",
                $"Assign all {unassignedSounds.Count} unassigned AudioSources to '{category}' category?",
                "Assign",
                "Cancel"))
            {
                foreach (var audioSource in unassignedSounds.ToList())
                {
                    if (audioSource != null)
                    {
                        AddSoundToCategory(audioSource, category);
                    }
                }

                RefreshSoundList();
            }
        }


        private string GetCategoryIcon(AutoAudioMixerAssigner.AudioCategory category)
        {
            switch (category)
            {
                case AutoAudioMixerAssigner.AudioCategory.Music: return "🎵";
                case AutoAudioMixerAssigner.AudioCategory.SFX: return "💥";
                case AutoAudioMixerAssigner.AudioCategory.Ambient: return "🌊";
                case AutoAudioMixerAssigner.AudioCategory.UI: return "🖱️";
                case AutoAudioMixerAssigner.AudioCategory.Voice: return "🎤";
                default: return "🔊";
            }
        }

        private Color GetCategoryColor(AutoAudioMixerAssigner.AudioCategory category)
        {
            switch (category)
            {
                case AutoAudioMixerAssigner.AudioCategory.Music: return new Color(0.6f, 0.8f, 1f);
                case AutoAudioMixerAssigner.AudioCategory.SFX: return new Color(1f, 0.6f, 0.4f);
                case AutoAudioMixerAssigner.AudioCategory.Ambient: return new Color(0.6f, 1f, 0.8f);
                case AutoAudioMixerAssigner.AudioCategory.UI: return new Color(1f, 1f, 0.6f);
                case AutoAudioMixerAssigner.AudioCategory.Voice: return new Color(1f, 0.8f, 1f);
                default: return Color.white;
            }
        }

        private void DrawUnassignedClipsGroup()
        {
            EditorGUILayout.BeginVertical(EditorStyles.helpBox);

            EditorGUILayout.BeginHorizontal();
            
            GUI.color = new Color(1f, 0.7f, 0.3f);
            bool foldout = EditorGUILayout.Foldout(true, $"⚠ Unassigned Audio Files ({unassignedClips.Count})", true, EditorStyles.foldoutHeader);
            GUI.color = Color.white;

            if (GUILayout.Button("Assign All to SFX", EditorStyles.miniButton, GUILayout.Width(120)))
            {
                AssignAllClipsToCategory(AutoAudioMixerAssigner.AudioCategory.SFX);
            }

            EditorGUILayout.EndHorizontal();

            if (foldout)
            {
                EditorGUI.indentLevel++;

                foreach (var clip in unassignedClips)
                {
                    if (clip == null)
                        continue;

                    DrawUnassignedClipItem(clip);
                }

                EditorGUI.indentLevel--;
            }

            EditorGUILayout.EndVertical();
        }

        private void DrawUnassignedClipItem(AudioClip clip)
        {
            EditorGUILayout.BeginHorizontal();

            if (GUILayout.Button("◉", EditorStyles.miniButtonLeft, GUILayout.Width(25)))
            {
                EditorGUIUtility.PingObject(clip);
                Selection.activeObject = clip;
            }

            EditorGUILayout.LabelField(clip.name);

            GUILayout.FlexibleSpace();

            // Assign to category menu
            if (GUILayout.Button("Assign to...", EditorStyles.miniButton, GUILayout.Width(80)))
            {
                ShowAssignClipToCategoryMenu(clip);
            }

            // Play button
            if (GUILayout.Button("▶", EditorStyles.miniButtonRight, GUILayout.Width(30)))
            {
                PlayClip(clip);
            }

            EditorGUILayout.EndHorizontal();
        }

        private void ShowAssignClipToCategoryMenu(AudioClip clip)
        {
            GenericMenu menu = new GenericMenu();

            foreach (AutoAudioMixerAssigner.AudioCategory category in System.Enum.GetValues(typeof(AutoAudioMixerAssigner.AudioCategory)))
            {
                menu.AddItem(new GUIContent(category.ToString()), false, () =>
                {
                    AssignClipToCategory(clip, category);
                });
            }

            menu.ShowAsContext();
        }

        private void AssignClipToCategory(AudioClip clip, AutoAudioMixerAssigner.AudioCategory category)
        {
            string clipKey = AssetDatabase.AssetPathToGUID(AssetDatabase.GetAssetPath(clip));
            if (clipAssignments == null)
                clipAssignments = new Dictionary<string, AutoAudioMixerAssigner.AudioCategory?>();
            
            clipAssignments[clipKey] = category;
            SaveClipAssignments();
            RefreshSoundList();
        }

        private void UnassignClip(AudioClip clip)
        {
            string clipKey = AssetDatabase.AssetPathToGUID(AssetDatabase.GetAssetPath(clip));
            if (clipAssignments == null)
                clipAssignments = new Dictionary<string, AutoAudioMixerAssigner.AudioCategory?>();
            
            clipAssignments[clipKey] = null; // null = unassigned
            SaveClipAssignments();
            RefreshSoundList();
        }

        private void AssignAllClipsToCategory(AutoAudioMixerAssigner.AudioCategory category)
        {
            if (EditorUtility.DisplayDialog(
                "Assign All Audio Files",
                $"Assign all {unassignedClips.Count} unassigned audio files to '{category}' category?",
                "Assign",
                "Cancel"))
            {
                foreach (var clip in unassignedClips.ToList())
                {
                    if (clip != null)
                    {
                        AssignClipToCategory(clip, category);
                    }
                }

                RefreshSoundList();
            }
        }

        private void LoadClipAssignments()
        {
            clipAssignments = new Dictionary<string, AutoAudioMixerAssigner.AudioCategory?>();
            
            if (EditorPrefs.HasKey(PREFS_KEY))
            {
                string json = EditorPrefs.GetString(PREFS_KEY);
                var data = JsonUtility.FromJson<ClipAssignmentData>(json);
                
                if (data != null && data.assignments != null)
                {
                    foreach (var assignment in data.assignments)
                    {
                        if (assignment.isAssigned)
                        {
                            clipAssignments[assignment.clipGuid] = assignment.category;
                        }
                        else
                        {
                            clipAssignments[assignment.clipGuid] = null;
                        }
                    }
                }
            }
        }

        private void SaveClipAssignments()
        {
            var data = new ClipAssignmentData();
            data.assignments = new List<ClipAssignment>();
            
            if (clipAssignments != null)
            {
                foreach (var kvp in clipAssignments)
                {
                    data.assignments.Add(new ClipAssignment
                    {
                        clipGuid = kvp.Key,
                        category = kvp.Value ?? AutoAudioMixerAssigner.AudioCategory.SFX,
                        isAssigned = kvp.Value.HasValue
                    });
                }
            }
            
            string json = JsonUtility.ToJson(data);
            EditorPrefs.SetString(PREFS_KEY, json);
        }

        [System.Serializable]
        private class ClipAssignmentData
        {
            public List<ClipAssignment> assignments;
        }

        [System.Serializable]
        private class ClipAssignment
        {
            public string clipGuid;
            public AutoAudioMixerAssigner.AudioCategory category;
            public bool isAssigned;
        }
    }
}
