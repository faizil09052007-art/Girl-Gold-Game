using UnityEngine;

namespace CityAdventure
{
    public class Coin : MonoBehaviour
    {
        [Header("Animation Settings")]
        [SerializeField] private float rotationSpeed = 120f;
        [SerializeField] private float bobSpeed = 3.0f;
        [SerializeField] private float bobHeight = 0.18f;

        [Header("Effects")]
        [SerializeField] private ParticleSystem sparkleEffect;

        private Vector3 startPosition;
        private bool isCollected;

        public bool IsCollected => isCollected;

        private void Start()
        {
            startPosition = transform.position;
            if (CoinManager.Instance != null)
            {
                CoinManager.Instance.RegisterCoin(this);
            }
        }

        private void Update()
        {
            if (isCollected) return;

            // Rotation around Y axis
            transform.Rotate(Vector3.up, rotationSpeed * Time.deltaTime, Space.World);

            // Smooth floating sine wave
            float newY = startPosition.y + Mathf.Sin(Time.time * bobSpeed) * bobHeight;
            transform.position = new Vector3(startPosition.x, newY, startPosition.z);
        }

        private void OnTriggerEnter(Collider other)
        {
            if (isCollected) return;

            if (other.CompareTag("Player") || other.GetComponent<PlayerController>() != null || other.GetComponentInParent<PlayerController>() != null)
            {
                Collect();
            }
        }

        public void Collect()
        {
            if (isCollected) return;
            isCollected = true;

            if (AudioManager.Instance != null)
            {
                AudioManager.Instance.PlayCoinPickup();
            }

            if (sparkleEffect != null)
            {
                sparkleEffect.transform.SetParent(null);
                sparkleEffect.Play();
                Destroy(sparkleEffect.gameObject, 2.0f);
            }

            if (CoinManager.Instance != null)
            {
                CoinManager.Instance.OnCoinCollected(this);
            }

            gameObject.SetActive(false);
        }

        public void ResetCoin()
        {
            isCollected = false;
            transform.position = startPosition;
            gameObject.SetActive(true);
        }

        public void SetSparkleEffect(ParticleSystem effect)
        {
            sparkleEffect = effect;
        }
    }
}
