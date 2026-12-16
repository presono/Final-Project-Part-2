using UnityEngine;

public class GhostSensors : MonoBehaviour
{
    [SerializeField] private Transform targetPlayer;
    [SerializeField] private float sightRange = 14f;
    [SerializeField] private float sightAngle = 110f;
    [SerializeField] private float eyeHeight = 1.2f;
    [SerializeField] private LayerMask obstacleLayer;

    public LayerMask ObstacleLayer => obstacleLayer;
    public Transform TargetPlayer => targetPlayer;
    public Vector3 LastKnownPlayerPosition { get; private set; }
    public Vector3 LastNoisePosition { get; private set; }
    public bool HasHeardNoise { get; private set; }

    // find player if unassigned
    private void Start()
    {
        if (targetPlayer == null)
        {
            GameObject playerObj = GameObject.FindGameObjectWithTag("Player");
            if (playerObj != null) targetPlayer = playerObj.transform;
        }
    }

    // assign player reference at runtime
    public void SetTarget(Transform player)
    {
        targetPlayer = player;
    }

    // check line of sight to player
    public bool CanSeePlayer()
    {
        if (targetPlayer == null) return false;

        Vector3 origin = transform.position + Vector3.up * eyeHeight;
        Vector3 targetPoint = targetPlayer.position + Vector3.up * eyeHeight;
        Vector3 toPlayer = targetPoint - origin;
        float distance = toPlayer.magnitude;

        if (distance > sightRange) return false;

        // skip angle check at close range
        if (distance > 3.5f)
        {
            Vector3 flatDir = new Vector3(toPlayer.x, 0f, toPlayer.z).normalized;
            float angle = Vector3.Angle(transform.forward, flatDir);
            if (angle > sightAngle * 0.5f) return false;
        }

        if (Physics.Raycast(origin, toPlayer.normalized, distance, obstacleLayer))
            return false;

        LastKnownPlayerPosition = targetPlayer.position;
        return true;
    }

    // record heard noise position
    public void HearNoise(Vector3 position)
    {
        LastNoisePosition = position;
        HasHeardNoise = true;
    }

    // clear active noise alert
    public void ClearNoise()
    {
        HasHeardNoise = false;
    }

    // draw sight cone in scene view
    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.yellow;
        Vector3 origin = transform.position + Vector3.up * eyeHeight;
        Vector3 leftDir = Quaternion.Euler(0f, -sightAngle * 0.5f, 0f) * transform.forward;
        Vector3 rightDir = Quaternion.Euler(0f, sightAngle * 0.5f, 0f) * transform.forward;

        Gizmos.DrawLine(origin, origin + leftDir * sightRange);
        Gizmos.DrawLine(origin, origin + rightDir * sightRange);
    }
}