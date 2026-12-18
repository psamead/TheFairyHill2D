using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace TheFairyHills.Gameplay
{
    /// <summary>Minimal keyboard hints, interaction prompt, and short gameplay messages.</summary>
    public sealed class ChapterHUD : MonoBehaviour
    {
        public const string BaseControls = "A / D or ← / → run     Shift walk     Space jump     E Interact";
        private TMP_Text controls;
        private int controlStage = -1;
        private const float FramePadding = 12f;

        [SerializeField] private TMP_Text promptText;
        [SerializeField] private TMP_Text messageText;
        [SerializeField] private GameObject promptPanel;
        [SerializeField] private GameObject messagePanel;
        [SerializeField] private Sprite shamrockIcon;
        [SerializeField] private Sprite shamrockHalo;
        private GameObject shamrockCounter;
        private Image counterGlow;
        private TMP_Text shamrockLabel;
        private ChapterSceneLoader loader;
        private Image clover;
        private RectTransform wisp;
        private CanvasGroup wispGroup;
        private FireCounterIcon fireIcon;
        private float fireDepth;
        private int displayedCount = -1;
        private float countPulse;
        private Coroutine messageRoutine;
        private string lastRawPrompt;
        private bool promptFormatted;
        private bool villageHints;
        private Vector2 originalMessageAnchorMin, originalMessageAnchorMax, originalMessagePosition;

        public RelicSatchel Satchel { get; private set; }

        private void Awake()
        {
            Satchel = gameObject.AddComponent<RelicSatchel>();
            foreach (TMP_Text label in GetComponentsInChildren<TMP_Text>(true))
                if (label.gameObject.name == "Controls")
                {
                    controls = label;
                    SetControlHints(false, false);
                    KeyHintUnderlines.Attach(label);
                }
            KeyHintUnderlines.Attach(promptText);
            KeyHintUnderlines.Attach(messageText);
            loader = FindFirstObjectByType<ChapterSceneLoader>();
            CreateShamrockCounter();
        }

        private void CreateShamrockCounter()
        {
            shamrockCounter = new GameObject("Shamrock Counter", typeof(RectTransform));
            shamrockCounter.SetActive(false);
            var root = (RectTransform)shamrockCounter.transform;
            root.SetParent(transform, false);
            root.anchorMin = root.anchorMax = new Vector2(0.035f, 0.69f);
            root.pivot = new Vector2(0f, 0.5f);
            root.anchoredPosition = Vector2.zero;
            root.sizeDelta = new Vector2(64f, 64f);

            counterGlow = AddCounterImage(root, "Glow", shamrockHalo, 150f);
            clover = AddCounterImage(root, "Clover", shamrockIcon, 64f);
            wisp = new GameObject("Wisp", typeof(RectTransform), typeof(CanvasGroup)).GetComponent<RectTransform>();
            wisp.SetParent(root, false);
            wisp.sizeDelta = root.sizeDelta;
            wispGroup = wisp.GetComponent<CanvasGroup>();
            wispGroup.blocksRaycasts = false;

            var label = new GameObject("Collected", typeof(RectTransform), typeof(TextMeshProUGUI));
            shamrockLabel = label.GetComponent<TextMeshProUGUI>();
            var rect = shamrockLabel.rectTransform;
            rect.SetParent(root, false);
            rect.anchorMin = rect.anchorMax = new Vector2(1f, 0.5f);
            rect.pivot = new Vector2(0f, 0.5f);
            rect.anchoredPosition = new Vector2(35f, 0f);
            rect.sizeDelta = new Vector2(205f, 64f);
            shamrockLabel.font = controls.font;
            shamrockLabel.fontSize = 46f;
            shamrockLabel.color = new Color32(255, 240, 201, 255);
            shamrockLabel.outlineColor = new Color32(55, 42, 28, 255);
            shamrockLabel.outlineWidth = 0.22f;
            shamrockLabel.alignment = TextAlignmentOptions.MidlineLeft;
            shamrockLabel.textWrappingMode = TextWrappingModes.NoWrap;
            shamrockLabel.raycastTarget = false;
        }

        internal static Image AddCounterImage(RectTransform root, string layerName, Sprite sprite, float size)
        {
            var layer = new GameObject(layerName, typeof(RectTransform), typeof(Image));
            var image = layer.GetComponent<Image>();
            image.rectTransform.SetParent(root, false);
            image.rectTransform.anchorMin = image.rectTransform.anchorMax = new Vector2(0.5f, 0.5f);
            image.rectTransform.anchoredPosition = Vector2.zero;
            image.rectTransform.sizeDelta = new Vector2(size, size);
            image.sprite = sprite;
            image.preserveAspect = true;
            image.raycastTarget = false;
            return image;
        }

        private void LateUpdate()
        {
            var state = GameState.Instance;
            bool visible = state != null && loader != null && (loader.FreeExploration || loader.FadingForest) &&
                !OpeningSequencePlayer.BlocksGameplay && !ChapterPause.Active;
            if (shamrockCounter.activeSelf != visible) shamrockCounter.SetActive(visible);
            if (!visible) return;
            UpdateResources(state);
        }

        internal void SetWisp(S3FloatingFire source)
        {
            fireIcon ??= new FireCounterIcon(wisp, source);
        }

        private void UpdateResources(GameState state)
        {
            // Retrace the same arc on a rapid reversal. Both icons stay upright.
            fireDepth = Mathf.MoveTowards(fireDepth, state.FireInFront ? 1f : 0f, Time.deltaTime / .35f);
            float depth = Mathf.SmoothStep(0f, 1f, fireDepth);
            Vector2 arc = new Vector2(-37f, 30f) * Mathf.Sin(Mathf.PI * fireDepth);
            wispGroup.alpha = PositionIcon(wisp, depth, arc);
            float opacity = PositionIcon(clover.rectTransform, 1f - depth, -arc);
            clover.color = new Color(1f, 1f, 1f, opacity);

            bool showFire = depth >= .5f;
            RectTransform front = showFire ? wisp : clover.rectTransform;
            if (front.GetSiblingIndex() != 2) front.SetSiblingIndex(2);
            counterGlow.enabled = !showFire;
            if (!showFire) counterGlow.canvasRenderer.SetAlpha(ShamrockLight.GlowAlpha(Time.time * Mathf.PI));
            fireIcon?.Draw(showFire);
            int count = showFire ? state.FireCount : state.ShamrockCount;
            if (displayedCount != count)
            {
                if (displayedCount >= 0) countPulse = 1f;
                displayedCount = count;
                shamrockLabel.text = count.ToString();
            }
            countPulse = Mathf.Max(0f, countPulse - Time.deltaTime / .23f);
            shamrockLabel.rectTransform.localScale = Vector3.one * (1f + .14f * Mathf.Sin(countPulse * Mathf.PI));
        }

        private static float PositionIcon(RectTransform icon, float depth, Vector2 arc)
        {
            icon.anchoredPosition = new Vector2(-30f, -27f) * (1f - depth) + arc;
            icon.localScale = Vector3.one * Mathf.Lerp(.65f, 1f, depth);
            return Mathf.Lerp(.45f, 1f, depth);
        }

        public void Configure(TMP_Text prompt, TMP_Text message, GameObject promptFrame = null, GameObject messageFrame = null, Sprite counterIcon = null, Sprite counterHalo = null)
        {
            shamrockIcon = counterIcon;
            shamrockHalo = counterHalo;
            promptText = prompt;
            messageText = message;
            promptPanel = promptFrame;
            messagePanel = messageFrame;
            KeyHintUnderlines.Attach(promptText);
            KeyHintUnderlines.Attach(messageText);
            if (promptPanel != null) promptPanel.SetActive(false);
            if (messagePanel != null) messagePanel.SetActive(false);
        }

        public void SetControlHints(bool satchel, bool ironPulse)
        {
            int stage = satchel ? (ironPulse ? 2 : 1) : 0;
            if (controls == null || stage == controlStage) return;
            controlStage = stage;
            string line = BaseControls;
            if (satchel) line += "     G Satchel";
            if (ironPulse && satchel) line += "     Q Iron Pulse";
            controls.text = KeyHintUnderlines.Format(line, true);
            FitPanelToText(controls, controls.transform.parent.gameObject);
        }

        public TMP_Text CreateLevelPrompt(Transform parent, string frameName, Vector2 anchor)
        {
            // Use the live Core frame, including hand-tuned font, sliced border and corner art.
            var frame = Instantiate(promptPanel, parent, false);
            frame.name = frameName;
            var rect = (RectTransform)frame.transform;
            rect.anchorMin = rect.anchorMax = anchor;
            rect.pivot = new Vector2(0.5f, 0.5f);
            rect.anchoredPosition = Vector2.zero;
            var label = frame.GetComponentInChildren<TMP_Text>(true);
            label.text = string.Empty;
            frame.SetActive(false);
            return label;
        }

        public static void SetLevelPrompt(TMP_Text label, string line)
        {
            GameObject frame = label.transform.parent.gameObject;
            bool show = !string.IsNullOrEmpty(line);
            if (show)
            {
                label.text = line;
                FitPanelToText(label, frame);
            }
            frame.SetActive(show);
        }

        public void SetPrompt(string prompt)
        {
            if (TombEntranceSequence.ShowLocationPrompt(prompt)) prompt = string.Empty;
            if (promptText != null && (lastRawPrompt != prompt || !promptFormatted))
            {
                lastRawPrompt = prompt;
                promptFormatted = true;
                promptText.text = KeyHintUnderlines.Format(prompt);
                FitPanelToText(promptText, promptPanel);
            }
            bool show = !string.IsNullOrEmpty(prompt) && !(villageHints && messageRoutine != null);
            if (promptPanel != null && promptPanel.activeSelf != show)
                promptPanel.SetActive(show);
        }

        internal void SetVillageHintLayout(bool enabledForLevel)
        {
            if (villageHints == enabledForLevel || promptPanel == null || messagePanel == null) return;
            villageHints = enabledForLevel;
            var message = (RectTransform)messagePanel.transform;
            if (villageHints)
            {
                originalMessageAnchorMin = message.anchorMin;
                originalMessageAnchorMax = message.anchorMax;
                originalMessagePosition = message.anchoredPosition;
                var prompt = (RectTransform)promptPanel.transform;
                message.anchorMin = prompt.anchorMin;
                message.anchorMax = prompt.anchorMax;
                message.anchoredPosition = prompt.anchoredPosition;
            }
            else
            {
                message.anchorMin = originalMessageAnchorMin;
                message.anchorMax = originalMessageAnchorMax;
                message.anchoredPosition = originalMessagePosition;
            }

            if (messageRoutine != null) StopCoroutine(messageRoutine);
            ClearMessage();
            promptPanel.SetActive(false);
        }

        public void ShowInteractionFeedback(string message)
        {
            if (!TombEntranceSequence.TryShowInteractionFeedback(message, 1f))
                ShowMessage(message);
        }

        public void ShowMessage(string message, float seconds = 2f)
        {
            if (messageText == null) return;
            if (messageRoutine != null) StopCoroutine(messageRoutine);
            if (villageHints) promptPanel.SetActive(false);
            messageText.text = KeyHintUnderlines.Format(message);
            FitPanelToText(messageText, messagePanel);
            if (messagePanel != null) messagePanel.SetActive(true);
            messageRoutine = StartCoroutine(ClearMessageAfter(seconds));
        }

        private static void FitPanelToText(TMP_Text text, GameObject panel)
        {
            if (text == null || panel == null) return;
            Vector2 textSize = text.GetPreferredValues(text.text);
            textSize.x = Mathf.Ceil(Mathf.Max(1f, textSize.x));
            textSize.y = Mathf.Ceil(Mathf.Max(1f, textSize.y));
            text.rectTransform.sizeDelta = textSize;
            RectTransform panelRect = panel.transform as RectTransform;
            if (panelRect != null)
                panelRect.sizeDelta = textSize + Vector2.one * (FramePadding * 2f);
        }

        private IEnumerator ClearMessageAfter(float seconds)
        {
            yield return new WaitForSeconds(seconds);
            ClearMessage();
            // The player checks the current interaction target again on the next gameplay update.
        }

        private void ClearMessage()
        {
            if (messageText != null) messageText.text = string.Empty;
            if (messagePanel != null) messagePanel.SetActive(false);
            messageRoutine = null;
        }

        private void OnDisable()
        {
            if (messageRoutine != null)
            {
                StopCoroutine(messageRoutine);
                ClearMessage();
            }
        }
    }
}
