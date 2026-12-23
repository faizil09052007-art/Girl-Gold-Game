using UnityEngine;
using UnityEngine.AI;

namespace CityAdventure
{
    [RequireComponent(typeof(NavMeshAgent))]
    public class EnemyAI : MonoBehaviour
    {
        [Header("Target & Detection")]
        [SerializeField] private Transform playerTarget;
        [SerializeField] private float detectionRange = 45f;
        [SerializeField] private float chaseSpeed = 6.2f;
        [SerializeField] private float patrolSpeed = 3.5f;
        [SerializeField] private float killDistance = 1.35f;

        [Header("Animation Bones (Procedural Chaser)")]
        [SerializeField] private Transform leftLeg;
        [SerializeField] private Transform rightLeg;
        [SerializeField] private Transform leftArm;
        [SerializeField] private Transform rightArm;
        [SerializeField] private Transform torso;

        private NavMeshAgent agent;
        private Vector3 spawnPosition;
        private Quaternion spawnRotation;
        private bool isChasing;
        private bool isStopped;
        private float runCycle;

        public float DistanceToPlayer { get; private set; } = 999f;
        public bool IsChasing => isChasing;

        private void Awake()
        {
            agent = GetComponent<NavMeshAgent>();
            spawnPosition = transform.position;
            spawnRotation = transform.rotation;
        }

        private void Start()
        {
            if (playerTarget == null)
            {
                GameObject player = GameObject.FindWithTag("Player");
                if (player != null)
                {
                    playerTarget = player.transform;
                }
            }

            agent.speed = chaseSpeed;
            agent.acceleration = 16f;
            agent.stoppingDistance = 0.5f;
        }

        private void Update()
        {
            if (isStopped) return;

            if (playerTarget == null)
            {
                GameObject player = GameObject.FindWithTag("Player");
                if (player != null)
                {
                    playerTarget = player.transform;
                }
                return;
            }

            PlayerHealth playerHealth = playerTarget.GetComponent<PlayerHealth>();
            if (playerHealth == null)
            {
                playerHealth = playerTarget.GetComponentInParent<PlayerHealth>();
            }

            if (playerHealth != null && playerHealth.IsDead)
            {
                // Stop pursuing dead player
                StopAI();
                return;
            }

            DistanceToPlayer = Vector3.Distance(transform.position, playerTarget.position);

            if (DistanceToPlayer <= detectionRange)
            {
                isChasing = true;
                agent.speed = chaseSpeed;
                if (agent.isOnNavMesh)
                {
                    agent.SetDestination(playerTarget.position);
                }
            }
            else
            {
                isChasing = false;
                agent.speed = patrolSpeed;
            }

            // Check contact with player for instant death
            if (DistanceToPlayer <= killDistance && playerHealth != null && !playerHealth.IsDead)
            {
                playerHealth.InstantKill(DamageSource.Enemy);
                StopAI();
            }

            AnimateEnemyProcedural();
        }

        private void AnimateEnemyProcedural()
        {
            float currentVelocity = agent.velocity.magnitude;
            if (currentVelocity > 0.1f)
            {
                runCycle += Time.deltaTime * 12f;
                float swing = Mathf.Sin(runCycle) * 45f;

                if (leftLeg != null) leftLeg.localRotation = Quaternion.Euler(swing, 0f, 0f);
                if (rightLeg != null) rightLeg.localRotation = Quaternion.Euler(-swing, 0f, 0f);

                if (leftArm != null) leftArm.localRotation = Quaternion.Euler(-swing * 0.8f, 0f, 20f);
                if (rightArm != null) rightArm.localRotation = Quaternion.Euler(swing * 0.8f, 0f, -20f);

                if (torso != null) torso.localRotation = Quaternion.Euler(15f, Mathf.Sin(runCycle) * 5f, 0f);
            }
            else
            {
                // Idle breathing
                float breathe = Mathf.Sin(Time.time * 2.5f) * 5f;
                if (leftLeg != null) leftLeg.localRotation = Quaternion.identity;
                if (rightLeg != null) rightLeg.localRotation = Quaternion.identity;
                if (leftArm != null) leftArm.localRotation = Quaternion.Euler(breathe, 0f, 15f);
                if (rightArm != null) rightArm.localRotation = Quaternion.Euler(breathe, 0f, -15f);
                if (torso != null) torso.localRotation = Quaternion.Euler(breathe * 0.5f, 0f, 0f);
            }
        }

        public void StopAI()
        {
            isStopped = true;
            if (agent.isOnNavMesh)
            {
                agent.isStopped = true;
                agent.ResetPath();
            }
        }

        public void ResumeAI()
        {
            isStopped = false;
            if (agent.isOnNavMesh)
            {
                agent.isStopped = false;
            }
        }

        public void ResetToSpawn()
        {
            if (agent.isOnNavMesh)
            {
                agent.ResetPath();
            }

            agent.enabled = false;
            transform.position = spawnPosition;
            transform.rotation = spawnRotation;
            agent.enabled = true;

            isStopped = false;
            isChasing = false;
            DistanceToPlayer = 999f;
        }

        public void SetPlayerTarget(Transform target)
        {
            playerTarget = target;
        }

        public void SetBones(Transform lLeg, Transform rLeg, Transform lArm, Transform rArm, Transform trs)
        {
            leftLeg = lLeg;
            rightLeg = rLeg;
            leftArm = lArm;
            rightArm = rArm;
            torso = trs;
        }
    }
}
