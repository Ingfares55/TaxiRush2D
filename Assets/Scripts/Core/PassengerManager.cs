
using UnityEngine;

namespace TaxiRush2D
{
    [RequireComponent(typeof(CircleCollider2D))]
    public class PassengerManager : MonoBehaviour
    {
        [Header("Spawn & Drop-Off Points")]
        [SerializeField] private Transform[] pickupPoints;
        [SerializeField] private Transform[] dropOffPoints;
        [SerializeField] private int baseFareReward = 75;

        [Header("Delivery Settings")]
        [SerializeField] private float deliveryTimeLimit = 25f;

        public Transform ActiveTarget { get; private set; }
        public bool HasPassenger { get; private set; }

        private CircleCollider2D triggerZone;
        private float deliveryStartTime;
        private bool wasFastDelivery;
        private int lastPickupIndex = -1;
        private int lastDropOffIndex = -1;

        private void Awake()
        {
            triggerZone = GetComponent<CircleCollider2D>();
            triggerZone.isTrigger = true;
            triggerZone.radius = 1.5f;
        }

        private void Start()
        {
            SpawnNextPassenger();
        }

        private void Update()
        {
            if (ActiveTarget != null)
            {
                transform.position = ActiveTarget.position;
            }
        }

        public void SpawnNextPassenger()
        {
            HasPassenger = false;

            if (pickupPoints == null || pickupPoints.Length == 0)
            {
                ActiveTarget = null;
                Debug.LogError("No pickup points assigned!");
                return;
            }

            int index = Random.Range(0, pickupPoints.Length);

            if (pickupPoints.Length > 1)
            {
                while (index == lastPickupIndex)
                    index = Random.Range(0, pickupPoints.Length);
            }

            lastPickupIndex = index;
            ActiveTarget = pickupPoints[index];
        }

        public void OnPassengerPickedUp()
        {
            if (HasPassenger) return;

            if (dropOffPoints == null || dropOffPoints.Length == 0)
            {
                Debug.LogError("No drop-off points assigned!");
                return;
            }

            HasPassenger = true;
            deliveryStartTime = Time.time;

            int index = Random.Range(0, dropOffPoints.Length);

            if (dropOffPoints.Length > 1)
            {
                while (index == lastDropOffIndex)
                    index = Random.Range(0, dropOffPoints.Length);
            }

            lastDropOffIndex = index;
            ActiveTarget = dropOffPoints[index];

            AudioManager.Instance?.PlayPickup();

            Debug.Log("Passenger picked up! Deliver to the cyan target.");
        }

        public void OnPassengerDroppedOff(bool fastDelivery)
        {
            if (!HasPassenger) return;

            HasPassenger = false;
            wasFastDelivery = fastDelivery;

            if (GameManager.Instance != null)
            {
                GameManager.Instance.AddFare(
                    baseFareReward,
                    wasFastDelivery
                );
            }

            AudioManager.Instance?.PlayCash();

            Debug.Log("Passenger delivered! Fare awarded.");

            SpawnNextPassenger();
        }

        private void OnTriggerEnter2D(Collider2D other)
        {
            if (!other.CompareTag("Player"))
                return;

            if (!HasPassenger)
            {
                OnPassengerPickedUp();
            }
            else
            {
                bool fast = Time.time - deliveryStartTime <= deliveryTimeLimit;
                OnPassengerDroppedOff(fast);
            }
        }
    }
}
