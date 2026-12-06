using UnityEngine;

namespace TaxiRush2D
{
    /// <summary>
    /// Owner: Ahmed Romdhane
    /// Level 3 Patrol/Police car AI: patrols waypoints until alerted, then chases the player taxi.
    /// </summary>
    public class PatrolCarAI : MonoBehaviour
    {
        [SerializeField] private Transform playerTarget;
        [SerializeField] private float patrolSpeed = 4.5f;
        [SerializeField] private float chaseSpeed = 6.5f;
        [SerializeField] private float detectionRadius = 7f;
        [SerializeField] private float contactDamage = 20f;

        public bool IsChasing { get; private set; }

        private void Update()
        {
            if (playerTarget == null) return;

            // TODO (Ahmed Romdhane): Switch between Patrol and Chase states based on
            // distance / crash alert, play patrol siren SFX, and pursue playerTarget.
        }

        public void AlertPatrol()
        {
            IsChasing = true;
        }
    }
}
