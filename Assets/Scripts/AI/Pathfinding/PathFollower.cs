using System.Collections.Generic;
using UnityEngine;

public class PathFollower : MonoBehaviour
{
    [SerializeField] private float waypointThreshold = 0.4f;
    [SerializeField] private float repathInterval = 0.25f;
    [SerializeField] private float turnSpeed = 10f;
    [SerializeField] private Color pathColor = Color.cyan;

    private List<Vector3> currentPath = new List<Vector3>();
    private int waypointIndex;
    private float repathTimer;

    public bool HasPath => currentPath != null && waypointIndex < currentPath.Count;

    // request new path on interval
    public void UpdatePath(Vector3 targetPosition)
    {
        repathTimer -= Time.deltaTime;
        if (repathTimer > 0f && HasPath) return;

        repathTimer = repathInterval;
        RequestPathImmediate(targetPosition);
    }

    // calculate path immediately without timer
    public void RequestPathImmediate(Vector3 targetPosition)
    {
        if (AStarPathfinder.Instance == null) return;

        currentPath = AStarPathfinder.Instance.FindPath(transform.position, targetPosition);
        waypointIndex = 0;
    }

    // move agent along active waypoints
    public void FollowPath(float moveSpeed)
    {
        if (!HasPath) return;

        Vector3 targetPoint = currentPath[waypointIndex];
        targetPoint.y = transform.position.y;

        Vector3 direction = targetPoint - transform.position;
        if (direction.magnitude <= waypointThreshold)
        {
            waypointIndex++;
            return;
        }

        Vector3 moveDir = direction.normalized;
        transform.position += moveDir * (moveSpeed * Time.deltaTime);

        if (moveDir.sqrMagnitude > 0.001f)
        {
            Quaternion targetRot = Quaternion.LookRotation(moveDir, Vector3.up);
            transform.rotation = Quaternion.Slerp(transform.rotation, targetRot, turnSpeed * Time.deltaTime);
        }
    }

    // clear current waypoints and stop
    public void ClearPath()
    {
        currentPath.Clear();
        waypointIndex = 0;
    }

    // draw active path in scene view
    private void OnDrawGizmos()
    {
        if (currentPath == null || currentPath.Count == 0) return;

        Gizmos.color = pathColor;
        for (int i = waypointIndex; i < currentPath.Count; i++)
        {
            Gizmos.DrawSphere(currentPath[i], 0.15f);
            if (i + 1 < currentPath.Count)
                Gizmos.DrawLine(currentPath[i], currentPath[i + 1]);
        }
    }
}