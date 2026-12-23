using UnityEngine;

namespace CityAdventure
{
    [RequireComponent(typeof(CharacterController))]
    public class PlayerController : MonoBehaviour
    {
        [Header("Movement Settings")]
        [SerializeField] private float walkSpeed = 5.0f;
        [SerializeField] private float runSpeed = 8.5f;
        [SerializeField] private float rotationSmoothTime = 0.12f;
        [SerializeField] private float speedSmoothTime = 0.1f;

        [Header("Jumping & Gravity")]
        [SerializeField] private float jumpHeight = 1.6f;
        [SerializeField] private float gravity = -22.0f;
        [SerializeField] private float groundedOffset = -0.15f;
        [SerializeField] private float groundedRadius = 0.35f;
        [SerializeField] private LayerMask groundLayers = ~0;

        [Header("Footsteps")]
        [SerializeField] private float walkStepInterval = 0.5f;
        [SerializeField] private float runStepInterval = 0.3f;

        private CharacterController controller;
        private Transform mainCameraTransform;

        private float verticalVelocity;
        private float rotationVelocity;
        private float currentSpeed;
        private float speedVelocity;
        private bool isGrounded;
        private float stepTimer;
        private bool canMove = true;

        public bool IsGrounded => isGrounded;
        public bool IsRunning { get; private set; }
        public float CurrentSpeed => currentSpeed;
        public float MoveMagnitude { get; private set; }
        public bool CanMove
        {
            get => canMove;
            set => canMove = value;
        }

        private void Awake()
        {
            controller = GetComponent<CharacterController>();
            if (Camera.main != null)
            {
                mainCameraTransform = Camera.main.transform;
            }
        }

        private void Start()
        {
            if (mainCameraTransform == null && Camera.main != null)
            {
                mainCameraTransform = Camera.main.transform;
            }
        }

        private void Update()
        {
            CheckGrounded();

            if (!canMove)
            {
                ApplyGravityOnly();
                return;
            }

            HandleMovement();
            HandleFootsteps();
        }

        private void CheckGrounded()
        {
            // Primary check via CharacterController
            bool ccGrounded = controller.isGrounded;

            // Secondary sphere check near feet for robustness on slopes and curbs
            Vector3 spherePosition = new Vector3(transform.position.x, transform.position.y - groundedOffset, transform.position.z);
            bool sphereGrounded = Physics.CheckSphere(spherePosition, groundedRadius, groundLayers, QueryTriggerInteraction.Ignore);

            isGrounded = ccGrounded || sphereGrounded;

            if (isGrounded && verticalVelocity < 0f)
            {
                // Small downward force to stay glued to slopes/steps
                verticalVelocity = -2f;
            }
        }

        private void HandleMovement()
        {
            float horizontal = Input.GetAxisRaw("Horizontal");
            float vertical = Input.GetAxisRaw("Vertical");
            Vector2 inputDir = new Vector2(horizontal, vertical).normalized;
            MoveMagnitude = inputDir.magnitude;

            IsRunning = Input.GetKey(KeyCode.LeftShift) && MoveMagnitude > 0.1f;
            float targetSpeed = MoveMagnitude > 0.1f ? (IsRunning ? runSpeed : walkSpeed) : 0f;

            currentSpeed = Mathf.SmoothDamp(currentSpeed, targetSpeed, ref speedVelocity, speedSmoothTime);

            Vector3 moveDirection = Vector3.zero;

            if (inputDir.magnitude >= 0.1f)
            {
                float targetRotation = Mathf.Atan2(inputDir.x, inputDir.y) * Mathf.Rad2Deg;
                if (mainCameraTransform != null)
                {
                    targetRotation += mainCameraTransform.eulerAngles.y;
                }

                float angle = Mathf.SmoothDampAngle(transform.eulerAngles.y, targetRotation, ref rotationVelocity, rotationSmoothTime);
                transform.rotation = Quaternion.Euler(0f, angle, 0f);

                moveDirection = Quaternion.Euler(0f, targetRotation, 0f) * Vector3.forward;
            }

            // Jumping
            if (Input.GetKeyDown(KeyCode.Space) && isGrounded)
            {
                verticalVelocity = Mathf.Sqrt(jumpHeight * -2f * gravity);
                if (AudioManager.Instance != null)
                {
                    AudioManager.Instance.PlayJump();
                }
            }

            // Gravity
            verticalVelocity += gravity * Time.deltaTime;

            Vector3 motion = (moveDirection * currentSpeed + Vector3.up * verticalVelocity) * Time.deltaTime;
            controller.Move(motion);
        }

        private void ApplyGravityOnly()
        {
            if (isGrounded && verticalVelocity < 0f)
            {
                verticalVelocity = -2f;
            }
            verticalVelocity += gravity * Time.deltaTime;
            controller.Move(Vector3.up * (verticalVelocity * Time.deltaTime));
            currentSpeed = 0f;
            MoveMagnitude = 0f;
            IsRunning = false;
        }

        private void HandleFootsteps()
        {
            if (!isGrounded || MoveMagnitude < 0.1f) return;

            stepTimer += Time.deltaTime;
            float interval = IsRunning ? runStepInterval : walkStepInterval;

            if (stepTimer >= interval)
            {
                stepTimer = 0f;
                if (AudioManager.Instance != null)
                {
                    AudioManager.Instance.PlayFootstep();
                }
            }
        }

        public void ResetToSpawn(Vector3 spawnPosition, Quaternion spawnRotation)
        {
            controller.enabled = false;
            transform.position = spawnPosition;
            transform.rotation = spawnRotation;
            verticalVelocity = 0f;
            currentSpeed = 0f;
            MoveMagnitude = 0f;
            canMove = true;
            controller.enabled = true;
        }

        public void SetCameraTransform(Transform camTransform)
        {
            mainCameraTransform = camTransform;
        }

        private void OnDrawGizmosSelected()
        {
            Color transparentGreen = new Color(0.0f, 1.0f, 0.0f, 0.35f);
            Color transparentRed = new Color(1.0f, 0.0f, 0.0f, 0.35f);
            Gizmos.color = isGrounded ? transparentGreen : transparentRed;
            Vector3 spherePosition = new Vector3(transform.position.x, transform.position.y - groundedOffset, transform.position.z);
            Gizmos.DrawSphere(spherePosition, groundedRadius);
        }
    }
}
