using System;
using UnityEngine;

namespace TaxiRush2D
{
    /// <summary>
    /// Owner: Fares Maalej
    /// Manages level countdown timer, fare/score, Speed Combo Tips, and Win/Lose conditions.
    /// </summary>
    public class GameManager : MonoBehaviour
    {
        public static GameManager Instance { get; private set; }

        [Header("Level Rules")]
        [SerializeField] private int levelNumber = 2;
        [SerializeField] private float levelDurationSeconds = 90f;
        [SerializeField] private int targetFareQuota = 300;

        public int LevelNumber => levelNumber;

        public float TimeRemaining { get; private set; }
        public int CurrentFare { get; private set; }
        public int ComboMultiplier { get; private set; } = 1;
        public bool IsGameActive { get; private set; } = true;

        public event Action<float> OnTimerUpdated;
        public event Action<int, int> OnFareUpdated;
        public event Action<int> OnComboUpdated;
        public event Action OnLevelWon;
        public event Action<string> OnLevelLost;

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
            TimeRemaining = levelDurationSeconds;
            CurrentFare = 0;
            ComboMultiplier = 1;
            IsGameActive = true;

            OnTimerUpdated?.Invoke(TimeRemaining);
            OnFareUpdated?.Invoke(CurrentFare, targetFareQuota);
            OnComboUpdated?.Invoke(ComboMultiplier);
        }

        private void Update()
        {
            if (!IsGameActive) return;

            // TODO (Fares Maalej): Countdown timer, handle Time Up lose/win check,
            // and add combo decay or bonus time on fast deliveries.
            TimeRemaining -= Time.deltaTime;
            OnTimerUpdated?.Invoke(TimeRemaining);

            if (TimeRemaining <= 0f)
            {
                TimeRemaining = 0f;
                if (CurrentFare >= targetFareQuota)
                    TriggerWin();
                else
                    TriggerLose("Time's up! You didn't reach the fare quota.");
            }
        }

        public void AddFare(int baseAmount, bool fastDeliveryBonus = false)
        {
            if (!IsGameActive) return;

            // TODO (Fares Maalej): Implement Speed Combo Tip multiplier logic.
            ComboMultiplier = fastDeliveryBonus ? Mathf.Min(ComboMultiplier + 1, 5) : 1;
            CurrentFare += baseAmount * ComboMultiplier;

            OnComboUpdated?.Invoke(ComboMultiplier);
            OnFareUpdated?.Invoke(CurrentFare, targetFareQuota);

            if (CurrentFare >= targetFareQuota)
            {
                TriggerWin();
            }
        }

        public void TriggerWin()
        {
            if (!IsGameActive) return;
            IsGameActive = false;
            OnLevelWon?.Invoke();
        }

        public void TriggerLose(string reason)
        {
            if (!IsGameActive) return;
            IsGameActive = false;
            OnLevelLost?.Invoke(reason);
        }
    }
}
