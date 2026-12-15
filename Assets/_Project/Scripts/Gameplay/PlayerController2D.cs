using UnityEngine;
using UnityEngine.InputSystem;

namespace TheFairyHills.Gameplay
{
    /// <summary>Small keyboard-first platform controller for the Chapter 1 classroom graybox.</summary>
    [RequireComponent(typeof(Rigidbody2D), typeof(CapsuleCollider2D))]
    public sealed class PlayerController2D : MonoBehaviour
    {
        [SerializeField] private Rigidbody2D body;
        [SerializeField] private CapsuleCollider2D capsule;
        [SerializeField] private SpriteRenderer playerVisual;
        [SerializeField] private ChapterHUD hud;
        [SerializeField] private float walkSpeed = 2.30f;
        [SerializeField] private float runSpeed = 5.6f;
        [SerializeField] private float jumpVelocity = 12f;
        [SerializeField] private float risingGravity = 30f;
        [SerializeField] private float fallingGravity = 45f;
        [SerializeField] private float coyoteDuration = 0.10f;
        [SerializeField] private float jumpBufferDuration = 0.12f;
        [SerializeField] private float groundCastDistance = 0.035f;
        [SerializeField] private float interactionRadius = 1.65f;
        [SerializeField] private float ironPulseRadius = 4.5f;
        [SerializeField] private float leftBoundary;
        [SerializeField] private float rightBoundary = 100f;

        private readonly Collider2D[] overlapBuffer = new Collider2D[24];
        private readonly RaycastHit2D[] groundHitBuffer = new RaycastHit2D[8];
        private ContactFilter2D overlapFilter;
        private ContactFilter2D groundFilter;
        private float horizontalInput;
        private float coyoteTimer;
        private float jumpBufferTimer;
        private bool running;
        private WalkableContour2D groundContour;
        private bool jumpCutQueued;
        private Vector2 lastSafePosition;
        private PlayerInteractionTarget nearestTarget;
        private float ironPulsePoseRemaining;
        private ThornWall storyWall;
        private bool holdingStoryPose;
        private NiamhMotionV8Presentation motionPresentation;
        private PhysicsMaterial2D movementMaterial;

        private ChapterSceneLoader loader;
        private readonly System.Collections.Generic.HashSet<Key> suppressedKeys = new System.Collections.Generic.HashSet<Key>();
        private static readonly Key[] GameplayKeys = { Key.A, Key.D, Key.LeftArrow, Key.RightArrow, Key.LeftShift,
            Key.RightShift, Key.Space, Key.E, Key.Q };
        public bool StoryLocked => holdingStoryPose || ironPulsePoseRemaining > 0;
        private float pickupLessonUntil;
        private bool hasIronCrossFallback;
        public bool HasIronCross => GameState.Instance != null ? GameState.Instance.HasIronCross : hasIronCrossFallback;
        public Rigidbody2D Body => body;
        public bool StandingForEntry => IsGrounded && GroundCollider != null &&
            body.linearVelocity.sqrMagnitude < 0.0001f &&
            (motionPresentation == null || !motionPresentation.isActiveAndEnabled || motionPresentation.IsIdle);
        public const float LandingRecoverySeconds = 0.20f;
        public float LastLandingTime { get; private set; } = float.NegativeInfinity;
        private bool runTakeoff;
        private float lastAirSpeed;
        private bool sampledAirInput;
        private bool plantedLanding;
        public bool ReleasedLanding { get; private set; }
        public float LandingStartX { get; private set; }
        public float ReleasedDistance { get; private set; }
        public float ReleasedDuration { get; private set; }
        private float releaseDirection;
        public bool InRunLanding { get; private set; }
        public bool RecoveringFromLanding => plantedLanding && Time.time - LastLandingTime < LandingRecoverySeconds - 0.00001f;
        private bool descendedSinceContact;

        public bool IsGrounded { get; private set; }
        public Collider2D GroundCollider { get; private set; }
        public Vector2 GroundPoint { get; private set; }
        public event System.Action Jumped;
        public bool FacingLeft => playerVisual != null && playerVisual.flipX;
        internal void FaceLeft(bool left)
        {
            if (playerVisual != null) playerVisual.flipX = left;
        }
        public float WalkSpeed => walkSpeed;
        public float RunSpeed => runSpeed;

        public void Configure(SpriteRenderer visual, ChapterHUD sceneHud, float minX, float maxX)
        {
            body = GetComponent<Rigidbody2D>();
            capsule = GetComponent<CapsuleCollider2D>();
            playerVisual = visual;
            hud = sceneHud;
            leftBoundary = minX;
            rightBoundary = maxX;
        }

        public void ConfigureLevel(ChapterHUD sceneHud, float sceneLength)
        {
            hud = sceneHud;
            leftBoundary = 0f;
            rightBoundary = sceneLength;
            LastLandingTime = float.NegativeInfinity;
            descendedSinceContact = false;
            ReleasedLanding = runTakeoff = InRunLanding = sampledAirInput = false;
            IsGrounded = false;
            GroundCollider = null;
        }

        private void Awake()
        {
            loader = FindFirstObjectByType<ChapterSceneLoader>();
            motionPresentation = GetComponentInChildren<NiamhMotionV8Presentation>();
            if (body == null) body = GetComponent<Rigidbody2D>();
            if (capsule == null) capsule = GetComponent<CapsuleCollider2D>();
            // Input sets horizontal speed directly. Friction on a wall should not cancel a jump or fall.
            if (capsule.sharedMaterial == null && body.sharedMaterial == null)
            {
                movementMaterial = new PhysicsMaterial2D("Niamh Movement")
                {
                    friction = 0f,
                    bounciness = 0f
                };
                capsule.sharedMaterial = movementMaterial;
            }
            body.gravityScale = 0f;
            body.freezeRotation = true;
            body.interpolation = RigidbodyInterpolation2D.Interpolate;
            overlapFilter = ContactFilter2D.noFilter;
            overlapFilter.useTriggers = true;
            groundFilter = ContactFilter2D.noFilter;
            groundFilter.useTriggers = false;
            lastSafePosition = body.position;
        }

        private void Update()
        {
            var satchel = hud != null ? hud.Satchel : null;
            var keyboard = Keyboard.current;
            if (satchel != null && satchel.IsOpen)
            {
                if (satchel.TogglePressed || (keyboard != null && keyboard.escapeKey.wasPressedThisFrame))
                    satchel.Close();
                ClearInput();
                SuppressHeldKeys(keyboard);
                return;
            }
            if ((satchel != null && satchel.ConsumedClose) || ChapterPause.Active ||
                (loader != null && loader.IsLoading) || OpeningSequencePlayer.BlocksGameplay)
            {
                ClearInput();
                SuppressHeldKeys(keyboard);
                return;
            }
            if (holdingStoryPose)
            {
                if (storyWall != null && storyWall.isActiveAndEnabled && storyWall.IsPresenting) return;
                holdingStoryPose = false;
                SuppressHeldKeys(keyboard);
                if (motionPresentation != null) motionPresentation.EndRaisedCross();
            }
            if (ironPulsePoseRemaining > 0)
            {
                ironPulsePoseRemaining = Mathf.Max(0, ironPulsePoseRemaining - Time.deltaTime);
                horizontalInput = 0; jumpBufferTimer = 0; jumpCutQueued = false;
                RefreshInteractionPrompt();
                return;
            }
            if (keyboard != null && suppressedKeys.Count > 0)
                foreach (var key in GameplayKeys)
                    if (!keyboard[key].isPressed && !keyboard[key].wasReleasedThisFrame) suppressedKeys.Remove(key);
            if (satchel != null && satchel.TogglePressed && satchel.CanOpenInventory(this))
            {
                // Give an actionable world interaction or thorn encounter first use of this frame.
                RefreshInteractionPrompt();
                var wall = keyboard != null && keyboard.qKey.wasPressedThisFrame ? FindPulseTarget() : null;
                if (wall != null)
                    ReleaseIronPulse(wall);
                else if (keyboard != null && keyboard.eKey.wasPressedThisFrame && nearestTarget != null)
                    Interact();
                else
                {
                    ClearInput();
                    hud.SetPrompt(string.Empty);
                    pickupLessonUntil = 0;
                    satchel.Open();
                }
                return;
            }
            if (keyboard == null)
            {
                horizontalInput = 0f;
                return;
            }

            bool left = Held(keyboard, Key.A) || Held(keyboard, Key.LeftArrow);
            bool right = Held(keyboard, Key.D) || Held(keyboard, Key.RightArrow);
            horizontalInput = (right ? 1f : 0f) - (left ? 1f : 0f);
            running = horizontalInput != 0f && !Held(keyboard, Key.LeftShift) && !Held(keyboard, Key.RightShift);
            if (playerVisual != null && horizontalInput != 0f && !RecoveringFromLanding)
                playerVisual.flipX = horizontalInput < 0f;

            if (keyboard.spaceKey.wasPressedThisFrame)
                jumpBufferTimer = jumpBufferDuration;
            else
                jumpBufferTimer = Mathf.Max(0f, jumpBufferTimer - Time.deltaTime);

            if (keyboard.spaceKey.wasReleasedThisFrame && !suppressedKeys.Contains(Key.Space))
                jumpCutQueued = true;

            if (keyboard.eKey.wasPressedThisFrame)
                Interact();
            if (keyboard.qKey.wasPressedThisFrame && GameState.Instance != null && GameState.Instance.LearnedIronPulse)
                ReleaseIronPulse();

            RefreshInteractionPrompt();

            if (body.position.y < -6f)
            {
                body.position = lastSafePosition;
                body.linearVelocity = Vector2.zero;
            }
        }

        private void SuppressHeldKeys(Keyboard keyboard)
        {
            if (keyboard == null) return;
            foreach (var key in GameplayKeys)
                if (keyboard[key].isPressed) suppressedKeys.Add(key);
        }

        private bool Held(Keyboard keyboard, Key key) => keyboard[key].isPressed && !suppressedKeys.Contains(key);

        private void ClearInput()
        {
            ReleasedLanding = runTakeoff = InRunLanding = false;
            horizontalInput = 0;
            running = false;
            jumpBufferTimer = 0;
            jumpCutQueued = false;
        }

        private void FixedUpdate()
        {
            if (holdingStoryPose || (loader != null && loader.IsLoading)) { body.linearVelocity = Vector2.zero; return; }
            if (OpeningSequencePlayer.BlocksGameplay) ClearInput();
            bool grounded = CheckGrounded();
            if (grounded)
                coyoteTimer = coyoteDuration;
            else
                coyoteTimer = Mathf.Max(0f, coyoteTimer - Time.fixedDeltaTime);

            Vector2 velocity = body.linearVelocity;
            // Read the preceding physics result before replacing horizontal velocity.
            if (sampledAirInput && runTakeoff) lastAirSpeed = velocity.x;
            float speed = running ? runSpeed : walkSpeed;
            if (!grounded) InRunLanding = false;
            velocity.x = RecoveringFromLanding && grounded ? 0f : horizontalInput * speed;

            if (runTakeoff && horizontalInput == 0f)
                velocity.x = Mathf.MoveTowards(body.linearVelocity.x, 0f, 9f * Time.fixedDeltaTime);

            if (ReleasedLanding)
            {
                float time = Time.fixedTime - LastLandingTime;
                if (!grounded || horizontalInput != 0f || time >= ReleasedDuration)
                    ReleasedLanding = false;
                else
                {
                    // Integrate the eased stop over this physics step. Its terminal acceleration is zero.
                    float before = Mathf.Clamp01(1f - (time - Time.fixedDeltaTime) / ReleasedDuration);
                    float after = Mathf.Clamp01(1f - time / ReleasedDuration);
                    velocity.x = releaseDirection * ReleasedDistance *
                        (before * before * before - after * after * after) / Time.fixedDeltaTime;
                }
            }
            if (InRunLanding)
            {
                float target = velocity.x;
                velocity.x = Mathf.MoveTowards(body.linearVelocity.x, target,
                    (target == 0f ? 6f : 5f) * Time.fixedDeltaTime);
                InRunLanding = velocity.x != target;
            }

            if (jumpBufferTimer > 0f && (grounded || coyoteTimer > 0f))
            {
                LastLandingTime = float.NegativeInfinity;
                velocity.x = horizontalInput * speed;
                ReleasedLanding = false;
                runTakeoff = running;
                lastAirSpeed = horizontalInput * speed;
                InRunLanding = false;
                velocity.y = jumpVelocity;
                jumpBufferTimer = 0f;
                coyoteTimer = 0f;
                grounded = false;
                Jumped?.Invoke();
            }

            if (jumpCutQueued && velocity.y > 0f)
                velocity.y *= 0.5f;
            jumpCutQueued = false;

            if (grounded && groundContour != null)
                velocity.y = groundContour.VerticalSpeed(capsule, velocity.x, Time.fixedDeltaTime);
            else if (grounded && velocity.y <= 0f)
                velocity.y = 0f;
            else if (!grounded)
            {
                float gravity = velocity.y > 0f ? risingGravity : fallingGravity;
                velocity.y = Mathf.Max(-22f, velocity.y - gravity * Time.fixedDeltaTime);
            }

            sampledAirInput = !grounded && horizontalInput != 0f;
            if (!grounded && velocity.y < -0.2f) descendedSinceContact = true;

            float halfWidth = capsule.bounds.extents.x;
            if ((body.position.x <= leftBoundary + halfWidth && velocity.x < 0f) ||
                (body.position.x >= rightBoundary - halfWidth && velocity.x > 0f))
                velocity.x = 0f;

            body.linearVelocity = velocity;
            IsGrounded = grounded;
            if (grounded && (groundContour != null || body.position.y > -0.15f))
                lastSafePosition = body.position;
        }

        private void OnCollisionEnter2D(Collision2D collision) => RegisterLanding(collision);
        private void OnCollisionStay2D(Collision2D collision) => RegisterLanding(collision);

        private void RegisterLanding(Collision2D collision)
        {
            if (!descendedSinceContact) return;
            for (int i = 0; i < collision.contactCount; i++)
            {
                if (collision.GetContact(i).normal.y <= 0.5f) continue;
                LastLandingTime = Time.fixedTime;
                descendedSinceContact = false;
                ReleasedLanding = runTakeoff && horizontalInput == 0f;
                InRunLanding = runTakeoff && !ReleasedLanding;
                plantedLanding = !runTakeoff;
                runTakeoff = false;
                float entrySpeed = InRunLanding ? lastAirSpeed * 0.86f : 0f;
                if (ReleasedLanding)
                {
                    float residual = body.linearVelocity.x;
                    entrySpeed = Mathf.Abs(residual) < 0.55f ? 0f : residual;
                    releaseDirection = Mathf.Sign(entrySpeed);
                    LandingStartX = body.position.x;
                    ReleasedDuration = 0.36f + 0.12f * Mathf.Abs(entrySpeed);
                    ReleasedDistance = Mathf.Abs(entrySpeed) * ReleasedDuration / 3f;
                }
                body.linearVelocity = new Vector2(entrySpeed, body.linearVelocity.y);
                break;
            }
        }

        private void OnDisable()
        {
            ReleasedLanding = runTakeoff = InRunLanding = false;
            holdingStoryPose = false;
            storyWall = null;
            ironPulsePoseRemaining = 0;
            horizontalInput = 0;
            jumpBufferTimer = 0;
            jumpCutQueued = false;
        }

        private void OnDestroy()
        {
            if (movementMaterial != null) Destroy(movementMaterial);
        }

        private bool CheckGrounded()
        {
            var previous = GroundCollider;
            // Only the continuous road that supported the last tick gets the extra downhill reach.
            float reach = groundCastDistance;
            if (IsGrounded && groundContour != null)
                reach += Mathf.Abs(body.linearVelocity.x) * Time.fixedDeltaTime;
            GroundCollider = null;
            if (capsule == null) return false;
            int count = capsule.Cast(Vector2.down, groundFilter, groundHitBuffer, reach);
            float nearest = float.PositiveInfinity;
            for (int i = 0; i < count; i++)
            {
                RaycastHit2D hit = groundHitBuffer[i];
                if (hit.collider != null && hit.normal.y > 0.5f && hit.distance < nearest &&
                    (hit.distance <= groundCastDistance || hit.collider == previous))
                { GroundCollider = hit.collider; GroundPoint = hit.point; nearest = hit.distance; }
            }
            if (GroundCollider != previous || GroundCollider == null)
                groundContour = GroundCollider != null ? GroundCollider.GetComponent<WalkableContour2D>() : null;
            return GroundCollider != null;
        }

        private void RefreshInteractionPrompt()
        {
            nearestTarget = null;
            if (hud == null) return;

            int count = Physics2D.OverlapCircle(transform.position + Vector3.up * 0.8f,
                interactionRadius, overlapFilter, overlapBuffer);
            float nearestDistance = float.MaxValue;
            for (int i = 0; i < count; i++)
            {
                Collider2D hit = overlapBuffer[i];
                if (hit == null || hit.transform.IsChildOf(transform)) continue;
                PlayerInteractionTarget target = hit.GetComponentInParent<PlayerInteractionTarget>();
                if (target == null || !target.CanInteract) continue;
                Vector2 closest = hit.ClosestPoint(transform.position + Vector3.up * 0.8f);
                float distance = ((Vector2)transform.position + Vector2.up * 0.8f - closest).sqrMagnitude;
                if (distance < nearestDistance)
                {
                    nearestDistance = distance;
                    nearestTarget = target;
                }
            }

            string prompt = nearestTarget != null ? nearestTarget.Prompt : string.Empty;
            var state = GameState.Instance;
            hud.SetControlHints(state != null && state.HasIronCross, state != null && state.LearnedIronPulse);
            hud.SetPrompt(prompt);
        }

        private void Interact()
        {
            RefreshInteractionPrompt();
            if (nearestTarget != null)
                nearestTarget.Interact(this);
        }

        private void ReleaseIronPulse(ThornWall nearestWall = null)
        {
            if (ironPulsePoseRemaining > 0) return;
            if (!HasIronCross)
            {
                if (hud != null) hud.ShowInteractionFeedback("The iron cross is still missing.");
                return;
            }

            if (nearestWall == null) nearestWall = FindPulseTarget();
            if (nearestWall != null)
            {
                // Builder wall pivots can be offset from the visible, blocking wall.
                Collider2D wallCollider = nearestWall.GetComponent<Collider2D>();
                float wallX = wallCollider != null ? wallCollider.bounds.center.x : nearestWall.transform.position.x;
                if (playerVisual != null) playerVisual.flipX = wallX < transform.position.x;
                if (motionPresentation == null) motionPresentation = GetComponentInChildren<NiamhMotionV8Presentation>();
                if (nearestWall.FirstForestEncounter)
                {
                    storyWall = nearestWall;
                    ReleasedLanding = runTakeoff = InRunLanding = false;
                    holdingStoryPose = true;
                    if (hud != null) hud.SetPrompt(string.Empty);
                    horizontalInput = 0;
                    running = false;
                    jumpBufferTimer = 0;
                    jumpCutQueued = false;
                    body.linearVelocity = Vector2.zero;
                    storyWall.Illuminate(motionPresentation, transform.position + Vector3.up * 1.8f);
                    return;
                }
                if (motionPresentation != null && motionPresentation.TryShowRaisedCross(ThornWall.BanishPresentationSeconds))
                {
                    ironPulsePoseRemaining = ThornWall.BanishPresentationSeconds;
                    horizontalInput = 0; jumpBufferTimer = 0; jumpCutQueued = false;
                }
                nearestWall.Disperse();
            }
            else if (hud != null)
                hud.ShowInteractionFeedback("The IronPulse needs a controlled thorn wall nearby.");
        }

        private ThornWall FindPulseTarget()
        {
            int count = Physics2D.OverlapCircle(transform.position + Vector3.up,
                ironPulseRadius, overlapFilter, overlapBuffer);
            ThornWall nearestWall = null;
            float nearestDistance = float.MaxValue;
            for (int i = 0; i < count; i++)
            {
                if (overlapBuffer[i] == null) continue;
                ThornWall wall = overlapBuffer[i].GetComponentInParent<ThornWall>();
                if (wall == null || wall.IsDispersed) continue;
                if (wall.FirstForestEncounter && (GameState.Instance == null || !GameState.Instance.LearnedIronPulse)) continue;
                float distance = (wall.transform.position - transform.position).sqrMagnitude;
                if (distance < nearestDistance)
                {
                    nearestDistance = distance;
                    nearestWall = wall;
                }
            }

            return nearestWall;
        }

        public void TeachIronPulse()
        {
            var state = GameState.Instance;
            if (state == null || !state.HasIronCross || state.LearnedIronPulse || state.ForestWallCleared ||
                Time.time < pickupLessonUntil || hud == null || hud.Satchel == null ||
                !hud.Satchel.CanOpenInventory(this)) return;
            state.LearnIronPulse();
            hud.SetControlHints(true, true);
            hud.ShowMessage("Press Q to release Iron Pulse.", 4f);
        }

        public void CollectIronCross()
        {
            if (HasIronCross) return;
            hasIronCrossFallback = true;
            if (GameState.Instance != null) GameState.Instance.CollectIronCross();
        }

        internal void BeginSatchelLesson()
        {
            pickupLessonUntil = Time.time + 4f;
            if (hud != null)
            {
                hud.SetControlHints(true, false);
                hud.ShowMessage("Iron Cross found. Press G to open your satchel.", 4f);
            }
        }

        public void ShowMessage(string message, float seconds = 2f)
        {
            if (hud != null) hud.ShowMessage(message, seconds);
        }

        private void OnDrawGizmosSelected()
        {
            if (capsule != null)
            {
                Gizmos.color = Color.green;
                Bounds bounds = capsule.bounds;
                Gizmos.DrawLine(new Vector3(bounds.min.x, bounds.min.y, bounds.center.z),
                    new Vector3(bounds.min.x, bounds.min.y - groundCastDistance, bounds.center.z));
                Gizmos.DrawLine(new Vector3(bounds.max.x, bounds.min.y, bounds.center.z),
                    new Vector3(bounds.max.x, bounds.min.y - groundCastDistance, bounds.center.z));
            }
            Gizmos.color = new Color(0.9f, 0.75f, 0.25f, 0.8f);
            Gizmos.DrawWireSphere(transform.position + Vector3.up * 0.8f, interactionRadius);
        }
    }
}
