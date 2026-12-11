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

        public void Refresh()
        {
            foreach (GameObject item in relicContents) item.SetActive(!showingNote);
            var progress = GameState.Instance;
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
