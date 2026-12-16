using System.Collections.Generic;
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
        public const string StoneObservation = "Three spirals are cut into the stone.";
        public const string TracksObservation = "Small shoeprints lead inside.";

        public bool StoneRead { get; private set; }
        public bool IronMemoryUnlocked { get; private set; }
        public void UnlockIronMemory() => IronMemoryUnlocked = true;
        public bool HasHairpin { get; private set; }
        public void CollectHairpin() => HasHairpin = true;
        public bool TracksExamined { get; private set; }
        public void RecordStone() => StoneRead = true;
        public void RecordTracks() => TracksExamined = StoneRead;

        // A claimed point is unavailable immediately. Credit it when its fly-in finishes.
        private readonly Dictionary<(string scene, string point), bool> creditedShamrocks = new();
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

        internal bool HasClaimedShamrock((string scene, string point) key) => creditedShamrocks.ContainsKey(key);

        internal bool TryClaimShamrock((string scene, string point) key) => creditedShamrocks.TryAdd(key, false);

        internal void FinishShamrockPickup((string scene, string point) key)
        {
            if (!creditedShamrocks.TryGetValue(key, out bool credited) || credited) return;
            creditedShamrocks[key] = true;
            ShamrockCount++;
        }
    }
}
