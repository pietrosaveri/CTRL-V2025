using UnityEngine;
using UnityEditor;
using UnityEngine.Audio;
using System.Linq;

namespace AudioSystem.Editor
{
    /// <summary>
    /// Editor helper to setup the automatic audio mixer system
    /// </summary>
    public class AudioMixerSetupHelper : EditorWindow
    {
        private AudioMixer targetMixer;
        private GameObject audioManagerObject;
        
        [MenuItem("Tools/Audio System/Setup Helper")]
        public static void ShowWindow()
        {
            GetWindow<AudioMixerSetupHelper>("Audio Mixer Setup");
        }

        private void OnGUI()
        {
            GUILayout.Label("Automatic Audio Mixer Setup", EditorStyles.boldLabel);
            EditorGUILayout.Space();

            EditorGUILayout.HelpBox(
                "This tool helps you set up the automatic audio mixer system.\n\n" +
                "Steps:\n" +
                "1. Select your AudioMixer asset\n" +
                "2. Select or create the AudioManager GameObject\n" +
                "3. Click 'Setup Audio System'\n\n" +
                "The system will automatically detect and route all AudioSources through the mixer.",
                MessageType.Info);

            EditorGUILayout.Space();

            targetMixer = (AudioMixer)EditorGUILayout.ObjectField("Audio Mixer", targetMixer, typeof(AudioMixer), false);
            audioManagerObject = (GameObject)EditorGUILayout.ObjectField("AudioManager GameObject", audioManagerObject, typeof(GameObject), true);

            EditorGUILayout.Space();

            GUI.enabled = targetMixer != null;
            if (GUILayout.Button("Setup Audio System", GUILayout.Height(30)))
            {
                SetupAudioSystem();
            }
            GUI.enabled = true;

            EditorGUILayout.Space();

            if (GUILayout.Button("Create Mixer Groups Template"))
            {
                ShowMixerGroupInstructions();
            }

            if (GUILayout.Button("Find All AudioSources in Scene"))
            {
                FindAllAudioSources();
            }

            if (GUILayout.Button("Add Auto-Assigner to All AudioSources"))
            {
                AddAutoAssignerToAll();
            }
        }

        private void SetupAudioSystem()
        {
            if (targetMixer == null)
            {
                EditorUtility.DisplayDialog("Error", "Please assign an AudioMixer first!", "OK");
                return;
            }

            // Create or get AudioManager GameObject
            if (audioManagerObject == null)
            {
                audioManagerObject = new GameObject("AudioMixerManager");
                Undo.RegisterCreatedObjectUndo(audioManagerObject, "Create AudioMixerManager");
            }

            // Add AudioMixerManager component if not present
            var mixerManager = audioManagerObject.GetComponent<AudioMixerManager>();
            if (mixerManager == null)
            {
                mixerManager = Undo.AddComponent<AudioMixerManager>(audioManagerObject);
            }

            // Set up the mixer reference using SerializedObject
            SerializedObject so = new SerializedObject(mixerManager);
            so.FindProperty("audioMixer").objectReferenceValue = targetMixer;
            so.ApplyModifiedProperties();

            EditorUtility.SetDirty(mixerManager);

            // Detect all audio sources
            var audioSources = FindObjectsOfType<AudioSource>();
            int assignedCount = 0;

            foreach (var audioSource in audioSources)
            {
                if (audioSource.GetComponent<AutoAudioMixerAssigner>() == null)
                {
                    Undo.AddComponent<AutoAudioMixerAssigner>(audioSource.gameObject);
                    assignedCount++;
                }
            }

            EditorUtility.DisplayDialog("Success", 
                $"Audio system setup complete!\n\n" +
                $"AudioMixerManager: {audioManagerObject.name}\n" +
                $"AudioSources assigned: {assignedCount}/{audioSources.Length}\n\n" +
                $"Make sure your AudioMixer has these groups:\n" +
                $"- Master (parent)\n" +
                $"- Music\n" +
                $"- SFX\n" +
                $"- Ambient\n" +
                $"- UI\n" +
                $"- Voice", 
                "OK");

            Selection.activeGameObject = audioManagerObject;
        }

        private void ShowMixerGroupInstructions()
        {
            string instructions = "To create mixer groups in your AudioMixer:\n\n" +
                "1. Select your AudioMixer asset in the Project window\n" +
                "2. Open the Audio Mixer window (Window > Audio > Audio Mixer)\n" +
                "3. Right-click on 'Master' and select 'Add child group'\n" +
                "4. Create these groups as children of Master:\n" +
                "   - Music\n" +
                "   - SFX\n" +
                "   - Ambient\n" +
                "   - UI\n" +
                "   - Voice\n\n" +
                "5. For each group, add an 'Attenuation' effect\n" +
                "6. Right-click the Volume parameter and select 'Expose to script'\n" +
                "7. In the exposed parameters list (top right), rename them:\n" +
                "   - MasterVolume (for Master group)\n" +
                "   - MusicVolume\n" +
                "   - SFXVolume\n" +
                "   - AmbientVolume\n" +
                "   - UIVolume\n" +
                "   - VoiceVolume";

            EditorUtility.DisplayDialog("Mixer Group Setup", instructions, "OK");
        }

        private void FindAllAudioSources()
        {
            var audioSources = FindObjectsOfType<AudioSource>(true);
            
            Debug.Log($"=== Audio Sources in Scene ({audioSources.Length}) ===");
            foreach (var audioSource in audioSources)
            {
                var assigner = audioSource.GetComponent<AutoAudioMixerAssigner>();
                string assignerInfo = assigner != null ? $" [Category: {assigner}]" : " [NO ASSIGNER]";
                Debug.Log($"  - {audioSource.gameObject.name}{assignerInfo}");
            }
            
            EditorUtility.DisplayDialog("Audio Sources", 
                $"Found {audioSources.Length} AudioSources in the scene.\n" +
                $"Check the Console for details.", 
                "OK");
        }

        private void AddAutoAssignerToAll()
        {
            if (!EditorUtility.DisplayDialog("Confirm", 
                "This will add AutoAudioMixerAssigner to all AudioSources in the scene that don't have one.\n\n" +
                "Continue?", 
                "Yes", "Cancel"))
            {
                return;
            }

            var audioSources = FindObjectsOfType<AudioSource>(true);
            int added = 0;

            foreach (var audioSource in audioSources)
            {
                if (audioSource.GetComponent<AutoAudioMixerAssigner>() == null)
                {
                    Undo.AddComponent<AutoAudioMixerAssigner>(audioSource.gameObject);
                    added++;
                }
            }

            EditorUtility.DisplayDialog("Complete", 
                $"Added AutoAudioMixerAssigner to {added} AudioSources.", 
                "OK");
        }
    }
}
