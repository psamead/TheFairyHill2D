using UnityEngine;

namespace TheFairyHills.Gameplay
{
    [RequireComponent(typeof(BoxCollider2D))]
    public sealed class IronPulseLesson : MonoBehaviour
    {
        private void OnTriggerStay2D(Collider2D other)
        {
            if (GameState.Instance == null || !GameState.Instance.HasIronCross ||
                GameState.Instance.LearnedIronPulse || GameState.Instance.ForestWallCleared) return;
            var player = other.GetComponentInParent<PlayerController2D>();
            if (player != null) player.TeachIronPulse();
        }
    }
}
