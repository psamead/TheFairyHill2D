using TMPro;
using UnityEngine;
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
        private bool showingNote;
        private Vector2 relicUnderline, relicMarker;

        public Button CloseButton => closeButton;

        private void Awake()
        {
            stoneCaption.text = GameState.StoneObservation;
            tracksCaption.text = GameState.TracksObservation;
            relicUnderline = underline.anchoredPosition;
            relicMarker = triskele.anchoredPosition;
            relicTab.onClick.AddListener(() => SelectPage(false));
            noteTab.onClick.AddListener(() => SelectPage(true));
        }

        private void SelectPage(bool note)
        {
            showingNote = note;
            Refresh();
        }

        private GameObject RelicRow(TMP_Text template, Sprite icon, string title, string detail)
        {
            var row = Instantiate(template.transform.parent.gameObject, template.transform.parent.parent, false);
            row.name = title;
            var image = row.transform.Find("Illustration").GetComponent<Image>();
            image.sprite = icon;
            image.preserveAspect = true;
            row.GetComponentInChildren<TMP_Text>(true).text =
                "<size=115%><color=#F3D791>" + title + "</color></size>\n" + detail;
            return row;
        }

        public void Refresh()
        {
            var progress = GameState.Instance;
            bool pair = progress && progress.HasHairpin && hairpin;
            if (pair && !pinRow)
            {
                var panel = stoneCaption.transform.parent.parent;
                var cross = panel.Find("Celtic pocket/Broken cord icon").GetComponent<Image>();
                crossRow = RelicRow(stoneCaption, cross.sprite, "Iron Cross", panel.Find("Description").GetComponent<TMP_Text>().text);
                pinRow = RelicRow(tracksCaption, hairpin, "Silver Hairpin", "One petal was always shorter.");
            }
            if (pinRow) pinRow.SetActive(pair && !showingNote);
            if (crossRow) crossRow.SetActive(pair && !showingNote);
            foreach (GameObject item in relicContents) item.SetActive(!showingNote && !pair);
            bool stone = showingNote && progress != null && progress.StoneRead;
            bool tracks = showingNote && progress != null && progress.TracksExamined;
            entries.gameObject.SetActive(showingNote && !stone);
            stoneCaption.transform.parent.gameObject.SetActive(stone);
            tracksCaption.transform.parent.gameObject.SetActive(tracks);
            relicLabel.color = showingNote ? inactiveColor : selectedColor;
            noteLabel.color = showingNote ? selectedColor : inactiveColor;
            float offset = showingNote ? noteLabel.rectTransform.anchoredPosition.x - relicLabel.rectTransform.anchoredPosition.x : 0f;
            underline.anchoredPosition = relicUnderline + Vector2.right * offset;
            triskele.anchoredPosition = relicMarker + Vector2.right * offset;
        }
    }
}
