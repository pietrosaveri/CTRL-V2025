using System.Collections;
using System.Text.RegularExpressions;
using GameSettings; // For placeholder replacement
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Environment.InteractableText
{
    public class InteractableText : MonoBehaviour
    {
        public enum DisplayMode
        {
            Instant,
            Typewriter
        }
        
        [Header("Visuals")]
        public Sprite speechBubbleSprite;

        [Header("Text")]
        [TextArea(2, 5)]
        public string text;
        public DisplayMode displayMode = DisplayMode.Typewriter;

        [Header("Alternative Text")]
        [Tooltip(
            "This text will be shown in the MacOS version of the game. If empty, the normal text will be shown instead")]
        [TextArea(2, 5)]
        public string altText;

        [Header("Trigger")]
        public float triggerRadius = 2f;
        public LayerMask playerLayer;

        [Header("Typing")]
        public float typingSpeed = 0.02f;

        private Canvas canvas;
        private TMP_Text tmpText;
        private Coroutine typingRoutine;
        
        [Header("Sprite Assets")]
        public TMP_SpriteAsset[] spriteAssets; // assign all global TMP Sprite Assets here


        void Start()
        {
            if (altText.Length == 0)
                altText = text;
        }
        
        void Awake()
        {
            CreateTrigger();
            CreateUI();
            HideText();
        }

        void CreateTrigger()
        {
            GameObject trigger = new GameObject("TextTrigger");
            trigger.transform.SetParent(transform);
            trigger.transform.localPosition = Vector3.zero;
            trigger.layer = gameObject.layer;

            CircleCollider2D col = trigger.AddComponent<CircleCollider2D>();
            col.isTrigger = true;
            col.radius = triggerRadius;

            TriggerRelay relay = trigger.AddComponent<TriggerRelay>();
            relay.Init(this);
        }

        void CreateUI()
        {
            GameObject canvasGO = new GameObject("TextCanvas");
            canvasGO.transform.SetParent(transform);
            canvasGO.transform.localPosition = Vector3.up * 1.8f;
            canvasGO.transform.localScale = Vector3.one * 0.01f;

            canvas = canvasGO.AddComponent<Canvas>();
            canvas.renderMode = RenderMode.WorldSpace;
            canvas.scaleFactor = 1f;

            CanvasScaler scaler = canvasGO.AddComponent<CanvasScaler>();
            scaler.dynamicPixelsPerUnit = 10;

            // Background
            GameObject bgGO = new GameObject("Background");
            bgGO.transform.SetParent(canvasGO.transform, false);

            Image bg = bgGO.AddComponent<Image>();
            if (speechBubbleSprite != null)
            {
                bg.sprite = speechBubbleSprite;
                bg.type = Image.Type.Sliced;
                bg.color = Color.white;
            }
            else
            {
                bg.color = new Color(0, 0, 0, 0.7f);
            }

            VerticalLayoutGroup layout = bgGO.AddComponent<VerticalLayoutGroup>();
            layout.padding = new RectOffset(20, 20, 50, 30);
            layout.childAlignment = TextAnchor.MiddleCenter;
            layout.childControlWidth = true;
            layout.childControlHeight = true;
            layout.childForceExpandWidth = false;
            layout.childForceExpandHeight = false;

            ContentSizeFitter bgFitter = bgGO.AddComponent<ContentSizeFitter>();
            bgFitter.horizontalFit = ContentSizeFitter.FitMode.PreferredSize;
            bgFitter.verticalFit = ContentSizeFitter.FitMode.PreferredSize;

            // Text
            GameObject textGO = new GameObject("Text");
            textGO.transform.SetParent(bgGO.transform, false);

            tmpText = textGO.AddComponent<TextMeshProUGUI>();
            tmpText.fontSize = 36;
            tmpText.color = Color.white;
            tmpText.alignment = TextAlignmentOptions.Center;
            tmpText.enableWordWrapping = true;
            tmpText.text = "";
            
            if (spriteAssets != null && spriteAssets.Length > 0)
            {
                tmpText.spriteAsset = spriteAssets[0];
                for (int i = 1; i < spriteAssets.Length; i++)
                {
                    tmpText.spriteAsset.fallbackSpriteAssets.Add(spriteAssets[i]);
                }
            }

            RectTransform textRT = textGO.GetComponent<RectTransform>();
            textRT.sizeDelta = new Vector2(250, 0);
        }

        public void ShowText()
        {
            canvas.gameObject.SetActive(true);

            if (typingRoutine != null)
                StopCoroutine(typingRoutine);
            
            string finalText = "";

            // Use appropriate text based on platform
#if UNITY_STANDALONE_OSX || UNITY_EDITOR_OSX
            // ✅ Convert all placeholders like {JUMP} into TMP sprite tags
            finalText = ConvertPlaceholders(altText);
#else
            // ✅ Convert all placeholders like {JUMP} into TMP sprite tags
            finalText = ConvertPlaceholders(text);
#endif

            if (displayMode == DisplayMode.Instant)
                tmpText.text = finalText;
            else
                typingRoutine = StartCoroutine(TypeText(finalText));
        }

        public void HideText()
        {
            if (typingRoutine != null)
                StopCoroutine(typingRoutine);

            canvas.gameObject.SetActive(false);
            tmpText.text = "";
        }

        IEnumerator TypeText(string fullText)
        {
            tmpText.text = "";
            foreach (char c in fullText)
            {
                tmpText.text += c;
                yield return new WaitForSeconds(typingSpeed);
            }
        }

        // Converts {PLACEHOLDER} into TMP <sprite name=> tags
        private string ConvertPlaceholders(string input)
        {
            return Regex.Replace(input, @"\{(\w+)\}", match =>
            {
                string keyName = match.Groups[1].Value;

                // ⚡ PLACEHOLDER: Call your KeyBindingsManager here
                // Example: string spriteTag = KeyBindingsManager.Instance.GetKeyIcon(keyName);
                // It should return a string like "<sprite name=Key_Space>"
                string spriteTag = "<sprite name=" + KeyBindingsManager.Instance.GetKeySpriteName(keyName) + ">"; // <-- replace this line with your function call

                // fallback to original text if not found
                return spriteTag ?? match.Value;
            });
        }
    }
}
