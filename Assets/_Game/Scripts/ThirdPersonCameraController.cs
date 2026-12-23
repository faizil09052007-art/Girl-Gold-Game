using UnityEngine;

namespace CityAdventure
{
    public class ThirdPersonCameraController : MonoBehaviour
    {
        [Header("Target & Follow")]
        [SerializeField] private Transform target;
        [SerializeField] private Vector3 pivotOffset = new Vector3(0f, 1.4f, 0f);
        [SerializeField] private float defaultDistance = 3.8f;
        [SerializeField] private float minDistance = 1.0f;
        [SerializeField] private float maxDistance = 6.0f;

        [Header("Rotation & Sensitivity")]
        [SerializeField] private float mouseSensitivityX = 140f;
        [SerializeField] private float mouseSensitivityY = 100f;
        [SerializeField] private float minPitch = -25f;
        [SerializeField] private float maxPitch = 65f;
        [SerializeField] private bool invertY = false;

        [Header("Collision & Smoothing")]
        [SerializeField] private float collisionRadius = 0.25f;
        [SerializeField] private LayerMask collisionLayers = ~0;
        [SerializeField] private float positionSmoothTime = 0.05f;
        [SerializeField] private float rotationSmoothTime = 0.05f;

        private float currentYaw;
        private float currentPitch = 15f;
        private float targetYaw;
        private float targetPitch = 15f;
        private float yawVelocity;
        private float pitchVelocity;
        private Vector3 currentVelocity;
        private float currentDistance;
        private bool controlEnabled = true;

        public bool ControlEnabled
        {
            get => controlEnabled;
            set => controlEnabled = value;
        }

        private void Start()
        {
            currentDistance = defaultDistance;

            if (target != null)
            {
                currentYaw = target.eulerAngles.y;
                targetYaw = currentYaw;
            }
        }

        private void LateUpdate()
        {
            if (target == null) return;

            HandleInput();
            UpdateCameraTransform();
        }

        private void HandleInput()
        {
            if (!controlEnabled || Cursor.lockState != CursorLockMode.Locked) return;

            float mouseX = Input.GetAxis("Mouse X");
            float mouseY = Input.GetAxis("Mouse Y");

            targetYaw += mouseX * mouseSensitivityX * Time.deltaTime;
            float yChange = (invertY ? mouseY : -mouseY) * mouseSensitivityY * Time.deltaTime;
            targetPitch = Mathf.Clamp(targetPitch + yChange, minPitch, maxPitch);
        }

        private void UpdateCameraTransform()
        {
            currentYaw = Mathf.SmoothDampAngle(currentYaw, targetYaw, ref yawVelocity, rotationSmoothTime);
            currentPitch = Mathf.SmoothDampAngle(currentPitch, targetPitch, ref pitchVelocity, rotationSmoothTime);

            Quaternion targetRotation = Quaternion.Euler(currentPitch, currentYaw, 0f);
            Vector3 pivot = target.position + pivotOffset;

            // Compute ideal camera position
            Vector3 desiredDirection = targetRotation * -Vector3.forward;
            float desiredDist = defaultDistance;

            // Sphere cast from pivot to desired camera position to prevent wall clipping
            RaycastHit hit;
            if (Physics.SphereCast(pivot, collisionRadius, desiredDirection, out hit, defaultDistance, collisionLayers, QueryTriggerInteraction.Ignore))
            {
                desiredDist = Mathf.Clamp(hit.distance, minDistance, defaultDistance);
            }

            currentDistance = Mathf.Lerp(currentDistance, desiredDist, Time.deltaTime * 15f);
            Vector3 targetPosition = pivot + desiredDirection * currentDistance;

            transform.position = Vector3.SmoothDamp(transform.position, targetPosition, ref currentVelocity, positionSmoothTime);
            transform.LookAt(pivot + targetRotation * Vector3.forward * 1.5f);
        }

        public void SetTarget(Transform newTarget)
        {
            target = newTarget;
            if (target != null)
            {
                currentYaw = target.eulerAngles.y;
                targetYaw = currentYaw;
            }
        }

        public void SetCursorLock(bool locked)
        {
            Cursor.lockState = locked ? CursorLockMode.Locked : CursorLockMode.None;
            Cursor.visible = !locked;
        }
    }
}
