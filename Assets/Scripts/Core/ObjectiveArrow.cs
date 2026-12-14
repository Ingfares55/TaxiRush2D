
using UnityEngine;

namespace TaxiRush2D
{
    [RequireComponent(typeof(SpriteRenderer))]
    public class ObjectiveArrow : MonoBehaviour
    {
        [SerializeField] private PassengerManager passengerManager;
        [SerializeField] private Transform playerTransform;
        [SerializeField] private float rotationSpeed = 360f;
        [SerializeField] private float heightAbovePlayer = 1.2f;

        private SpriteRenderer arrowRenderer;

        private void Awake()
        {
            arrowRenderer = GetComponent<SpriteRenderer>();
            arrowRenderer.sprite = CreateArrowSprite();
            arrowRenderer.sortingOrder = 10;
            transform.localScale = Vector3.one * 0.7f;
        }

        private void Update()
        {
            if (passengerManager == null ||
                playerTransform == null ||
                passengerManager.ActiveTarget == null)
                return;

            // Follow the taxi.
            transform.position = playerTransform.position +
                Vector3.up * heightAbovePlayer;

            // Point toward the active destination.
            Vector2 direction =
                passengerManager.ActiveTarget.position -
                playerTransform.position;

            float angle =
                Mathf.Atan2(direction.y, direction.x) *
                Mathf.Rad2Deg - 90f;

            Quaternion targetRotation =
                Quaternion.Euler(0f, 0f, angle);

            transform.rotation = Quaternion.RotateTowards(
                transform.rotation,
                targetRotation,
                rotationSpeed * Time.deltaTime
            );

            // Green for pickup, cyan for drop-off.
            arrowRenderer.color = passengerManager.HasPassenger
                ? Color.cyan
                : Color.green;
        }

        private Sprite CreateArrowSprite()
        {
            Texture2D texture = new Texture2D(64, 64);
            texture.filterMode = FilterMode.Point;

            Color[] pixels = new Color[64 * 64];

            for (int i = 0; i < pixels.Length; i++)
                pixels[i] = Color.clear;

            for (int y = 5; y < 60; y++)
            {
                for (int x = 0; x < 64; x++)
                {
                    bool head = y >= 30 &&
                        Mathf.Abs(x - 32) <= (60 - y);

                    bool stem = y < 35 &&
                        x >= 25 && x <= 39;

                    if (head || stem)
                        pixels[y * 64 + x] = Color.white;
                }
            }

            texture.SetPixels(pixels);
            texture.Apply();

            return Sprite.Create(
                texture,
                new Rect(0, 0, 64, 64),
                new Vector2(0.5f, 0.5f),
                64
            );
        }
    }
}
