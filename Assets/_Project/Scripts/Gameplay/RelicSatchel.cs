using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.UI;

namespace TheFairyHills.Gameplay
{
    public sealed class RelicSatchel : MonoBehaviour
    {
        private InputAction toggle;
        private GameObject page;
        private SatchelPages pages;
        private GameObject previousFocus;
        private ChapterSceneLoader loader;
        private CanvasGroup[] hudGroups;
        private float[] hudAlpha;
        private int closedFrame = -1;

        public bool IsOpen => page != null && page.activeSelf;
        public bool TogglePressed => toggle != null && toggle.WasPressedThisFrame();
        public bool ConsumedClose => closedFrame == Time.frameCount;

        private void Awake()
        {
            toggle = new InputAction("Satchel", InputActionType.Button, "<Keyboard>/g");
            toggle.AddBinding("<Gamepad>/select");
            loader = FindFirstObjectByType<ChapterSceneLoader>();
        }

        private void OnEnable()
        {
            toggle.Enable();
            ChapterPause.Acquired += OnPauseAcquired;
        }

        private void OnPauseAcquired(Object owner)
        {
            if (owner != this) Close();
        }

        private void LateUpdate()
        {
            if (!IsOpen || pages.Replaying) return;
            var focus = EventSystem.current != null ? EventSystem.current.currentSelectedGameObject : null;
            if (OpeningSequencePlayer.BlocksGameplay || loader == null || !loader.FreeExploration ||
                (focus != null && focus.activeInHierarchy && !focus.transform.IsChildOf(page.transform)))
                Close();
        }

        private void OnDisable()
        {
            ChapterPause.Acquired -= OnPauseAcquired;
            ClosePage();
            ChapterPause.Release(this);
            toggle.Disable();
        }

        private void OnDestroy() => toggle.Dispose();

        public bool CanOpenInventory(PlayerController2D player)
        {
            if (!isActiveAndEnabled || GameState.Instance == null || !GameState.Instance.HasIronCross ||
                player.StoryLocked || OpeningSequencePlayer.BlocksGameplay || ChapterPause.Active ||
                Time.timeScale <= 0 || loader == null || !loader.FreeExploration) return false;
            var selected = EventSystem.current != null ? EventSystem.current.currentSelectedGameObject : null;
            return selected == null || !selected.activeInHierarchy || selected.GetComponentInParent<Selectable>() == null;
        }

        public void Open()
        {
            if (page == null)
            {
                var prefab = Resources.Load<GameObject>("RelicSatchel");
                if (prefab == null) return;
                hudGroups = new CanvasGroup[transform.childCount];
                hudAlpha = new float[hudGroups.Length];
                for (int i = 0; i < hudGroups.Length; i++)
                {
                    var child = transform.GetChild(i);
                    if (!child.TryGetComponent(out hudGroups[i]))
                        hudGroups[i] = child.gameObject.AddComponent<CanvasGroup>();
                }
                page = Instantiate(prefab, transform, false);
                pages = page.GetComponent<SatchelPages>();
                pages.CloseButton.onClick.AddListener(Close);
            }
            previousFocus = EventSystem.current != null ? EventSystem.current.currentSelectedGameObject : null;
            for (int i = 0; i < hudGroups.Length; i++)
                if (hudGroups[i] != null)
                {
                    hudAlpha[i] = hudGroups[i].alpha;
                    hudGroups[i].alpha = 0;
                }
            ChapterPause.Acquire(this);
            page.SetActive(true);
            pages.Refresh();
            pages.CloseButton.Select();
        }

        public void Close()
        {
            if (pages && pages.Replaying) return;
            ClosePage();
        }

        private void ClosePage()
        {
            if (!IsOpen) return;
            GameObject selected = EventSystem.current != null ? EventSystem.current.currentSelectedGameObject : null;
            bool restore = selected != null && selected.transform.IsChildOf(page.transform);
            page.SetActive(false);
            for (int i = 0; i < hudGroups.Length; i++)
                if (hudGroups[i] != null) hudGroups[i].alpha = hudAlpha[i];
            ChapterPause.Release(this);
            closedFrame = Time.frameCount;
            if (restore) EventSystem.current.SetSelectedGameObject(previousFocus != null && previousFocus.activeInHierarchy ? previousFocus : null);
        }
    }
}
