using UnityEngine;
using UnityEditor;
using UnityEngine.UI;
using TMPro;
using LootLockerIntegration;

namespace LootLockerIntegration.Editor
{
    /// <summary>
    /// Automated setup wizard for LootLocker integration.
    /// Creates all necessary UI and connections.
    /// </summary>
    public class LootLockerSetupWizard : EditorWindow
    {
        private GameObject playerNameInputPrefab;
        private GameObject leaderboardUIPrefab;
        private GameObject leaderboardEntryPrefab;
        private Events_CTRLV.VoidEventChannelSO playerDeathEvent;
        private bool setupComplete = false;

        [MenuItem("Tools/LootLocker/Setup Wizard")]
        public static void ShowWindow()
        {
            GetWindow<LootLockerSetupWizard>("LootLocker Setup");
        }

        private void OnGUI()
        {
            GUILayout.Label("LootLocker Setup Wizard", EditorStyles.boldLabel);
            GUILayout.Space(10);

            EditorGUILayout.HelpBox("This wizard will automatically create all UI elements and connections for the LootLocker leaderboard system.", MessageType.Info);
            GUILayout.Space(10);

            // Show current setup status
            if (playerNameInputPrefab != null)
                EditorGUILayout.HelpBox("✓ Player Name Input UI created", MessageType.None);
            if (leaderboardUIPrefab != null)
                EditorGUILayout.HelpBox("✓ Leaderboard UI created", MessageType.None);
            if (leaderboardEntryPrefab != null)
                EditorGUILayout.HelpBox("✓ Leaderboard Entry Prefab created", MessageType.None);

            GUILayout.Space(10);

            // Player Death Event assignment
            EditorGUILayout.LabelField("Step 1: Assign Player Death Event", EditorStyles.boldLabel);
            playerDeathEvent = (Events_CTRLV.VoidEventChannelSO)EditorGUILayout.ObjectField(
                "Player Death Event", 
                playerDeathEvent, 
                typeof(Events_CTRLV.VoidEventChannelSO), 
                false
            );

            if (playerDeathEvent == null)
            {
                EditorGUILayout.HelpBox("Please assign the EC_PlayerDeath ScriptableObject from Assets/Events_CTRLV/", MessageType.Warning);
            }

            GUILayout.Space(20);

            // Setup buttons
            GUI.enabled = playerDeathEvent != null;
            if (GUILayout.Button("Create All UI Elements", GUILayout.Height(40)))
            {
                CreateAllUIElements();
            }
            GUI.enabled = true;

            GUILayout.Space(10);

            if (GUILayout.Button("Create Event Bridge in Scene", GUILayout.Height(30)))
            {
                CreateEventBridge();
            }

            if (GUILayout.Button("Create LootLocker Initializer", GUILayout.Height(30)))
            {
                CreateInitializer();
            }

            GUILayout.Space(20);

            if (setupComplete)
            {
                EditorGUILayout.HelpBox("Setup complete! Check the Assets/LootLocker/Prefabs folder for the created UI prefabs.", MessageType.Info);
            }
        }

        private void CreateAllUIElements()
        {
            // Create prefabs folder
            string prefabPath = "Assets/LootLocker/Prefabs";
            if (!AssetDatabase.IsValidFolder(prefabPath))
            {
                AssetDatabase.CreateFolder("Assets/LootLocker", "Prefabs");
            }

            // Create UI elements
            CreateLeaderboardEntryPrefab(prefabPath);
            CreatePlayerNameInputUI(prefabPath);
            CreateLeaderboardUI(prefabPath);

            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();

            setupComplete = true;
            Debug.Log("[LootLocker Setup] All UI elements created successfully!");
        }

        private void CreateLeaderboardEntryPrefab(string prefabPath)
        {
            // Create entry object
            GameObject entry = new GameObject("LeaderboardEntry");
            entry.AddComponent<RectTransform>();

            // Add background image
            Image bg = entry.AddComponent<Image>();
            bg.color = new Color(0, 0, 0, 0.1f);

            // Add horizontal layout
            HorizontalLayoutGroup layout = entry.AddComponent<HorizontalLayoutGroup>();
            layout.childAlignment = TextAnchor.MiddleLeft;
            layout.childControlWidth = true;
            layout.childControlHeight = false;
            layout.childForceExpandWidth = true;
            layout.padding = new RectOffset(10, 10, 5, 5);
            layout.spacing = 10;

            // Add LayoutElement
            LayoutElement layoutElement = entry.AddComponent<LayoutElement>();
            layoutElement.minHeight = 40;
            layoutElement.preferredHeight = 40;

            // Create texts
            CreateEntryText(entry.transform, "Rank", 80);
            CreateEntryText(entry.transform, "PlayerName", 200);
            CreateEntryText(entry.transform, "Level", 100);
            CreateEntryText(entry.transform, "Deaths", 100);

            // Add LeaderboardEntryUI component
            LeaderboardEntryUI entryUI = entry.AddComponent<LeaderboardEntryUI>();

            // Use reflection to set private fields
            var type = typeof(LeaderboardEntryUI);
            var rankField = type.GetField("rankText", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance);
            var nameField = type.GetField("playerNameText", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance);
            var levelField = type.GetField("levelText", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance);
            var deathsField = type.GetField("deathsText", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance);
            var bgField = type.GetField("backgroundImage", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance);

            rankField?.SetValue(entryUI, entry.transform.Find("Rank").GetComponent<TextMeshProUGUI>());
            nameField?.SetValue(entryUI, entry.transform.Find("PlayerName").GetComponent<TextMeshProUGUI>());
            levelField?.SetValue(entryUI, entry.transform.Find("Level").GetComponent<TextMeshProUGUI>());
            deathsField?.SetValue(entryUI, entry.transform.Find("Deaths").GetComponent<TextMeshProUGUI>());
            bgField?.SetValue(entryUI, bg);

            // Save as prefab
            string path = $"{prefabPath}/LeaderboardEntry.prefab";
            leaderboardEntryPrefab = PrefabUtility.SaveAsPrefabAsset(entry, path);
            DestroyImmediate(entry);

            Debug.Log($"[LootLocker Setup] Created LeaderboardEntry prefab at {path}");
        }

        private GameObject CreateEntryText(Transform parent, string name, float preferredWidth)
        {
            GameObject textObj = new GameObject(name);
            textObj.transform.SetParent(parent);

            RectTransform rt = textObj.AddComponent<RectTransform>();
            rt.anchorMin = new Vector2(0, 0);
            rt.anchorMax = new Vector2(0, 1);
            rt.pivot = new Vector2(0, 0.5f);

            TextMeshProUGUI text = textObj.AddComponent<TextMeshProUGUI>();
            text.text = name;
            text.fontSize = 16;
            text.color = Color.white;
            text.alignment = TextAlignmentOptions.Left;

            LayoutElement le = textObj.AddComponent<LayoutElement>();
            le.preferredWidth = preferredWidth;

            return textObj;
        }

        private void CreatePlayerNameInputUI(string prefabPath)
        {
            // Create canvas
            GameObject canvas = new GameObject("PlayerNameInputCanvas");
            Canvas c = canvas.AddComponent<Canvas>();
            c.renderMode = RenderMode.ScreenSpaceOverlay;
            c.sortingOrder = 100;
            canvas.AddComponent<CanvasScaler>();
            canvas.AddComponent<GraphicRaycaster>();

            // Create panel
            GameObject panel = new GameObject("NameInputPanel");
            panel.transform.SetParent(canvas.transform);
            RectTransform panelRT = panel.AddComponent<RectTransform>();
            panelRT.anchorMin = Vector2.zero;
            panelRT.anchorMax = Vector2.one;
            panelRT.sizeDelta = Vector2.zero;

            Image panelBg = panel.AddComponent<Image>();
            panelBg.color = new Color(0, 0, 0, 0.8f);

            // Create content box
            GameObject box = new GameObject("ContentBox");
            box.transform.SetParent(panel.transform);
            RectTransform boxRT = box.AddComponent<RectTransform>();
            boxRT.anchorMin = new Vector2(0.5f, 0.5f);
            boxRT.anchorMax = new Vector2(0.5f, 0.5f);
            boxRT.sizeDelta = new Vector2(400, 300);
            boxRT.anchoredPosition = Vector2.zero;

            Image boxBg = box.AddComponent<Image>();
            boxBg.color = new Color(0.1f, 0.1f, 0.1f, 1f);

            VerticalLayoutGroup vlg = box.AddComponent<VerticalLayoutGroup>();
            vlg.padding = new RectOffset(20, 20, 20, 20);
            vlg.spacing = 15;
            vlg.childAlignment = TextAnchor.UpperCenter;
            vlg.childControlWidth = true;
            vlg.childControlHeight = false;
            vlg.childForceExpandWidth = true;

            // Title
            CreateUIText(box.transform, "Title", "Enter Your Name", 24, TextAlignmentOptions.Center);

            // Instruction
            CreateUIText(box.transform, "Instruction", "This name will be displayed on the leaderboard", 14, TextAlignmentOptions.Center);

            // Input field
            GameObject inputField = CreateInputField(box.transform);

            // Error text
            GameObject errorObj = CreateUIText(box.transform, "Error", "Error message", 12, TextAlignmentOptions.Center);
            errorObj.GetComponent<TextMeshProUGUI>().color = Color.red;
            errorObj.SetActive(false);

            // Submit button
            GameObject submitBtn = CreateButton(box.transform, "SubmitButton", "Submit");

            // Skip button
            GameObject skipBtn = CreateButton(box.transform, "SkipButton", "Use Random Name");

            // Add PlayerNameInputUI component
            PlayerNameInputUI nameInputUI = canvas.AddComponent<PlayerNameInputUI>();

            // Set references using reflection
            var type = typeof(PlayerNameInputUI);
            type.GetField("nameInputPanel", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance)
                ?.SetValue(nameInputUI, panel);
            type.GetField("nameInputField", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance)
                ?.SetValue(nameInputUI, inputField.GetComponent<TMP_InputField>());
            type.GetField("submitButton", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance)
                ?.SetValue(nameInputUI, submitBtn.GetComponent<Button>());
            type.GetField("skipButton", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance)
                ?.SetValue(nameInputUI, skipBtn.GetComponent<Button>());
            type.GetField("errorText", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance)
                ?.SetValue(nameInputUI, errorObj.GetComponent<TextMeshProUGUI>());
            type.GetField("titleText", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance)
                ?.SetValue(nameInputUI, box.transform.Find("Title").GetComponent<TextMeshProUGUI>());
            type.GetField("instructionText", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance)
                ?.SetValue(nameInputUI, box.transform.Find("Instruction").GetComponent<TextMeshProUGUI>());

            // Save as prefab
            string path = $"{prefabPath}/PlayerNameInputUI.prefab";
            playerNameInputPrefab = PrefabUtility.SaveAsPrefabAsset(canvas, path);
            DestroyImmediate(canvas);

            Debug.Log($"[LootLocker Setup] Created PlayerNameInputUI prefab at {path}");
        }

        private void CreateLeaderboardUI(string prefabPath)
        {
            // Create canvas
            GameObject canvas = new GameObject("LeaderboardCanvas");
            Canvas c = canvas.AddComponent<Canvas>();
            c.renderMode = RenderMode.ScreenSpaceOverlay;
            c.sortingOrder = 50;
            canvas.AddComponent<CanvasScaler>();
            canvas.AddComponent<GraphicRaycaster>();

            // Create panel
            GameObject panel = new GameObject("LeaderboardPanel");
            panel.transform.SetParent(canvas.transform);
            RectTransform panelRT = panel.AddComponent<RectTransform>();
            panelRT.anchorMin = new Vector2(0.1f, 0.1f);
            panelRT.anchorMax = new Vector2(0.9f, 0.9f);
            panelRT.sizeDelta = Vector2.zero;

            Image panelBg = panel.AddComponent<Image>();
            panelBg.color = new Color(0.05f, 0.05f, 0.05f, 0.95f);

            VerticalLayoutGroup vlg = panel.AddComponent<VerticalLayoutGroup>();
            vlg.padding = new RectOffset(20, 20, 20, 20);
            vlg.spacing = 10;
            vlg.childAlignment = TextAnchor.UpperCenter;
            vlg.childControlWidth = true;
            vlg.childControlHeight = false;

            // Title
            CreateUIText(panel.transform, "Title", "LEADERBOARD", 32, TextAlignmentOptions.Center);

            // Player stats section
            GameObject statsPanel = CreateStatsPanel(panel.transform);

            // Buttons row
            GameObject buttonsRow = CreateButtonsRow(panel.transform);

            // Loading text
            GameObject loadingObj = CreateUIText(panel.transform, "Loading", "Loading...", 18, TextAlignmentOptions.Center);
            loadingObj.SetActive(false);

            // Error text
            GameObject errorObj = CreateUIText(panel.transform, "Error", "", 14, TextAlignmentOptions.Center);
            errorObj.GetComponent<TextMeshProUGUI>().color = Color.red;
            errorObj.SetActive(false);

            // Scroll view for entries
            GameObject scrollView = CreateScrollView(panel.transform);
            
            // Create header row INSIDE the scroll view content
            GameObject headerRow = CreateHeaderRow(scrollView.transform.Find("Viewport/Content"));

            // Add LeaderboardUI component
            LeaderboardUI leaderboardUI = canvas.AddComponent<LeaderboardUI>();

            // Set references
            var type = typeof(LeaderboardUI);
            type.GetField("leaderboardPanel", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance)
                ?.SetValue(leaderboardUI, panel);
            type.GetField("headerRow", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance)
                ?.SetValue(leaderboardUI, headerRow);
            type.GetField("entriesContainer", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance)
                ?.SetValue(leaderboardUI, scrollView.transform.Find("Viewport/Content"));
            type.GetField("entryPrefab", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance)
                ?.SetValue(leaderboardUI, leaderboardEntryPrefab);
            type.GetField("closeButton", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance)
                ?.SetValue(leaderboardUI, buttonsRow.transform.Find("CloseButton").GetComponent<Button>());
            type.GetField("refreshButton", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance)
                ?.SetValue(leaderboardUI, buttonsRow.transform.Find("RefreshButton").GetComponent<Button>());
            type.GetField("loadingText", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance)
                ?.SetValue(leaderboardUI, loadingObj.GetComponent<TextMeshProUGUI>());
            type.GetField("errorText", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance)
                ?.SetValue(leaderboardUI, errorObj.GetComponent<TextMeshProUGUI>());
            type.GetField("playerRankText", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance)
                ?.SetValue(leaderboardUI, statsPanel.transform.Find("RankText").GetComponent<TextMeshProUGUI>());
            type.GetField("playerNameText", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance)
                ?.SetValue(leaderboardUI, statsPanel.transform.Find("NameText").GetComponent<TextMeshProUGUI>());
            type.GetField("playerLevelText", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance)
                ?.SetValue(leaderboardUI, statsPanel.transform.Find("LevelText").GetComponent<TextMeshProUGUI>());
            type.GetField("playerDeathsText", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance)
                ?.SetValue(leaderboardUI, statsPanel.transform.Find("DeathsText").GetComponent<TextMeshProUGUI>());

            // Initially hide the panel
            panel.SetActive(false);

            // Save as prefab
            string path = $"{prefabPath}/LeaderboardUI.prefab";
            leaderboardUIPrefab = PrefabUtility.SaveAsPrefabAsset(canvas, path);
            DestroyImmediate(canvas);

            Debug.Log($"[LootLocker Setup] Created LeaderboardUI prefab at {path}");
        }

        private GameObject CreateStatsPanel(Transform parent)
        {
            GameObject statsPanel = new GameObject("PlayerStatsPanel");
            statsPanel.transform.SetParent(parent);

            RectTransform rt = statsPanel.AddComponent<RectTransform>();
            rt.sizeDelta = new Vector2(0, 60);

            Image bg = statsPanel.AddComponent<Image>();
            bg.color = new Color(0.2f, 0.4f, 0.6f, 0.3f);

            HorizontalLayoutGroup hlg = statsPanel.AddComponent<HorizontalLayoutGroup>();
            hlg.padding = new RectOffset(10, 10, 10, 10);
            hlg.spacing = 20;
            hlg.childAlignment = TextAnchor.MiddleCenter;
            hlg.childControlWidth = true;
            hlg.childForceExpandWidth = true;

            CreateUIText(statsPanel.transform, "RankText", "Rank #-", 16, TextAlignmentOptions.Center);
            CreateUIText(statsPanel.transform, "NameText", "Player Name", 16, TextAlignmentOptions.Center);
            CreateUIText(statsPanel.transform, "LevelText", "Level 0", 16, TextAlignmentOptions.Center);
            CreateUIText(statsPanel.transform, "DeathsText", "0 deaths", 16, TextAlignmentOptions.Center);

            return statsPanel;
        }

        private GameObject CreateButtonsRow(Transform parent)
        {
            GameObject buttonsRow = new GameObject("ButtonsRow");
            buttonsRow.transform.SetParent(parent);

            RectTransform rt = buttonsRow.AddComponent<RectTransform>();
            rt.sizeDelta = new Vector2(0, 50);

            HorizontalLayoutGroup hlg = buttonsRow.AddComponent<HorizontalLayoutGroup>();
            hlg.spacing = 10;
            hlg.childAlignment = TextAnchor.MiddleCenter;
            hlg.childControlWidth = true;
            hlg.childForceExpandWidth = true;

            CreateButton(buttonsRow.transform, "RefreshButton", "Refresh");
            CreateButton(buttonsRow.transform, "CloseButton", "Close");

            return buttonsRow;
        }

        private GameObject CreateScrollView(Transform parent)
        {
            GameObject scrollView = new GameObject("ScrollView");
            scrollView.transform.SetParent(parent);

            RectTransform scrollRT = scrollView.AddComponent<RectTransform>();
            scrollRT.anchorMin = Vector2.zero;
            scrollRT.anchorMax = Vector2.one;
            scrollRT.sizeDelta = Vector2.zero;

            ScrollRect scrollRect = scrollView.AddComponent<ScrollRect>();
            scrollView.AddComponent<Image>().color = new Color(0, 0, 0, 0.3f);

            // Viewport
            GameObject viewport = new GameObject("Viewport");
            viewport.transform.SetParent(scrollView.transform);
            RectTransform viewportRT = viewport.AddComponent<RectTransform>();
            viewportRT.anchorMin = Vector2.zero;
            viewportRT.anchorMax = Vector2.one;
            viewportRT.sizeDelta = Vector2.zero;
            viewport.AddComponent<Image>().color = new Color(0, 0, 0, 0);
            viewport.AddComponent<Mask>().showMaskGraphic = false;

            // Content
            GameObject content = new GameObject("Content");
            content.transform.SetParent(viewport.transform);
            RectTransform contentRT = content.AddComponent<RectTransform>();
            contentRT.anchorMin = new Vector2(0, 1);
            contentRT.anchorMax = new Vector2(1, 1);
            contentRT.pivot = new Vector2(0.5f, 1);
            contentRT.sizeDelta = new Vector2(0, 0);

            VerticalLayoutGroup vlg = content.AddComponent<VerticalLayoutGroup>();
            vlg.spacing = 5;
            vlg.childAlignment = TextAnchor.UpperCenter;
            vlg.childControlWidth = true;
            vlg.childControlHeight = false;
            vlg.childForceExpandWidth = true;

            ContentSizeFitter csf = content.AddComponent<ContentSizeFitter>();
            csf.verticalFit = ContentSizeFitter.FitMode.PreferredSize;

            scrollRect.viewport = viewportRT;
            scrollRect.content = contentRT;
            scrollRect.horizontal = false;
            scrollRect.vertical = true;

            LayoutElement le = scrollView.AddComponent<LayoutElement>();
            le.flexibleHeight = 1;

            return scrollView;
        }
        
        private GameObject CreateHeaderRow(Transform parent)
        {
            // Create header object - same structure as entry but with bold text
            GameObject header = new GameObject("HeaderRow");
            header.transform.SetParent(parent);
            header.AddComponent<RectTransform>();

            // Add background image
            Image bg = header.AddComponent<Image>();
            bg.color = new Color(0.15f, 0.15f, 0.15f, 1f); // Darker background for header

            // Add horizontal layout
            HorizontalLayoutGroup layout = header.AddComponent<HorizontalLayoutGroup>();
            layout.childAlignment = TextAnchor.MiddleLeft;
            layout.childControlWidth = true;
            layout.childControlHeight = false;
            layout.childForceExpandWidth = true;
            layout.padding = new RectOffset(10, 10, 5, 5);
            layout.spacing = 10;

            // Add LayoutElement
            LayoutElement layoutElement = header.AddComponent<LayoutElement>();
            layoutElement.minHeight = 40;
            layoutElement.preferredHeight = 40;

            // Create header texts with bold style
            CreateHeaderText(header.transform, "RankHeader", "RANK", 80);
            CreateHeaderText(header.transform, "NameHeader", "PLAYER", 200);
            CreateHeaderText(header.transform, "LevelHeader", "LEVEL", 100);
            CreateHeaderText(header.transform, "DeathsHeader", "DEATHS", 100);

            return header;
        }
        
        private GameObject CreateHeaderText(Transform parent, string name, string text, float preferredWidth)
        {
            GameObject textObj = new GameObject(name);
            textObj.transform.SetParent(parent);

            RectTransform rt = textObj.AddComponent<RectTransform>();
            rt.anchorMin = new Vector2(0, 0);
            rt.anchorMax = new Vector2(0, 1);
            rt.pivot = new Vector2(0, 0.5f);

            TextMeshProUGUI tmp = textObj.AddComponent<TextMeshProUGUI>();
            tmp.text = text;
            tmp.fontSize = 16;
            tmp.color = new Color(0.8f, 0.8f, 0.8f, 1f);
            tmp.alignment = TextAlignmentOptions.Left;
            tmp.fontStyle = FontStyles.Bold; // Make header bold

            LayoutElement le = textObj.AddComponent<LayoutElement>();
            le.preferredWidth = preferredWidth;

            return textObj;
        }

        private GameObject CreateUIText(Transform parent, string name, string text, float fontSize, TextAlignmentOptions alignment)
        {
            GameObject textObj = new GameObject(name);
            textObj.transform.SetParent(parent);

            TextMeshProUGUI tmp = textObj.AddComponent<TextMeshProUGUI>();
            tmp.text = text;
            tmp.fontSize = fontSize;
            tmp.color = Color.white;
            tmp.alignment = alignment;

            LayoutElement le = textObj.AddComponent<LayoutElement>();
            le.preferredHeight = fontSize + 10;

            return textObj;
        }

        private GameObject CreateButton(Transform parent, string name, string text)
        {
            GameObject btnObj = new GameObject(name);
            btnObj.transform.SetParent(parent);

            Image img = btnObj.AddComponent<Image>();
            img.color = new Color(0.2f, 0.5f, 0.8f, 1f);

            Button btn = btnObj.AddComponent<Button>();
            btn.targetGraphic = img;

            GameObject textObj = new GameObject("Text");
            textObj.transform.SetParent(btnObj.transform);
            RectTransform textRT = textObj.AddComponent<RectTransform>();
            textRT.anchorMin = Vector2.zero;
            textRT.anchorMax = Vector2.one;
            textRT.sizeDelta = Vector2.zero;

            TextMeshProUGUI tmp = textObj.AddComponent<TextMeshProUGUI>();
            tmp.text = text;
            tmp.fontSize = 16;
            tmp.color = Color.white;
            tmp.alignment = TextAlignmentOptions.Center;

            LayoutElement le = btnObj.AddComponent<LayoutElement>();
            le.preferredHeight = 40;

            return btnObj;
        }

        private GameObject CreateInputField(Transform parent)
        {
            GameObject inputObj = new GameObject("InputField");
            inputObj.transform.SetParent(parent);

            Image img = inputObj.AddComponent<Image>();
            img.color = new Color(0.2f, 0.2f, 0.2f, 1f);

            TMP_InputField inputField = inputObj.AddComponent<TMP_InputField>();

            // Text Area
            GameObject textArea = new GameObject("TextArea");
            textArea.transform.SetParent(inputObj.transform);
            RectTransform textAreaRT = textArea.AddComponent<RectTransform>();
            textAreaRT.anchorMin = Vector2.zero;
            textAreaRT.anchorMax = Vector2.one;
            textAreaRT.offsetMin = new Vector2(10, 5);
            textAreaRT.offsetMax = new Vector2(-10, -5);

            textArea.AddComponent<RectMask2D>();

            // Text
            GameObject text = new GameObject("Text");
            text.transform.SetParent(textArea.transform);
            RectTransform textRT = text.AddComponent<RectTransform>();
            textRT.anchorMin = Vector2.zero;
            textRT.anchorMax = Vector2.one;
            textRT.sizeDelta = Vector2.zero;

            TextMeshProUGUI tmp = text.AddComponent<TextMeshProUGUI>();
            tmp.fontSize = 18;
            tmp.color = Color.white;

            // Placeholder
            GameObject placeholder = new GameObject("Placeholder");
            placeholder.transform.SetParent(textArea.transform);
            RectTransform placeholderRT = placeholder.AddComponent<RectTransform>();
            placeholderRT.anchorMin = Vector2.zero;
            placeholderRT.anchorMax = Vector2.one;
            placeholderRT.sizeDelta = Vector2.zero;

            TextMeshProUGUI placeholderTMP = placeholder.AddComponent<TextMeshProUGUI>();
            placeholderTMP.text = "Enter your name...";
            placeholderTMP.fontSize = 18;
            placeholderTMP.color = new Color(0.5f, 0.5f, 0.5f, 1f);
            placeholderTMP.fontStyle = FontStyles.Italic;

            inputField.textViewport = textAreaRT;
            inputField.textComponent = tmp;
            inputField.placeholder = placeholderTMP;

            LayoutElement le = inputObj.AddComponent<LayoutElement>();
            le.preferredHeight = 40;

            return inputObj;
        }

        private void CreateEventBridge()
        {
            if (playerDeathEvent == null)
            {
                EditorUtility.DisplayDialog("Error", "Please assign the Player Death Event first!", "OK");
                return;
            }

            GameObject bridge = new GameObject("LootLockerEventBridge");
            LootLockerEventBridge component = bridge.AddComponent<LootLockerEventBridge>();

            // Set the death event using reflection
            var type = typeof(LootLockerEventBridge);
            var field = type.GetField("playerDeathEvent", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance);
            field?.SetValue(component, playerDeathEvent);

            Selection.activeGameObject = bridge;
            EditorGUIUtility.PingObject(bridge);

            Debug.Log("[LootLocker Setup] Created LootLockerEventBridge in scene with death event connected!");
        }

        private void CreateInitializer()
        {
            GameObject initializer = new GameObject("LootLockerInitializer");
            initializer.AddComponent<LootLockerInitializer>();

            Selection.activeGameObject = initializer;
            EditorGUIUtility.PingObject(initializer);

            Debug.Log("[LootLocker Setup] Created LootLockerInitializer in scene!");
        }
    }
}
