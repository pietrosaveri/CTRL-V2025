using UnityEngine;
using UnityEditor;

namespace AudioSystem.Editor
{
    [CustomEditor(typeof(AutoAudioMixerAssigner))]
    public class AutoAudioMixerAssignerEditor : UnityEditor.Editor
    {
        private SerializedProperty categoryProperty;

        private void OnEnable()
        {
            categoryProperty = serializedObject.FindProperty("category");
        }

        public override void OnInspectorGUI()
        {
            serializedObject.Update();

            AutoAudioMixerAssigner assigner = (AutoAudioMixerAssigner)target;
            
            EditorGUILayout.HelpBox(
                "This component automatically assigns this AudioSource to the appropriate mixer group.\n\n" +
                "Select the category that best describes this sound:",
                MessageType.Info);

            EditorGUILayout.Space();

            // Category selection with descriptions
            EditorGUILayout.LabelField("Audio Category", EditorStyles.boldLabel);
            
            EditorGUI.BeginChangeCheck();
            
            AutoAudioMixerAssigner.AudioCategory currentCategory = 
                (AutoAudioMixerAssigner.AudioCategory)categoryProperty.enumValueIndex;
            
            AutoAudioMixerAssigner.AudioCategory newCategory = 
                (AutoAudioMixerAssigner.AudioCategory)EditorGUILayout.EnumPopup("Category", currentCategory);
            
            if (EditorGUI.EndChangeCheck())
            {
                categoryProperty.enumValueIndex = (int)newCategory;
            }

            // Show category description
            EditorGUILayout.Space();
            EditorGUILayout.LabelField("Category Description:", EditorStyles.boldLabel);
            
            string description = GetCategoryDescription(newCategory);
            EditorGUILayout.HelpBox(description, MessageType.None);

            // Show current mixer group assignment
            if (AudioMixerManager.Instance != null)
            {
                EditorGUILayout.Space();
                var mixerGroup = AudioMixerManager.Instance.GetMixerGroup(newCategory);
                if (mixerGroup != null)
                {
                    EditorGUILayout.LabelField("Assigned to Mixer Group:", EditorStyles.boldLabel);
                    EditorGUILayout.LabelField($"  → {mixerGroup.name}", EditorStyles.miniLabel);
                }
                else
                {
                    EditorGUILayout.HelpBox(
                        $"Warning: No mixer group found for category '{newCategory}'.\n" +
                        "Make sure AudioMixerManager is properly configured.",
                        MessageType.Warning);
                }
            }
            else
            {
                EditorGUILayout.Space();
                EditorGUILayout.HelpBox(
                    "AudioMixerManager not found in scene!\n" +
                    "Add an AudioMixerManager to use this component.",
                    MessageType.Warning);
            }

            // Quick actions
            EditorGUILayout.Space();
            EditorGUILayout.LabelField("Quick Actions:", EditorStyles.boldLabel);
            
            if (GUILayout.Button("Test Audio Source"))
            {
                AudioSource audioSource = assigner.GetComponent<AudioSource>();
                if (audioSource != null && audioSource.clip != null)
                {
                    audioSource.Play();
                }
                else
                {
                    EditorUtility.DisplayDialog("Cannot Test", 
                        "No AudioClip assigned to this AudioSource.", 
                        "OK");
                }
            }

            serializedObject.ApplyModifiedProperties();
        }

        private string GetCategoryDescription(AutoAudioMixerAssigner.AudioCategory category)
        {
            switch (category)
            {
                case AutoAudioMixerAssigner.AudioCategory.Music:
                    return "🎵 Music: Background music, level themes, menu music. Usually looped and long-duration tracks.";
                
                case AutoAudioMixerAssigner.AudioCategory.SFX:
                    return "💥 SFX: Sound effects like explosions, footsteps, weapon sounds. Usually short one-shot sounds.";
                
                case AutoAudioMixerAssigner.AudioCategory.Ambient:
                    return "🌊 Ambient: Environmental sounds like wind, rain, birds. Usually looped background atmosphere.";
                
                case AutoAudioMixerAssigner.AudioCategory.UI:
                    return "🖱️ UI: User interface sounds like button clicks, menu transitions, notifications.";
                
                case AutoAudioMixerAssigner.AudioCategory.Voice:
                    return "🎤 Voice: Character dialogue, voice-overs, narrator speech.";
                
                default:
                    return "Select a category above.";
            }
        }
    }

    [CustomEditor(typeof(AudioMixerManager))]
    public class AudioMixerManagerEditor : UnityEditor.Editor
    {
        public override void OnInspectorGUI()
        {
            DrawDefaultInspector();

            AudioMixerManager manager = (AudioMixerManager)target;

            EditorGUILayout.Space();
            EditorGUILayout.LabelField("Audio System Status", EditorStyles.boldLabel);

            if (Application.isPlaying)
            {
                // Show runtime stats
                var categories = manager.GetAvailableCategories();
                EditorGUILayout.LabelField($"Active Categories: {categories.Count}");
                
                foreach (var category in categories)
                {
                    float volume = manager.GetVolume(category);
                    EditorGUILayout.LabelField($"  {category}: {Mathf.RoundToInt(volume * 100)}%");
                }

                EditorGUILayout.Space();
                float masterVolume = manager.GetMasterVolume();
                EditorGUILayout.LabelField($"Master Volume: {Mathf.RoundToInt(masterVolume * 100)}%");
            }
            else
            {
                EditorGUILayout.HelpBox("Enter Play Mode to see runtime statistics.", MessageType.Info);
            }

            EditorGUILayout.Space();
            EditorGUILayout.LabelField("Quick Actions:", EditorStyles.boldLabel);

            if (GUILayout.Button("Find All Audio Sources in Scene"))
            {
                AudioSource[] sources = FindObjectsOfType<AudioSource>();
                Debug.Log($"Found {sources.Length} AudioSources:");
                foreach (var source in sources)
                {
                    var assigner = source.GetComponent<AutoAudioMixerAssigner>();
                    string assignerInfo = assigner != null ? $" [{assigner}]" : " [NO ASSIGNER]";
                    Debug.Log($"  - {source.gameObject.name}{assignerInfo}");
                }
                
                EditorUtility.DisplayDialog("Audio Sources", 
                    $"Found {sources.Length} AudioSources. Check Console for details.", 
                    "OK");
            }

            if (GUILayout.Button("Add Auto-Assigner to All AudioSources"))
            {
                if (EditorUtility.DisplayDialog("Confirm", 
                    "Add AutoAudioMixerAssigner to all AudioSources without one?", 
                    "Yes", "Cancel"))
                {
                    AudioSource[] sources = FindObjectsOfType<AudioSource>();
                    int added = 0;
                    foreach (var source in sources)
                    {
                        if (source.GetComponent<AutoAudioMixerAssigner>() == null)
                        {
                            Undo.AddComponent<AutoAudioMixerAssigner>(source.gameObject);
                            added++;
                        }
                    }
                    
                    EditorUtility.DisplayDialog("Complete", 
                        $"Added AutoAudioMixerAssigner to {added} AudioSources.", 
                        "OK");
                }
            }

            if (Application.isPlaying)
            {
                if (GUILayout.Button("Refresh Audio Sources Now"))
                {
                    manager.RefreshAllAudioSources();
                    Debug.Log("Audio sources refreshed!");
                }
            }

            EditorGUILayout.Space();
            
            if (GUILayout.Button("Open Setup Helper"))
            {
                AudioMixerSetupHelper.ShowWindow();
            }
        }
    }
}
