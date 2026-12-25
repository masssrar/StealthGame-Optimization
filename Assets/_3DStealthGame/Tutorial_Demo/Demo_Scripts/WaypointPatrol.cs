using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace StealthGame
{
    public class WaypointPatrol : MonoBehaviour
    {
        public float moveSpeed = 1.0f;
        public Transform[] waypoints;

        private Rigidbody m_RigidBody;
        int m_CurrentWaypointIndex;

        void Start()
        {
            m_RigidBody = GetComponent<Rigidbody>();
        }

        void FixedUpdate()
        {
            if (waypoints == null || waypoints.Length == 0)
                return;

            Transform currentWaypoint = waypoints[m_CurrentWaypointIndex];
            if (currentWaypoint == null)
            {
                m_CurrentWaypointIndex = (m_CurrentWaypointIndex + 1) % waypoints.Length;
                return;
            }

            Vector3 position = m_RigidBody.position;
            Vector3 currentToTarget = currentWaypoint.position - position;
            float distance = currentToTarget.magnitude;

            if (distance < 0.1f)
            {
                m_CurrentWaypointIndex = (m_CurrentWaypointIndex + 1) % waypoints.Length;
            }

            if (distance <= 0.00001f) return;
            Vector3 direction = currentToTarget / distance;
            Quaternion forwardRotation = Quaternion.LookRotation(direction);
            m_RigidBody.MoveRotation(forwardRotation);
            m_RigidBody.MovePosition(position + direction * moveSpeed * Time.deltaTime);
        }

        private void OnDisable()
        {
            m_CurrentWaypointIndex = 0;
        }
    }
}