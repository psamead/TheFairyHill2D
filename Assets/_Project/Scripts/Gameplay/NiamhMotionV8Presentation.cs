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
        private Transform nearBoot, farBoot;
        private bool adjustedLegs;
        private bool staticWasEnabled;
        private SpriteRenderer raisedVisual;
        private Sprite raisedSprite;
        private float raisedRemaining;
        private SpriteRenderer stoneVisual;
        private Sprite angledBack, centeredBack;
        private bool[] savedPartVisibility;

        public bool IsIdle => animator != null && !animator.IsInTransition(0) &&
            animator.GetCurrentAnimatorStateInfo(0).fullPathHash == Idle;

        public bool TryShowRaisedCross(float duration)
        {
            if (!isActiveAndEnabled || parts == null || (stoneVisual != null && stoneVisual.enabled)) return false;
            if (raisedSprite == null) raisedSprite = Resources.Load<Sprite>("Niamh/CrossRaisedStory");
            if (raisedSprite == null)
            {
                Debug.LogWarning("Raised-cross sprite is missing; keeping the normal v8 visual.", this);
                return false;
            }
            if (raisedVisual == null)
                raisedVisual = CreatePose("Raised Cross Story Pose", raisedSprite);
            raisedRemaining = Mathf.Max(raisedRemaining, duration);
            ShowPose(raisedVisual);
            return true;
        }

        private SpriteRenderer CreatePose(string name, Sprite sprite)
        {
            var child = new GameObject(name);
            child.transform.SetParent(transform, false);
            var pose = child.AddComponent<SpriteRenderer>();
            pose.enabled = false;
            pose.sprite = sprite;
            pose.sortingOrder = 8;
            foreach (var part in parts)
            {
                if (part == null) continue;
                pose.sharedMaterial = part.sharedMaterial;
                pose.sortingLayerID = part.sortingLayerID;
                break;
            }
            return pose;
        }

        private void ShowPose(SpriteRenderer pose)
        {
            if (pose.enabled) return;
            savedPartVisibility ??= new bool[parts.Length];
            for (int i = 0; i < parts.Length; i++)
                savedPartVisibility[i] = parts[i] != null && parts[i].enabled;
            SetPartsVisible(false);
            ApplyFacing();
            pose.enabled = true;
        }

        private void HidePose(SpriteRenderer pose)
        {
            if (pose == null || !pose.enabled) return;
            pose.enabled = false;
            for (int i = 0; i < parts.Length; i++)
                if (parts[i] != null) parts[i].enabled = savedPartVisibility[i];
            currentState = 0;
        }

        public void BeginStoneInspection(float offsetToStone)
        {
            if (!isActiveAndEnabled || parts == null || raisedRemaining > 0 || inspectingTracks) return;
            bool centered = Mathf.Abs(offsetToStone) <= 0.25f;
            if (centered && centeredBack == null)
                centeredBack = Resources.Load<Sprite>("Niamh/StoneInspectionCenter");
            if (!centered && angledBack == null)
                angledBack = Resources.Load<Sprite>("Niamh/StoneInspectionBack");
            Sprite sprite = centered ? centeredBack : angledBack;
            if (sprite == null) return;
            if (stoneVisual == null) stoneVisual = CreatePose("Stone Inspection Back", sprite);
            stoneVisual.sprite = sprite;
            // The central cutout has 684 painted rows in a 700-pixel canvas.
            float paintedHeight = sprite.bounds.size.y * (centered ? 684f / 700f : 1f);
            stoneVisual.transform.localScale = Vector3.one * (2.1f / (paintedHeight * Mathf.Abs(transform.lossyScale.y)));
            ShowPose(stoneVisual);
            bool mirror = !centered && offsetToStone < 0;
            stoneVisual.flipX = mirror != (transform.lossyScale.x < 0);
        }

        // Forward tip of the cross on the authored 350 x 699 pose, measured from its bottom-left.
        public Vector3 CrossPosition => raisedVisual.transform.TransformPoint(
            (new Vector2(333f, 631f) - raisedSprite.pivot) / raisedSprite.pixelsPerUnit);

        private Transform chestArt;
        // The v6 chest mark in the idle rig's 327 x 699 sprite canvas, relative to its foot pivot.
        public Vector3 ChestCrossPosition => (chestArt != null ? chestArt : transform)
            .TransformPoint(new Vector3(1.51f, 4.05f, 0f));

        // The worn cross sits inside the cloak, behind the forest casting point.
        public Vector3 CollarPosition => (chestArt != null ? chestArt : transform)
            .TransformPoint(new Vector3(.84f, 4.32f, 0f));

        public void EndRaisedCross()
        {
            raisedRemaining = 0;
            HidePose(raisedVisual);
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
            chestArt = transform.Find("Motion/Body/Art");
            nearBoot = transform.Find("Motion/NearLeg/Boot");
            farBoot = transform.Find("Motion/FarLeg_Derived/Boot");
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

        private bool inspectingTracks;
        private Transform[] inspectionParts;
        private readonly Vector3[] uprightPositions = new Vector3[4];
        private readonly Quaternion[] uprightRotations = new Quaternion[4];
        private float inspectionStart, inspectionDuration;

        public void BeginTrackInspection(float duration)
        {
            if (inspectingTracks || animator == null) return;
            if (inspectionParts == null)
            {
                Transform motion = transform.Find("Motion");
                inspectionParts = new[] { motion.Find("Body"), motion.Find("HairBack"), motion.Find("Arm"), motion.Find("Head") };
            }
            ResetStepScales();
            ClearLandingRenderOffset();
            ApplyFacing();
            animator.Play(Idle, 0, 0f);
            animator.Update(0f);
            animator.enabled = false;
            for (int i = 0; i < inspectionParts.Length; i++)
            {
                uprightPositions[i] = inspectionParts[i].localPosition;
                uprightRotations[i] = inspectionParts[i].localRotation;
            }
            inspectingTracks = true;
            inspectionStart = Time.time;
            inspectionDuration = duration;
        }

        private void PoseInspection(float amount)
        {
            // The art pivots are siblings of the legs in Motion's hip-local coordinates.
            Quaternion bend = Quaternion.Euler(0f, 0f, -34f * amount);
            for (int i = 0; i < inspectionParts.Length; i++)
            {
                inspectionParts[i].localPosition = bend * uprightPositions[i];
                inspectionParts[i].localRotation = bend * uprightRotations[i];
            }
            inspectionParts[3].localRotation *= Quaternion.Euler(0f, 0f, -15f * amount);
        }

        public void EndInspection()
        {
            HidePose(stoneVisual);
            if (!inspectingTracks) return;
            PoseInspection(0f);
            inspectingTracks = false;
            animator.enabled = true;
            currentState = 0;
        }

        private void Update()
        {
            if (inspectingTracks)
            {
                float elapsed = Time.time - inspectionStart;
                float ramp = Mathf.Min(elapsed / 0.55f, (inspectionDuration - elapsed) / 0.55f);
                PoseInspection(Mathf.SmoothStep(0f, 1f, Mathf.Clamp01(ramp)));
                return;
            }
            if (player == null || player.Body == null || animator == null) return;
            ResetStepScales();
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
            animator.speed = player.InRunLanding ? Mathf.Max(0.05f, speed / 2.4f) : 1f;
            if (player.ReleasedLanding) next = Land;
            else if (player.InRunLanding) next = Run;
            else if (player.RecoveringFromLanding) next = Land;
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
                if (player.InRunLanding || next == Land || next == Apex) animator.Play(next, 0, 0f);
                else animator.CrossFadeInFixedTime(next, currentState == 0 ? 0f : 0.06f);
                currentState = next;
            }
        }

        private void LateUpdate()
        {
            ClearLandingRenderOffset();
            if (inspectingTracks || currentState != Land || raisedRemaining > 0 || (!player.RecoveringFromLanding && !player.ReleasedLanding)) return;
            // Rigidbody interpolation still shows the last airborne step on the contact frame.
            Vector3 delta = player.Body.position - (Vector2)player.transform.position;
            landingRenderOffset = transform.parent.InverseTransformVector(delta);
            transform.localPosition += landingRenderOffset;
            // Pin these five authored poses to the physics contact clock, including at low render rates.
            float elapsed = Time.time - player.LastLandingTime;
            float duration = player.ReleasedLanding ? player.ReleasedDuration : PlayerController2D.LandingRecoverySeconds;
            animator.Play(Land, 0, Mathf.Clamp01(elapsed / duration));
            animator.Update(0f);
            if (player.ReleasedLanding && player.ReleasedDistance > 0f && nearBoot && farBoot)
                PoseStoppingSteps();
        }

        // Allocate progressively shorter strides along the braking distance. Each loaded
        // boot stays at its world-space plant while the opposite boot arcs to the next one.
        private void PoseStoppingSteps()
        {
            float distance = player.ReleasedDistance;
            int count = Mathf.Max(1, Mathf.CeilToInt(distance / 0.45f));
            float travel = Mathf.Clamp(Mathf.Abs(player.Body.position.x - player.LandingStartX), 0f, distance);
            int step = 0;
            while (step + 1 < count && travel >= StepBoundary(step + 1, count, distance)) step++;
            float start = StepBoundary(step, count, distance);
            float end = StepBoundary(step + 1, count, distance);
            float phase = Mathf.InverseLerp(start, end, travel);
            float plant = step == count - 1 ? distance : (start + end) * 0.5f;
            float previous = step == 0 ? 0f : (StepBoundary(step - 1, count, distance) + start) * 0.5f;
            float next = step + 2 >= count ? distance : (end + StepBoundary(step + 2, count, distance)) * 0.5f;
            float swing = Mathf.SmoothStep(previous, next, phase);
            float lift = Mathf.Min(0.11f, (end - start) * 0.24f) * Mathf.Sin(Mathf.PI * phase);
            bool nearSupports = step % 2 == 0;
            PoseBoot(nearSupports ? nearBoot : farBoot, plant - travel, 0f);
            PoseBoot(nearSupports ? farBoot : nearBoot, swing - travel, lift);
            adjustedLegs = true;
        }

        private static float StepBoundary(int index, int count, float distance)
        {
            float t = (float)index / count;
            return distance * t * (1.30f - 0.30f * t);
        }

        private void PoseBoot(Transform boot, float forward, float lift)
        {
            Transform leg = boot.parent;
            // Art is pivoted at the hip. Roll onto the heel ahead of the hips
            // and the toe behind them, using the full leg length for the reach.
            float contactX = forward >= 0f ? -0.24f : 0.26f;
            Vector2 sole = new Vector2(contactX, -leg.parent.localPosition.y);
            Vector2 target = sole + new Vector2(forward, lift) / Mathf.Abs(transform.lossyScale.x);
            leg.localRotation = Quaternion.Euler(0, 0, Vector2.SignedAngle(sole, target));
            leg.localScale = Vector3.one * (target.magnitude / sole.magnitude);
            boot.localRotation = Quaternion.identity;
        }

        private void ResetStepScales()
        {
            if (!adjustedLegs) return;
            nearBoot.parent.localScale = farBoot.parent.localScale = Vector3.one;
            adjustedLegs = false;
        }

        private void ClearLandingRenderOffset()
        {
            if (landingRenderOffset == Vector3.zero) return;
            transform.localPosition -= landingRenderOffset;
            landingRenderOffset = Vector3.zero;
        }

        private void OnDisable()
        {
            EndInspection();
            ResetStepScales();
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
