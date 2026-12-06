using System;
using UnityEngine;

namespace TaxiRush2D
{
    /// <summary>
    /// Owner: Yasmine Ben Daoud
    /// Tracks taxi durability/HP, applies crash damage, handles repair pickups, and triggers Game Over at 0 HP.
    /// </summary>
    public class CarHealth : MonoBehaviour
    {
        [SerializeField] private float maxHealth = 100f;
        [SerializeField] private float minCrashSpeed = 2.5f;

        public float CurrentHealth { get; private set; }
        public float HealthNormalized => maxHealth > 0f ? CurrentHealth / maxHealth : 0f;

        public event Action<float> OnHealthChanged;
        public event Action OnCarDestroyed;

        private void Awake()
        {
            CurrentHealth = maxHealth;
        }

        private void Start()
        {
            OnHealthChanged?.Invoke(HealthNormalized);
        }

        public void TakeDamage(float amount)
        {
            if (CurrentHealth <= 0f) return;

            CurrentHealth = Mathf.Max(0f, CurrentHealth - amount);
            OnHealthChanged?.Invoke(HealthNormalized);

            // TODO (Yasmine Ben Daoud): Trigger crash SFX/flash via AudioManager & visual feedback.
            if (CurrentHealth <= 0f)
            {
                OnCarDestroyed?.Invoke();
                if (GameManager.Instance != null)
                {
                    GameManager.Instance.TriggerLose("Your taxi broke down!");
                }
            }
        }

        public void Heal(float amount)
        {
            CurrentHealth = Mathf.Min(maxHealth, CurrentHealth + amount);
            OnHealthChanged?.Invoke(HealthNormalized);
        }

        private void OnCollisionEnter2D(Collision2D collision)
        {
            // TODO (Yasmine Ben Daoud): Calculate impact damage from collision.relativeVelocity.magnitude >= minCrashSpeed.
        }
    }
}
