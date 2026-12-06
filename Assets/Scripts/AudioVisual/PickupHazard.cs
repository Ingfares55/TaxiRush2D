using UnityEngine;

namespace TaxiRush2D
{
    public enum PickupHazardType
    {
        RepairWrench,
        NitroRefill,
        RoadblockHazard
    }

    /// <summary>
    /// Owner: Fares Sellami
    /// Handles collectible pickups (Repair Wrench, Nitro Refill) and static hazards (Roadblocks/Cones).
    /// </summary>
    public class PickupHazard : MonoBehaviour
    {
        [SerializeField] private PickupHazardType itemType = PickupHazardType.RepairWrench;
        [SerializeField] private float amount = 25f;
        [SerializeField] private bool destroyOnTrigger = true;

        private void OnTriggerEnter2D(Collider2D other)
        {
            if (!other.CompareTag("Player")) return;

            // TODO (Fares Sellami): Apply Heal / AddNitro / TakeDamage based on itemType,
            // spawn particle/visual feedback, and play SFX via AudioManager.
            switch (itemType)
            {
                case PickupHazardType.RepairWrench:
                    other.GetComponent<CarHealth>()?.Heal(amount);
                    break;
                case PickupHazardType.NitroRefill:
                    other.GetComponent<TaxiController>()?.AddNitro(amount);
                    break;
                case PickupHazardType.RoadblockHazard:
                    other.GetComponent<CarHealth>()?.TakeDamage(amount);
                    break;
            }

            if (destroyOnTrigger)
            {
                Destroy(gameObject);
            }
        }
    }
}
