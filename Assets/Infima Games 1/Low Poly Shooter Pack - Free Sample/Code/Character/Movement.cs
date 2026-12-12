// Copyright 2021, Infima Games. All Rights Reserved.

using UnityEngine;
using UnityEngine.InputSystem;

namespace InfimaGames.LowPolyShooterPack
{
    [RequireComponent(typeof(Rigidbody), typeof(CapsuleCollider))]
    public class Movement : MovementBehaviour
    {
        #region FIELDS SERIALIZED

        [Header("Audio Clips")]

        [Tooltip("The audio clip that is played while walking.")]
        [SerializeField]
        private AudioClip audioClipWalking;

        [Tooltip("The audio clip that is played while running.")]
        [SerializeField]
        private AudioClip audioClipRunning;

        [Header("Speeds")]

        [SerializeField]
        private float speedWalking = 5.0f;

        [Tooltip("How fast the player moves while running."), SerializeField]
        private float speedRunning = 9.0f;

        [Header("Mods")]

        [Tooltip("Peak height of a jump, in meters."), SerializeField]
        private float jumpHeight = 1.2f;

        [Tooltip("How long after leaving a ledge you can still jump."), SerializeField]
        private float coyoteTime = 0.1f;

        [Tooltip("How early a jump press is remembered before landing."), SerializeField, Min(0.02f)]
        private float jumpBufferTime = 0.12f;

        [Tooltip("Extra gravity while falling. 1 = normal."), SerializeField, Min(1.0f)]
        private float fallGravityMultiplier = 2.0f;

        [Tooltip("The fastest the player can fall."), SerializeField]
        private float maxFallSpeed = 40.0f;

        [Tooltip("Layers that count as ground."), SerializeField]
        private LayerMask groundLayers = ~0;

        [Tooltip("The steepest slope you can stand on."), SerializeField, Range(0.0f, 89.0f)]
        private float maxSlopeAngle = 50.0f;

        [Tooltip("Keeps you attached to the ground on ramps and small drops."), SerializeField]
        private float groundSnapDistance = 0.2f;

        //Ground and jump state, set at runtime.
        private Vector3 groundNormal = Vector3.up;
        private float groundGap;
        private Vector3 steepNormal;
        private float coyoteTimer;
        private float jumpBufferTimer;
        private float ignoreGroundTimer;

        #endregion

        #region FIELDS

        private Rigidbody rigidBody;
        private CapsuleCollider capsule;
        private AudioSource audioSource;
        private CharacterBehaviour playerCharacter;
        private WeaponBehaviour equippedWeapon;
        private bool grounded;
        private readonly RaycastHit[] groundHits = new RaycastHit[8];

        #endregion

        #region UNITY FUNCTIONS

        protected override void Awake()
        {
            playerCharacter = ServiceLocator.Current.Get<IGameModeService>().GetPlayerCharacter();
        }

        protected override void Start()
        {
            rigidBody = GetComponent<Rigidbody>();
            rigidBody.constraints = RigidbodyConstraints.FreezeRotation;
            capsule = GetComponent<CapsuleCollider>();

            //Frictionless, so the player doesn't stick to walls in mid-air.
            capsule.material = new PhysicsMaterial("PlayerFrictionless")
            {
                dynamicFriction = 0.0f,
                staticFriction = 0.0f,
                frictionCombine = PhysicsMaterialCombine.Minimum
            };

            audioSource = GetComponent<AudioSource>();
            audioSource.clip = audioClipWalking;
            audioSource.loop = true;
        }

        protected override void FixedUpdate()
        {
            float deltaTime = Time.fixedDeltaTime;

            ignoreGroundTimer -= deltaTime;
            CheckGround();

            coyoteTimer = grounded ? coyoteTime : coyoteTimer - deltaTime;

            MoveCharacter();

            jumpBufferTimer -= deltaTime;
        }

        protected override void Update()
        {
            equippedWeapon = playerCharacter.GetInventory().GetEquipped();
            PlayFootstepSounds();
        }

        #endregion

        #region INPUT
        public void OnJump(InputAction.CallbackContext context)
        {
            if (context.performed)
                jumpBufferTimer = jumpBufferTime;
        }

        #endregion

        #region METHODS

        private void CheckGround()
        {
            bool wasGrounded = grounded;
            grounded = false;
            groundNormal = Vector3.up;
            steepNormal = Vector3.zero;
            groundGap = 0.0f;

            //Don't re-ground on the first few frames of a jump.
            if (ignoreGroundTimer > 0.0f)
                return;

            Bounds bounds = capsule.bounds;
            float radius = bounds.extents.x * 0.95f;
            float restDistance = bounds.extents.y - radius;
            float probe = wasGrounded ? groundSnapDistance : 0.05f;

            int count = Physics.SphereCastNonAlloc(bounds.center, radius, Vector3.down,
                groundHits, restDistance + probe, groundLayers, QueryTriggerInteraction.Ignore);

            float closest = float.MaxValue;
            for (int i = 0; i < count; i++)
            {
                RaycastHit hit = groundHits[i];

                //Skip ourselves, and anything already overlapping the cast.
                if (hit.collider.attachedRigidbody == rigidBody || hit.distance <= 0.0f)
                    continue;

                //A sphere cast reports a slanted normal on step edges, so check the real surface too.
                Vector3 normal = hit.normal;
                Vector3 inward = -Vector3.ProjectOnPlane(normal, Vector3.up).normalized * 0.02f;
                var ray = new Ray(hit.point + inward + Vector3.up * 0.05f, Vector3.down);
                if (hit.collider.Raycast(ray, out RaycastHit surface, 0.1f))
                    normal = surface.normal;

                if (Vector3.Angle(normal, Vector3.up) > maxSlopeAngle)
                {
                    steepNormal = normal;
                    continue;
                }

                if (hit.distance >= closest)
                    continue;

                closest = hit.distance;
                grounded = true;
                groundNormal = normal;
                groundGap = Mathf.Max(0.0f, hit.distance - restDistance);
            }
        }

        private void MoveCharacter()
        {
            Vector2 frameInput = playerCharacter.GetInputMovement();
            var movement = new Vector3(frameInput.x, 0.0f, frameInput.y);
            movement *= playerCharacter.IsRunning() ? speedRunning : speedWalking;
            movement = transform.TransformDirection(movement);

            Vector3 velocity = rigidBody.linearVelocity;

            if (jumpBufferTimer > 0.0f && (grounded || coyoteTimer > 0.0f))
            {
                velocity = new Vector3(movement.x,
                    Mathf.Sqrt(2.0f * -Physics.gravity.y * jumpHeight), movement.z);

                grounded = false;
                jumpBufferTimer = 0.0f;
                coyoteTimer = 0.0f;
                ignoreGroundTimer = 0.15f;
            }
            else if (grounded)
            {
                //No input gives zero velocity, so you stop dead.
                velocity = Vector3.ProjectOnPlane(movement, groundNormal).normalized * movement.magnitude;

                //Only snap across a real gap, so we don't push into step edges.
                if (groundGap > 0.03f)
                    velocity += Vector3.down * (groundGap / Time.fixedDeltaTime);
            }
            else
            {
                //Direct control in the air too, with no leftover momentum.
                Vector3 horizontal = movement;

                //Don't allow climbing slopes that are too steep.
                Vector3 wall = Vector3.ProjectOnPlane(steepNormal, Vector3.up).normalized;
                if (Vector3.Dot(horizontal, wall) < 0.0f)
                    horizontal = Vector3.ProjectOnPlane(horizontal, wall);

                velocity = new Vector3(horizontal.x, velocity.y, horizontal.z);

                if (velocity.y < 0.0f)
                    velocity += Physics.gravity * ((fallGravityMultiplier - 1.0f) * Time.fixedDeltaTime);

                velocity.y = Mathf.Max(velocity.y, -maxFallSpeed);
            }

            //No gravity on the ground, so we don't slide down slopes.
            rigidBody.useGravity = !grounded;
            rigidBody.linearVelocity = velocity;
        }

        private void PlayFootstepSounds()
        {
            Vector3 horizontal = Vector3.ProjectOnPlane(rigidBody.linearVelocity, Vector3.up);

            if (grounded && horizontal.sqrMagnitude > 0.1f)
            {
                audioSource.clip = playerCharacter.IsRunning() ? audioClipRunning : audioClipWalking;
                if (!audioSource.isPlaying)
                    audioSource.Play();
            }
            else if (audioSource.isPlaying)
                audioSource.Pause();
        }

        #endregion
    }
}