using System.Collections;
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
        public Sprite speechBubbleSprite; // Assign your 9-slice bubble sprite in Inspector

        [Header("Text")]
        [TextArea(2, 5)]
        public string text;
        public DisplayMode displayMode = DisplayMode.Typewriter;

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
            canvasGO.transform.localPosition = Vector3.up * 1.8f; // Slightly above object
            canvasGO.transform.localScale = Vector3.one * 0.01f;  // World-space scaling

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
                bg.type = Image.Type.Sliced; // Essential for 9-slice scaling
                bg.color = Color.white;      // Use white to keep sprite colors intact
            }
            else
            {
                bg.color = new Color(0, 0, 0, 0.7f); // fallback if no sprite
            }

            // Layout + padding
            VerticalLayoutGroup layout = bgGO.AddComponent<VerticalLayoutGroup>();
            layout.padding = new RectOffset(20, 20, 10, 10);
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
            tmpText.color = Color.white; // Usually black text over white bubble
            tmpText.alignment = TextAlignmentOptions.Center;
            tmpText.enableWordWrapping = true;
            tmpText.text = "";
            
            if (spriteAssets != null && spriteAssets.Length > 0)
            {
                tmpText.spriteAsset = spriteAssets[0]; // assign the first as main
                for (int i = 1; i < spriteAssets.Length; i++)
                {
                    tmpText.spriteAsset.fallbackSpriteAssets.Add(spriteAssets[i]);
                }
            }


            // Limit width so long text wraps nicely
            RectTransform textRT = textGO.GetComponent<RectTransform>();
            textRT.sizeDelta = new Vector2(250, 0); // adjust max width as needed
        }

        public void ShowText()
        {
            canvas.gameObject.SetActive(true);

            if (typingRoutine != null)
                StopCoroutine(typingRoutine);

            if (displayMode == DisplayMode.Instant)
            {
                tmpText.text = text;
            }
            else
            {
                typingRoutine = StartCoroutine(TypeText());
            }
        }

        public void HideText()
        {
            if (typingRoutine != null)
                StopCoroutine(typingRoutine);

            canvas.gameObject.SetActive(false);
            tmpText.text = "";
        }

        IEnumerator TypeText()
        {
            tmpText.text = "";
            foreach (char c in text)
            {
                tmpText.text += c;
                yield return new WaitForSeconds(typingSpeed);
            }
        }
    }
}
