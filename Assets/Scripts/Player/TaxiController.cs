using System;
using UnityEngine;

namespace TaxiRush2D
{
    /// <summary>
    /// Owner: Yasmine Ben Daoud
    /// Top-down 2D taxi driving controller: acceleration, steering/drift feel, and Nitro Boost.
    /// </summary>
    [RequireComponent(typeof(Rigidbody2D))]
    public class TaxiController : MonoBehaviour
    {
        [Header("Driving Settings")]
        [SerializeField] private float acceleration = 10f;
        [SerializeField] private float maxSpeed = 8f;
        [SerializeField] private float turnSpeed = 200f;
        [SerializeField] private float driftFactor = 0.92f;

        [Header("Nitro Boost")]
        [SerializeField] private float nitroMultiplier = 1.6f;
        [SerializeField] private float maxNitro = 100f;

        private Rigidbody2D rb;
        private float currentNitro;

        public float NitroNormalized => maxNitro > 0f ? currentNitro / maxNitro : 0f;
        public event Action<float> OnNitroChanged;

        private void Awake()
        {
            rb = GetComponent<Rigidbody2D>();
            rb.gravityScale = 0f;
            currentNitro = maxNitro;
        }

        private void Start()
        {
            OnNitroChanged?.Invoke(NitroNormalized);
        }

        private void FixedUpdate()
        {
            // TODO (Yasmine Ben Daoud): Read WASD/Arrow input, apply forward/reverse force,
            // steering rotation, lateral drift damping (rb.linearVelocity), and Shift/Space Nitro Boost.
        }

        public void AddNitro(float amount)
        {
            currentNitro = Mathf.Clamp(currentNitro + amount, 0f, maxNitro);
            OnNitroChanged?.Invoke(NitroNormalized);
        }
    }
}
