using UnityEngine;

namespace TheFairyHills.Gameplay
{
    /// <summary>Six-part art trial. Reads the existing player; never drives gameplay or physics.</summary>
    public sealed class NiamhMotionV8Presentation : MonoBehaviour
    {
        [SerializeField] private PlayerController2D player;
        [SerializeField] private SpriteRenderer staticVisual;
        [SerializeField] private Animator animator;
        [SerializeField] private SpriteRenderer[] parts;

        private static readonly int Idle = Animator.StringToHash("Base Layer.Idle");
        private static readonly int Walk = Animator.StringToHash("Base Layer.Walk");
        private static readonly int Run = Animator.StringToHash("Base Layer.Run");
        private static readonly int JumpUp = Animator.StringToHash("Base Layer.JumpUp");
        private static readonly int Apex = Animator.StringToHash("Base Layer.Apex");
        private static readonly int Fall = Animator.StringToHash("Base Layer.Fall");
        private static readonly int Land = Animator.StringToHash("Base Layer.Land");
        private SpriteRenderer armRenderer;
        private Sprite groundArm;
        private Sprite jumpArm;
        private int currentState;
        private Vector3 authoredScale;
        private Vector3 landingRenderOffset;
        private bool staticWasEnabled;
        private SpriteRenderer raisedVisual;
        private Sprite raisedSprite;
        private float raisedRemaining;
        private bool[] partVisibilityBeforeRaise;

        public bool IsIdle => animator != null && !animator.IsInTransition(0) &&
            animator.GetCurrentAnimatorStateInfo(0).fullPathHash == Idle;

        public bool TryShowRaisedCross(float duration)
        {
            if (!isActiveAndEnabled || parts == null) return false;
            if (raisedSprite == null) raisedSprite = Resources.Load<Sprite>("Niamh/CrossRaisedStory");
            if (raisedSprite == null)
            {
                Debug.LogWarning("Raised-cross sprite is missing; keeping the normal v8 visual.", this);
                return false;
            }
            if (raisedVisual == null)
            {
                var child = new GameObject("Raised Cross Story Pose");
                child.transform.SetParent(transform, false);
                raisedVisual = child.AddComponent<SpriteRenderer>();
                raisedVisual.sprite = raisedSprite;
                raisedVisual.sortingOrder = 8;
                foreach (var part in parts)
                    if (part != null)
                    {
                        raisedVisual.sharedMaterial = part.sharedMaterial;
                        raisedVisual.sortingLayerID = part.sortingLayerID;
                        break;
                    }
            }
            if (raisedRemaining <= 0)
            {
                partVisibilityBeforeRaise = new bool[parts.Length];
                for (int i = 0; i < parts.Length; i++)
                    partVisibilityBeforeRaise[i] = parts[i] != null && parts[i].enabled;
            }
            raisedRemaining = Mathf.Max(raisedRemaining, duration);
            SetPartsVisible(false);
            raisedVisual.enabled = true;
            ApplyFacing();
            return true;
        }

        // Forward tip of the cross on the authored 350 x 699 pose, measured from its bottom-left.
        public Vector3 CrossPosition => raisedVisual.transform.TransformPoint(
            (new Vector2(333f, 631f) - raisedSprite.pivot) / raisedSprite.pixelsPerUnit);

        public void EndRaisedCross()
        {
            raisedRemaining = 0;
            if (raisedVisual != null) raisedVisual.enabled = false;
            if (partVisibilityBeforeRaise != null)
                for (int i = 0; i < parts.Length && i < partVisibilityBeforeRaise.Length; i++)
                    if (parts[i] != null) parts[i].enabled = partVisibilityBeforeRaise[i];
            partVisibilityBeforeRaise = null;
            currentState = 0;
        }

        private void ApplyFacing()
        {
            Vector3 scale = authoredScale;
            scale.x = Mathf.Abs(scale.x) * (player != null && player.FacingLeft ? -1f : 1f);
            transform.localScale = scale;
        }

        public void Configure(PlayerController2D controller, SpriteRenderer rollbackVisual)
        {
            player = controller;
            staticVisual = rollbackVisual;
        }

        private void Awake()
        {
            authoredScale = transform.localScale;
            jumpArm = Resources.Load<Sprite>("Niamh/JumpArm");
            if (parts != null)
                foreach (var part in parts)
                    if (part != null && part.sprite != null && part.sprite.name == "arm")
                    {
                        armRenderer = part;
                        groundArm = part.sprite;
                        break;
                    }
        }

        private void OnEnable()
        {
            if (staticVisual != null)
            {
                staticWasEnabled = staticVisual.enabled;
                staticVisual.enabled = false;
            }
            SetPartsVisible(true);
            currentState = 0;
        }

        private void Update()
        {
            if (player == null || player.Body == null || animator == null) return;
            ApplyFacing();
            if (raisedRemaining > 0)
            {
                raisedRemaining -= Time.deltaTime;
                if (raisedRemaining > 0) return;
                EndRaisedCross();
            }

            Vector2 velocity = player.Body.linearVelocity;
            bool grounded = player.IsGrounded;
            float speed = Mathf.Abs(velocity.x);
            int next;
            if (player.RecoveringFromLanding) next = Land;
            else if (!grounded)
            {
                // Contact can cancel vertical velocity one physics step before the ground cast confirms landing.
                // Stay in the descending pose through that step.
                bool descending = velocity.y < -1.2f || currentState == Fall;
                next = velocity.y > 1.2f ? JumpUp : descending ? Fall : Apex;
            }
            else if (speed < 0.1f) next = Idle;
            else next = speed > (player.WalkSpeed + player.RunSpeed) * 0.5f ? Run : Walk;

            if (next != currentState)
            {
                if (armRenderer != null && jumpArm != null) armRenderer.sprite = grounded && next != Land ? groundArm : jumpArm;
                if (next == Land || next == Apex) animator.Play(next, 0, 0f);
                else animator.CrossFadeInFixedTime(next, currentState == 0 ? 0f : 0.06f);
                currentState = next;
            }
        }

        private void LateUpdate()
        {
            ClearLandingRenderOffset();
            if (currentState != Land || raisedRemaining > 0 || !player.RecoveringFromLanding) return;
            // Rigidbody interpolation still shows the last airborne step on the contact frame.
            Vector3 delta = player.Body.position - (Vector2)player.transform.position;
            landingRenderOffset = transform.parent.InverseTransformVector(delta);
            transform.localPosition += landingRenderOffset;
            // Pin these five authored poses to the physics contact clock, including at low render rates.
            float elapsed = Time.time - player.LastLandingTime;
            animator.Play(Land, 0, Mathf.Clamp01(elapsed / PlayerController2D.LandingRecoverySeconds));
            animator.Update(0f);
        }

        private void ClearLandingRenderOffset()
        {
            if (landingRenderOffset == Vector3.zero) return;
            transform.localPosition -= landingRenderOffset;
            landingRenderOffset = Vector3.zero;
        }

        private void OnDisable()
        {
            ClearLandingRenderOffset();
            EndRaisedCross();
            if (armRenderer != null) armRenderer.sprite = groundArm;
            SetPartsVisible(false);
            if (staticVisual != null) staticVisual.enabled = staticWasEnabled;
        }

        private void SetPartsVisible(bool visible)
        {
            if (parts == null) return;
            foreach (SpriteRenderer part in parts)
                if (part != null) part.enabled = visible;
        }
    }
}
