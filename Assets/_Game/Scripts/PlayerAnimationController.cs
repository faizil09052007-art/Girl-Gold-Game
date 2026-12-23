using UnityEngine;

namespace CityAdventure
{
    public class PlayerAnimationController : MonoBehaviour
    {
        [Header("Components")]
        [SerializeField] private PlayerController playerController;
        [SerializeField] private Animator animator;

        [Header("Procedural Rig Bones (Optional / Fallback)")]
        [SerializeField] private Transform rootPelvis;
        [SerializeField] private Transform spine;
        [SerializeField] private Transform chest;
        [SerializeField] private Transform head;
        [SerializeField] private Transform leftUpperArm;
        [SerializeField] private Transform rightUpperArm;
        [SerializeField] private Transform leftLowerArm;
        [SerializeField] private Transform rightLowerArm;
        [SerializeField] private Transform leftUpperLeg;
        [SerializeField] private Transform rightUpperLeg;
        [SerializeField] private Transform leftLowerLeg;
        [SerializeField] private Transform rightLowerLeg;

        [Header("Breathing Settings")]
        [SerializeField] private float breatheFrequency = 2.2f;
        [SerializeField] private float breatheChestScale = 0.04f;
        [SerializeField] private float breatheBobAmount = 0.02f;

        [Header("Locomotion Angles")]
        [SerializeField] private float walkLegAngle = 32f;
        [SerializeField] private float runLegAngle = 55f;
        [SerializeField] private float walkArmAngle = 28f;
        [SerializeField] private float runArmAngle = 52f;

        private float strideCycle;
        private Vector3 initialChestScale = Vector3.one;
        private Vector3 initialPelvisLocalPos = Vector3.zero;
        private Quaternion initSpineRot;
        private Quaternion initChestRot;
        private Quaternion initHeadRot;
        private Quaternion initLeftArmRot;
        private Quaternion initRightArmRot;
        private Quaternion initLeftLegRot;
        private Quaternion initRightLegRot;

        private bool isDead;
        private bool isVictorious;
        private float deathTimer;
        private float victoryTimer;

        // Animator Parameter Hashes
        private static readonly int SpeedHash = Animator.StringToHash("Speed");
        private static readonly int IsGroundedHash = Animator.StringToHash("IsGrounded");
        private static readonly int IsRunningHash = Animator.StringToHash("IsRunning");
        private static readonly int JumpTriggerHash = Animator.StringToHash("Jump");
        private static readonly int DieTriggerHash = Animator.StringToHash("Die");
        private static readonly int WinTriggerHash = Animator.StringToHash("Win");

        private void Awake()
        {
            if (playerController == null)
            {
                playerController = GetComponentInParent<PlayerController>();
            }
            if (animator == null)
            {
                animator = GetComponent<Animator>();
            }

            CacheInitialBoneTransforms();
        }

        private void CacheInitialBoneTransforms()
        {
            if (chest != null) initialChestScale = chest.localScale;
            if (rootPelvis != null) initialPelvisLocalPos = rootPelvis.localPosition;
            if (spine != null) initSpineRot = spine.localRotation;
            if (chest != null) initChestRot = chest.localRotation;
            if (head != null) initHeadRot = head.localRotation;
            if (leftUpperArm != null) initLeftArmRot = leftUpperArm.localRotation;
            if (rightUpperArm != null) initRightArmRot = rightUpperArm.localRotation;
            if (leftUpperLeg != null) initLeftLegRot = leftUpperLeg.localRotation;
            if (rightUpperLeg != null) initRightLegRot = rightUpperLeg.localRotation;
        }

        private void Update()
        {
            UpdateAnimatorParameters();
        }

        private void LateUpdate()
        {
            AnimateProceduralBones();
        }

        private void UpdateAnimatorParameters()
        {
            if (animator == null || !animator.isActiveAndEnabled || animator.runtimeAnimatorController == null) return;

            if (playerController != null)
            {
                animator.SetFloat(SpeedHash, playerController.CurrentSpeed);
                animator.SetBool(IsGroundedHash, playerController.IsGrounded);
                animator.SetBool(IsRunningHash, playerController.IsRunning);
            }
        }

        private void AnimateProceduralBones()
        {
            // If dying or won, handle special animations
            if (isDead)
            {
                AnimateDeath();
                return;
            }

            if (isVictorious)
            {
                AnimateVictory();
                return;
            }

            bool grounded = playerController != null ? playerController.IsGrounded : true;
            float speed = playerController != null ? playerController.CurrentSpeed : 0f;
            bool running = playerController != null ? playerController.IsRunning : false;
            float moveMag = playerController != null ? playerController.MoveMagnitude : 0f;

            // 1. Idle Breathing (Always active, visible expansion and bob)
            float breatheSine = Mathf.Sin(Time.time * breatheFrequency);
            if (chest != null)
            {
                chest.localScale = initialChestScale * (1f + breatheSine * breatheChestScale);
            }

            if (!grounded)
            {
                // In Air / Jump Pose
                AnimateJumpAir();
            }
            else if (moveMag > 0.05f && speed > 0.1f)
            {
                // Walk or Run Cycle
                AnimateLocomotion(speed, running);
            }
            else
            {
                // Pure Idle Pose with breathing & subtle idle swaying
                AnimateIdle(breatheSine);
            }
        }

        private void AnimateIdle(float breatheSine)
        {
            float idleBob = breatheSine * breatheBobAmount;
            if (rootPelvis != null)
            {
                rootPelvis.localPosition = initialPelvisLocalPos + new Vector3(0f, idleBob, 0f);
            }

            if (spine != null)
            {
                spine.localRotation = initSpineRot * Quaternion.Euler(breatheSine * 1.5f, 0f, 0f);
            }

            if (head != null)
            {
                float headSway = Mathf.Sin(Time.time * 1.1f) * 2f;
                head.localRotation = initHeadRot * Quaternion.Euler(-breatheSine * 1.5f, headSway, 0f);
            }

            if (leftUpperArm != null)
            {
                leftUpperArm.localRotation = initLeftArmRot * Quaternion.Euler(0f, 0f, 12f + breatheSine * 3f);
            }
            if (rightUpperArm != null)
            {
                rightUpperArm.localRotation = initRightArmRot * Quaternion.Euler(0f, 0f, -12f - breatheSine * 3f);
            }

            if (leftUpperLeg != null) leftUpperLeg.localRotation = Quaternion.Slerp(leftUpperLeg.localRotation, initLeftLegRot, Time.deltaTime * 10f);
            if (rightUpperLeg != null) rightUpperLeg.localRotation = Quaternion.Slerp(rightUpperLeg.localRotation, initRightLegRot, Time.deltaTime * 10f);
        }

        private void AnimateLocomotion(float speed, bool running)
        {
            float stepFreq = running ? 13f : 8f;
            strideCycle += Time.deltaTime * stepFreq;

            float legAngleMax = running ? runLegAngle : walkLegAngle;
            float armAngleMax = running ? runArmAngle : walkArmAngle;

            float legSwing = Mathf.Sin(strideCycle) * legAngleMax;
            float pelvisBob = Mathf.Abs(Mathf.Sin(strideCycle)) * (running ? 0.08f : 0.04f);

            if (rootPelvis != null)
            {
                rootPelvis.localPosition = initialPelvisLocalPos + new Vector3(0f, -pelvisBob, 0f);
            }

            // Forward sprint lean
            float forwardLean = running ? 10f : 4f;
            if (spine != null)
            {
                spine.localRotation = initSpineRot * Quaternion.Euler(forwardLean, Mathf.Sin(strideCycle) * 3f, 0f);
            }

            // Legs swing opposite to each other
            if (leftUpperLeg != null)
            {
                leftUpperLeg.localRotation = initLeftLegRot * Quaternion.Euler(legSwing, 0f, 0f);
            }
            if (rightUpperLeg != null)
            {
                rightUpperLeg.localRotation = initRightLegRot * Quaternion.Euler(-legSwing, 0f, 0f);
            }

            // Knee bend on back swing
            if (leftLowerLeg != null)
            {
                float kneeBend = Mathf.Clamp(-legSwing * 0.8f, 0f, 50f);
                leftLowerLeg.localRotation = Quaternion.Euler(kneeBend, 0f, 0f);
            }
            if (rightLowerLeg != null)
            {
                float kneeBend = Mathf.Clamp(legSwing * 0.8f, 0f, 50f);
                rightLowerLeg.localRotation = Quaternion.Euler(kneeBend, 0f, 0f);
            }

            // Arms swing opposite to legs
            if (leftUpperArm != null)
            {
                float armSwing = -Mathf.Sin(strideCycle) * armArmCompensation(armAngleMax, running);
                leftUpperArm.localRotation = initLeftArmRot * Quaternion.Euler(armSwing, 0f, 12f);
            }
            if (rightUpperArm != null)
            {
                float armSwing = Mathf.Sin(strideCycle) * armArmCompensation(armAngleMax, running);
                rightUpperArm.localRotation = initRightArmRot * Quaternion.Euler(armSwing, 0f, -12f);
            }

            // Forearm pump
            if (leftLowerArm != null)
            {
                leftLowerArm.localRotation = Quaternion.Euler(running ? 50f : 20f, 0f, 0f);
            }
            if (rightLowerArm != null)
            {
                rightLowerArm.localRotation = Quaternion.Euler(running ? 50f : 20f, 0f, 0f);
            }
        }

        private float armArmCompensation(float maxAngle, bool running)
        {
            return running ? maxAngle * 1.1f : maxAngle;
        }

        private void AnimateJumpAir()
        {
            if (rootPelvis != null)
            {
                rootPelvis.localPosition = Vector3.Lerp(rootPelvis.localPosition, initialPelvisLocalPos + new Vector3(0f, 0.06f, 0f), Time.deltaTime * 8f);
            }

            // Tucked legs
            if (leftUpperLeg != null)
            {
                leftUpperLeg.localRotation = Quaternion.Slerp(leftUpperLeg.localRotation, initLeftLegRot * Quaternion.Euler(-25f, 0f, 5f), Time.deltaTime * 8f);
            }
            if (rightUpperLeg != null)
            {
                rightUpperLeg.localRotation = Quaternion.Slerp(rightUpperLeg.localRotation, initRightLegRot * Quaternion.Euler(-35f, 0f, -5f), Time.deltaTime * 8f);
            }
            if (leftLowerLeg != null)
            {
                leftLowerLeg.localRotation = Quaternion.Slerp(leftLowerLeg.localRotation, Quaternion.Euler(40f, 0f, 0f), Time.deltaTime * 8f);
            }
            if (rightLowerLeg != null)
            {
                rightLowerLeg.localRotation = Quaternion.Slerp(rightLowerLeg.localRotation, Quaternion.Euler(50f, 0f, 0f), Time.deltaTime * 8f);
            }

            // Arms raised for balance
            if (leftUpperArm != null)
            {
                leftUpperArm.localRotation = Quaternion.Slerp(leftUpperArm.localRotation, initLeftArmRot * Quaternion.Euler(-40f, 0f, 35f), Time.deltaTime * 8f);
            }
            if (rightUpperArm != null)
            {
                rightUpperArm.localRotation = Quaternion.Slerp(rightUpperArm.localRotation, initRightArmRot * Quaternion.Euler(-40f, 0f, -35f), Time.deltaTime * 8f);
            }
        }

        private void AnimateDeath()
        {
            deathTimer += Time.deltaTime;
            float t = Mathf.Clamp01(deathTimer / 0.8f);

            // Collapse backwards to floor
            if (rootPelvis != null)
            {
                Vector3 fallenPos = initialPelvisLocalPos + new Vector3(0f, -0.65f, -0.4f);
                rootPelvis.localPosition = Vector3.Lerp(initialPelvisLocalPos, fallenPos, t);
            }

            if (spine != null)
            {
                spine.localRotation = Quaternion.Slerp(initSpineRot, initSpineRot * Quaternion.Euler(-75f, 15f, 0f), t);
            }

            if (head != null)
            {
                head.localRotation = Quaternion.Slerp(initHeadRot, initHeadRot * Quaternion.Euler(-30f, 30f, 0f), t);
            }

            if (leftUpperArm != null)
            {
                leftUpperArm.localRotation = Quaternion.Slerp(leftUpperArm.localRotation, initLeftArmRot * Quaternion.Euler(-20f, 0f, 65f), t);
            }
            if (rightUpperArm != null)
            {
                rightUpperArm.localRotation = Quaternion.Slerp(rightUpperArm.localRotation, initRightArmRot * Quaternion.Euler(-15f, 0f, -70f), t);
            }

            if (leftUpperLeg != null)
            {
                leftUpperLeg.localRotation = Quaternion.Slerp(leftUpperLeg.localRotation, initLeftLegRot * Quaternion.Euler(15f, 20f, 0f), t);
            }
            if (rightUpperLeg != null)
            {
                rightUpperLeg.localRotation = Quaternion.Slerp(rightUpperLeg.localRotation, initRightLegRot * Quaternion.Euler(-25f, -20f, 0f), t);
            }
        }

        private void AnimateVictory()
        {
            victoryTimer += Time.deltaTime;
            float cheerWave = Mathf.Sin(victoryTimer * 7f) * 15f;
            float victoryBounce = Mathf.Abs(Mathf.Sin(victoryTimer * 5f)) * 0.1f;

            if (rootPelvis != null)
            {
                rootPelvis.localPosition = initialPelvisLocalPos + new Vector3(0f, victoryBounce, 0f);
            }

            // Both arms raised high cheering
            if (leftUpperArm != null)
            {
                leftUpperArm.localRotation = initLeftArmRot * Quaternion.Euler(-145f + cheerWave, 0f, 25f);
            }
            if (rightUpperArm != null)
            {
                rightUpperArm.localRotation = initRightArmRot * Quaternion.Euler(-145f - cheerWave, 0f, -25f);
            }

            if (head != null)
            {
                head.localRotation = initHeadRot * Quaternion.Euler(-20f, Mathf.Sin(victoryTimer * 3f) * 10f, 0f);
            }
        }

        public void TriggerJump()
        {
            if (animator != null && animator.isActiveAndEnabled && animator.runtimeAnimatorController != null)
            {
                animator.SetTrigger(JumpTriggerHash);
            }
        }

        public void TriggerDeath()
        {
            isDead = true;
            isVictorious = false;
            deathTimer = 0f;

            if (animator != null && animator.isActiveAndEnabled && animator.runtimeAnimatorController != null)
            {
                animator.SetTrigger(DieTriggerHash);
            }
        }

        public void TriggerVictory()
        {
            isVictorious = true;
            isDead = false;
            victoryTimer = 0f;

            if (animator != null && animator.isActiveAndEnabled && animator.runtimeAnimatorController != null)
            {
                animator.SetTrigger(WinTriggerHash);
            }
        }

        public void ResetAnimation()
        {
            isDead = false;
            isVictorious = false;
            deathTimer = 0f;
            victoryTimer = 0f;
            strideCycle = 0f;

            if (rootPelvis != null) rootPelvis.localPosition = initialPelvisLocalPos;
            if (spine != null) spine.localRotation = initSpineRot;
            if (chest != null)
            {
                chest.localScale = initialChestScale;
                chest.localRotation = initChestRot;
            }
            if (head != null) head.localRotation = initHeadRot;
            if (leftUpperArm != null) leftUpperArm.localRotation = initLeftArmRot;
            if (rightUpperArm != null) rightUpperArm.localRotation = initRightArmRot;
            if (leftUpperLeg != null) leftUpperLeg.localRotation = initLeftLegRot;
            if (rightUpperLeg != null) rightUpperLeg.localRotation = initRightLegRot;
            if (leftLowerLeg != null) leftLowerLeg.localRotation = Quaternion.identity;
            if (rightLowerLeg != null) rightLowerLeg.localRotation = Quaternion.identity;
            if (leftLowerArm != null) leftLowerArm.localRotation = Quaternion.identity;
            if (rightLowerArm != null) rightLowerArm.localRotation = Quaternion.identity;
        }

        public void AssignBones(
            Transform pelvis, Transform sp, Transform ch, Transform hd,
            Transform lua, Transform rua, Transform lla, Transform rla,
            Transform lul, Transform rul, Transform lll, Transform rll)
        {
            rootPelvis = pelvis;
            spine = sp;
            chest = ch;
            head = hd;
            leftUpperArm = lua;
            rightUpperArm = rua;
            leftLowerArm = lla;
            rightLowerArm = rla;
            leftUpperLeg = lul;
            rightUpperLeg = rul;
            leftLowerLeg = lll;
            rightLowerLeg = rll;

            CacheInitialBoneTransforms();
        }
    }
}
