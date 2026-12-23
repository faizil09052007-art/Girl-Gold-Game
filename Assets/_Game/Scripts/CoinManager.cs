using System;
using System.Collections.Generic;
using UnityEngine;

namespace CityAdventure
{
    public class CoinManager : MonoBehaviour
    {
        public static CoinManager Instance { get; private set; }

        [Header("Coin Goal")]
        [SerializeField] private int targetCoins = 25;
        [SerializeField] private int collectedCoins = 0;

        public event Action<int, int> OnCoinsUpdated;

        private readonly List<Coin> allCoins = new List<Coin>();

        public int CollectedCoins => collectedCoins;
        public int TargetCoins => targetCoins;

        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }
            Instance = this;
        }

        private void Start()
        {
            // Initial notification
            OnCoinsUpdated?.Invoke(collectedCoins, targetCoins);
        }

        public void RegisterCoin(Coin coin)
        {
            if (coin != null && !allCoins.Contains(coin))
            {
                allCoins.Add(coin);
            }
        }

        public void OnCoinCollected(Coin coin)
        {
            collectedCoins++;
            OnCoinsUpdated?.Invoke(collectedCoins, targetCoins);

            if (collectedCoins >= targetCoins)
            {
                if (GameManager.Instance != null && GameManager.Instance.State == GameState.Playing)
                {
                    GameManager.Instance.TriggerVictory();
                }
            }
        }

        public void ResetAllCoins()
        {
            collectedCoins = 0;
            for (int i = 0; i < allCoins.Count; i++)
            {
                if (allCoins[i] != null)
                {
                    allCoins[i].ResetCoin();
                }
            }
            OnCoinsUpdated?.Invoke(collectedCoins, targetCoins);
        }

        public void SetTargetCoins(int target)
        {
            targetCoins = target;
            OnCoinsUpdated?.Invoke(collectedCoins, targetCoins);
        }
    }
}
