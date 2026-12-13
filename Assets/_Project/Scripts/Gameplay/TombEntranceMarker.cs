using UnityEngine;

namespace TheFairyHills.Gameplay
{
    public sealed class TombEntranceMarker : PlayerInteractionTarget
    {
        public enum Kind { Stone, Tracks, Doorway }
        [SerializeField] private Kind kind;
        [SerializeField] private TombEntranceSequence sequence;
        public override bool CanInteract => base.CanInteract && sequence.isActiveAndEnabled && kind != Kind.Doorway &&
            (kind != Kind.Tracks || sequence.StoneRead) && !TombEntranceSequence.BlocksGameplay;

        public void Configure(Kind role, TombEntranceSequence owner)
        {
            kind = role;
            sequence = owner;
            SetPrompt(role == Kind.Tracks ? "Press E to inspect the shoeprints" : "Press E to examine the stone");
        }

        public override void Interact(PlayerController2D player)
        {
            if (CanInteract) sequence.Inspect(player, kind == Kind.Tracks, transform.position.x);
        }

        private void OnTriggerEnter2D(Collider2D other)
        {
            if (kind == Kind.Doorway && other.GetComponentInParent<PlayerController2D>() != null)
                sequence.EnterDoorway();
        }
    }
}
