using UnityEngine;

namespace TaxiRush2D
{
    /// <summary>
    /// Owner: Fares Maalej
    /// Spawns passengers, handles pickup & drop-off trigger zones, and updates ObjectiveArrow.
    /// </summary>
    public class PassengerManager : MonoBehaviour
    {
        [Header("Spawn & Drop-Off Points")]
        [SerializeField] private Transform[] pickupPoints;
        [SerializeField] private Transform[] dropOffPoints;
        [SerializeField] private int baseFareReward = 75;

        public Transform ActiveTarget { get; private set; }
        public bool HasPassenger { get; private set; }

        private void Start()
        {
            // TODO (Fares Maalej): Spawn initial passenger at a random pickup point.
            SpawnNextPassenger();
        }

        public void SpawnNextPassenger()
        {
            HasPassenger = false;
            if (pickupPoints == null || pickupPoints.Length == 0) return;

            ActiveTarget = pickupPoints[Random.Range(0, pickupPoints.Length)];
            // TODO (Fares Maalej): Instantiate/activate passenger visual & pickup zone marker.
        }

        public void OnPassengerPickedUp()
        {
            HasPassenger = true;
            if (dropOffPoints == null || dropOffPoints.Length == 0) return;

            ActiveTarget = dropOffPoints[Random.Range(0, dropOffPoints.Length)];
            // TODO (Fares Maalej): Activate drop-off zone marker & trigger AudioManager pickup SFX.
        }

        public void OnPassengerDroppedOff(bool wasFastDelivery)
        {
            HasPassenger = false;
            if (GameManager.Instance != null)
            {
                GameManager.Instance.AddFare(baseFareReward, wasFastDelivery);
            }
            // TODO (Fares Maalej): Trigger cash SFX & floating +$ feedback, then spawn next passenger.
            SpawnNextPassenger();
        }
    }
}
