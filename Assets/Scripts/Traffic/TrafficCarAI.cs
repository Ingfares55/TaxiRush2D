using UnityEngine;

namespace TaxiRush2D
{
    /// <summary>
    /// Owner: Ahmed Romdhane
    /// Waypoint-following AI for civilian cars and trucks across Levels 1-3.
    /// </summary>
    public class TrafficCarAI : MonoBehaviour
    {
        [SerializeField] private Transform[] waypoints;
        [SerializeField] private float moveSpeed = 4f;
        [SerializeField] private float turnSpeed = 5f;
        [SerializeField] private float waypointReachDistance = 0.35f;

        private int currentIndex;

        private void Update()
        {
            if (waypoints == null || waypoints.Length == 0) return;

            // TODO (Ahmed Romdhane): Move smoothly toward waypoints[currentIndex],
            // rotate to face travel direction, and loop to next waypoint on arrival.
            // Bonus: add front raycast obstacle check so traffic slows/stops cleanly.
        }
    }
}
