using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using System.Collections;
using UnityEngine.UI;

namespace TheFairyHills.Gameplay
{
    public sealed class SatchelPages : MonoBehaviour
    {
        [SerializeField] private Button closeButton, relicTab, noteTab;
        [SerializeField] private TMP_Text relicLabel, noteLabel, entries;
        [SerializeField] private TMP_Text stoneCaption, tracksCaption;
        [SerializeField] private RectTransform underline, triskele;
        [SerializeField] private GameObject[] relicContents;
        [SerializeField] private Color selectedColor, inactiveColor;
        [SerializeField] private Sprite hairpin;
        private GameObject crossRow, pinRow;
        [SerializeField] private Button memoryTab;
        [SerializeField] private OpeningSequencePlayer replay;
        [SerializeField] private OpeningSequenceData ironStory, hairpinStory;
        private enum Page { Relics, Note, Memories }
        private Page page;
        private Button iron, pin, selected;
        private string emptyNote;
        public bool Replaying { get; private set; }
        private Vector2 relicUnderline, relicMarker;

        public Button CloseButton => closeButton;

        private void Awake()
        {
            stoneCaption.text = GameState.StoneObservation;
            tracksCaption.text = GameState.TracksObservation;
            relicUnderline = underline.anchoredPosition;
            relicMarker = triskele.anchoredPosition;
            var panel = stoneCaption.transform.parent.parent;
            BrokenCordImage.MaskIcon(panel.Find("Celtic pocket/Broken cord icon").GetComponent<Image>());
            emptyNote = entries.text;
            relicTab.onClick.AddListener(() => SelectPage(Page.Relics));
            noteTab.onClick.AddListener(() => SelectPage(Page.Note));
            memoryTab.onClick.AddListener(() => SelectPage(Page.Memories));
        }

        private void SelectPage(Page next)
        {
            if (Replaying) return;
            page = next;
            Refresh();
        }

        private GameObject RelicRow(TMP_Text template, Sprite icon, string title, string detail)
        {
            var row = Instantiate(template.transform.parent.gameObject, template.transform.parent.parent, false);
            row.name = title;
            var image = row.transform.Find("Illustration").GetComponent<Image>();
            image.sprite = icon;
            image.preserveAspect = true;
            if (icon != hairpin) BrokenCordImage.MaskIcon(image);
            row.GetComponentInChildren<TMP_Text>(true).text =
                "<size=115%><color=#F3D791>" + title + "</color></size>\n" + detail;
            return row;
        }

        private Button MemoryRow(TMP_Text template, Sprite icon, string title, OpeningSequenceData pages)
        {
            var row = RelicRow(template, icon, title, "Replay memory");
            var fill = row.AddComponent<Image>();
            var button = row.AddComponent<Button>();
            button.targetGraphic = fill;
            var colors = button.colors;
            colors.normalColor = new Color(1, .84f, .53f, .035f);
            colors.highlightedColor = colors.selectedColor = new Color(1, .84f, .53f, .17f);
            colors.pressedColor = new Color(1, .84f, .53f, .26f);
            button.colors = colors;
            button.onClick.AddListener(() =>
            {
                if (!Replaying && page == Page.Memories && row.activeInHierarchy)
                    StartCoroutine(Play(button, pages));
            });
            return button;
        }

        private IEnumerator Play(Button choice, OpeningSequenceData pages)
        {
            Replaying = true;
            selected = choice;
            if (EventSystem.current) EventSystem.current.SetSelectedGameObject(null);
            yield return replay.Replay(pages);
            choice.Select();
            yield return null;
            Replaying = false;
        }

        public void Refresh()
        {
            var progress = GameState.Instance;
            bool showingNote = page == Page.Note;
            bool relics = page == Page.Relics;
            bool memories = page == Page.Memories;
            bool pair = progress && progress.HasHairpin && hairpin;
            var panel = stoneCaption.transform.parent.parent;
            var cross = panel.Find("Celtic pocket/Broken cord icon").GetComponent<Image>();
            if (memories && progress && progress.IronMemoryUnlocked && !iron)
                iron = MemoryRow(stoneCaption, cross.sprite, "Iron Cross", ironStory);
            if (memories && pair && !pin)
                pin = MemoryRow(tracksCaption, hairpin, "Silver Hairpin", hairpinStory);
            if (iron) iron.gameObject.SetActive(memories && progress && progress.IronMemoryUnlocked);
            if (pin) pin.gameObject.SetActive(memories && pair);
            if (memories)
            {
                if (!selected || !selected.isActiveAndEnabled) selected = iron ? iron : pin;
                if (selected) selected.Select();
            }
            if (pair && !pinRow)
            {
                crossRow = RelicRow(stoneCaption, cross.sprite, "Iron Cross", panel.Find("Description").GetComponent<TMP_Text>().text);
                pinRow = RelicRow(tracksCaption, hairpin, "Silver Hairpin", "One petal was always shorter.");
            }
            if (pinRow) pinRow.SetActive(pair && relics);
            if (crossRow) crossRow.SetActive(pair && relics);
            foreach (GameObject item in relicContents) item.SetActive(relics && !pair);
            bool stone = showingNote && progress != null && progress.StoneRead;
            bool tracks = showingNote && progress != null && progress.TracksExamined;
            entries.text = memories ? "No memories yet." : emptyNote;
            entries.gameObject.SetActive((showingNote && !stone) || (memories && !iron && !pin));
            stoneCaption.transform.parent.gameObject.SetActive(stone);
            tracksCaption.transform.parent.gameObject.SetActive(tracks);
            var memoryLabel = memoryTab.GetComponent<TMP_Text>();
            memoryLabel.color = memories ? selectedColor : inactiveColor;
            relicLabel.color = relics ? selectedColor : inactiveColor;
            noteLabel.color = showingNote ? selectedColor : inactiveColor;
            var label = memories ? memoryLabel : showingNote ? noteLabel : relicLabel;
            float offset = label.rectTransform.anchoredPosition.x - relicLabel.rectTransform.anchoredPosition.x;
            underline.anchoredPosition = relicUnderline + Vector2.right * offset;
            triskele.anchoredPosition = relicMarker + Vector2.right * offset;
        }
    }
}
