using UnityEngine;

namespace TheFairyHills.Gameplay
{
    /// <summary>Small session state shared by the persistent Core scene and loaded levels.</summary>
    public sealed class GameState : MonoBehaviour
    {
        public static GameState Instance { get; private set; }
        public bool HasIronCross { get; private set; }
        public bool LearnedIronPulse { get; private set; }
        public void LearnIronPulse() => LearnedIronPulse = true;
        public bool ForestWallCleared { get; private set; }
        public void ClearForestWall() => ForestWallCleared = true;
        public int ShamrockCount { get; private set; }

        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }
            Instance = this;
        }

        private void OnDestroy()
        {
            if (Instance == this) Instance = null;
        }

        public void CollectIronCross() => HasIronCross = true;

        public void CollectShamrock() => ShamrockCount++;
    }
}
