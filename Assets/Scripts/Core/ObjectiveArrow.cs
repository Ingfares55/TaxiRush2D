using UnityEngine;

namespace TaxiRush2D
{
    /// <summary>
    /// Owner: Fares Maalej
    /// Rotates a 2D arrow around the taxi (or HUD) to point toward the active pickup/drop-off target.
    /// </summary>
    public class ObjectiveArrow : MonoBehaviour
    {
        [SerializeField] private PassengerManager passengerManager;
        [SerializeField] private Transform playerTransform;

        private void Update()
        {
            if (passengerManager == null || playerTransform == null || passengerManager.ActiveTarget == null)
                return;

            // TODO (Fares Maalej): Smoothly rotate arrow to point from playerTransform to ActiveTarget.
            Vector2 direction = passengerManager.ActiveTarget.position - playerTransform.position;
            float angle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg - 90f;
            transform.rotation = Quaternion.Euler(0f, 0f, angle);
        }
    }
}
