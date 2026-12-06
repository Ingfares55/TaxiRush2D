using UnityEngine;

namespace TaxiRush2D
{
    /// <summary>
    /// Owner: Mohamed Ishak Sakkej (SWE2409143)
    /// Smoothly follows the player taxi with a top-down orthographic minimap camera
    /// that outputs to a RenderTexture displayed on the HUD RawImage.
    /// </summary>
    public class MinimapController : MonoBehaviour
    {
        [Header("Target & Camera Settings")]
        [SerializeField] private Transform playerTransform;
        [SerializeField] private float cameraZOffset = -20f;
        [SerializeField] private bool followSmoothly = true;
        [SerializeField] private float followSpeed = 12f;

        private void Start()
        {
            if (playerTransform == null)
            {
                TaxiController taxi = FindFirstObjectByType<TaxiController>();
                if (taxi != null)
                {
                    playerTransform = taxi.transform;
                }
            }
        }

        private void LateUpdate()
        {
            if (playerTransform == null) return;

            Vector3 targetPosition = new Vector3(
                playerTransform.position.x,
                playerTransform.position.y,
                cameraZOffset
            );

            if (followSmoothly)
            {
                transform.position = Vector3.Lerp(transform.position, targetPosition, followSpeed * Time.deltaTime);
            }
            else
            {
                transform.position = targetPosition;
            }
        }
    }
}
