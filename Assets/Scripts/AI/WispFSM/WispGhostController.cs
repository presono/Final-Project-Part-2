using UnityEngine;

[RequireComponent(typeof(PathFollower), typeof(GhostSensors), typeof(GhostHealth))]
public class WispGhostController : MonoBehaviour
{
    [SerializeField] private Transform[] hoverPoints;
    [SerializeField] private GhostHealth[] allyGhosts;
    [SerializeField] private float hoverSpeed = 3f;
    [SerializeField] private float repositionSpeed = 4.5f;
    [SerializeField] private float fleeSpeed = 6f;
    [SerializeField] private float fleeTriggerRange = 6f;
    [SerializeField] private float safeDistance = 12f;
    [SerializeField] private float fleeStepDistance = 8f;
    [SerializeField] private float healRange = 3.5f;
    [SerializeField] private float healRate = 12f;

    public PathFollower PathFollower { get; private set; }
    public GhostSensors Sensors { get; private set; }
    public GhostHealth Health { get; private set; }
    public StateMachine StateMachine { get; private set; }

    public HoverScanState HoverScanState { get; private set; }
    public RepositionState RepositionState { get; private set; }
    public MendSpiritState MendSpiritState { get; private set; }
    public FleeState FleeState { get; private set; }

    public GhostHealth ActiveHealTarget { get; set; }

    public Transform[] HoverPoints => hoverPoints;
    public float HoverSpeed => hoverSpeed;
    public float RepositionSpeed => repositionSpeed;
    public float FleeSpeed => fleeSpeed;
    public float FleeTriggerRange => fleeTriggerRange;
    public float SafeDistance => safeDistance;
    public float HealRange => healRange;
    public float HealRate => healRate;

    // cache components and initialize fsm states
    private void Awake()
    {
        PathFollower = GetComponent<PathFollower>();
        Sensors = GetComponent<GhostSensors>();
        Health = GetComponent<GhostHealth>();
        StateMachine = new StateMachine();

        HoverScanState = new HoverScanState(this);
        RepositionState = new RepositionState(this);
        MendSpiritState = new MendSpiritState(this);
        FleeState = new FleeState(this);
    }

    // subscribe to ghost death event
    private void OnEnable()
    {
        Health.OnDied += HandleDeath;
    }

    // unsubscribe from ghost death event
    private void OnDisable()
    {
        Health.OnDied -= HandleDeath;
    }

    // start in hover scan state
    private void Start()
    {
        StateMachine.ChangeState(HoverScanState);
    }

    // update active wisp state
    private void Update()
    {
        if (Health.IsDead) return;
        StateMachine.Tick(Time.deltaTime);
    }

    // check if player is too close
    public bool IsPlayerTooClose()
    {
        if (Sensors.TargetPlayer == null) return false;
        return Vector3.Distance(transform.position, Sensors.TargetPlayer.position) <= fleeTriggerRange;
    }

    // find lowest health injured ally
    public GhostHealth FindInjuredAlly()
    {
        if (allyGhosts == null) return null;

        GhostHealth bestTarget = null;
        float lowestPercent = 1f;

        for (int i = 0; i < allyGhosts.Length; i++)
        {
            GhostHealth ally = allyGhosts[i];
            if (ally == null || ally == Health || !ally.gameObject.activeInHierarchy || !ally.NeedsHealing)
                continue;

            if (ally.HealthPercent < lowestPercent)
            {
                lowestPercent = ally.HealthPercent;
                bestTarget = ally;
            }
        }

        return bestTarget;
    }

    // calculate destination away from player
    public Vector3 GetFleePosition()
    {
        if (Sensors.TargetPlayer == null) return transform.position;

        Vector3 awayDir = transform.position - Sensors.TargetPlayer.position;
        awayDir.y = 0f;
        awayDir = awayDir.sqrMagnitude > 0.01f ? awayDir.normalized : -transform.forward;

        // fallback to farthest hover point if blocked
        if (Physics.Raycast(transform.position + Vector3.up * 0.5f, awayDir, fleeStepDistance, Sensors.ObstacleLayer))
        {
            return GetFarthestHoverPoint();
        }

        return transform.position + awayDir * fleeStepDistance;
    }

    // find hover point farthest from player
    private Vector3 GetFarthestHoverPoint()
    {
        if (hoverPoints == null || hoverPoints.Length == 0) return transform.position;

        Transform farthest = hoverPoints[0];
        float maxDist = -1f;

        for (int i = 0; i < hoverPoints.Length; i++)
        {
            if (hoverPoints[i] == null) continue;
            float dist = Vector3.Distance(hoverPoints[i].position, Sensors.TargetPlayer.position);
            if (dist > maxDist)
            {
                maxDist = dist;
                farthest = hoverPoints[i];
            }
        }

        return farthest.position;
    }

    // disable wisp on death
    private void HandleDeath()
    {
        PathFollower.ClearPath();
        gameObject.SetActive(false);
    }
}