using UnityEngine;

public enum HunterType
{
    Stalker,
    Ambusher
}

[RequireComponent(typeof(PathFollower), typeof(GhostSensors), typeof(GhostHealth))]
public class HunterGhostController : MonoBehaviour
{
    [SerializeField] private HunterType hunterType = HunterType.Stalker;
    [SerializeField] private Transform[] patrolPoints;
    [SerializeField] private float patrolSpeed = 2.8f;
    [SerializeField] private float investigateSpeed = 3.5f;
    [SerializeField] private float huntSpeed = 4.8f;
    [SerializeField] private float lungeSpeed = 9f;
    [SerializeField] private float attackRange = 1.8f;
    [SerializeField] private float lungeDuration = 0.35f;
    [SerializeField] private float attackCooldown = 1.5f;
    [SerializeField] private float attackDamage = 10f;
    [SerializeField] private float ambushLeadDistance = 4f;
    [SerializeField] private float loseSightTime = 3f;

    private float attackCooldownTimer;

    public PathFollower PathFollower { get; private set; }
    public GhostSensors Sensors { get; private set; }
    public GhostHealth Health { get; private set; }
    public StateMachine StateMachine { get; private set; }

    public HauntPatrolState PatrolState { get; private set; }
    public InvestigateState InvestigateState { get; private set; }
    public HuntState HuntState { get; private set; }
    public LungeAttackState LungeState { get; private set; }

    public Transform[] PatrolPoints => patrolPoints;
    public float PatrolSpeed => patrolSpeed;
    public float InvestigateSpeed => investigateSpeed;
    public float HuntSpeed => huntSpeed;
    public float LungeSpeed => lungeSpeed;
    public float AttackRange => attackRange;
    public float LungeDuration => lungeDuration;
    public float AttackDamage => attackDamage;
    public float LoseSightTime => loseSightTime;
    public bool CanAttack => attackCooldownTimer <= 0f;

    // cache components and initialize fsm states
    private void Awake()
    {
        PathFollower = GetComponent<PathFollower>();
        Sensors = GetComponent<GhostSensors>();
        Health = GetComponent<GhostHealth>();
        StateMachine = new StateMachine();

        PatrolState = new HauntPatrolState(this);
        InvestigateState = new InvestigateState(this);
        HuntState = new HuntState(this);
        LungeState = new LungeAttackState(this);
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

    // start in patrol state
    private void Start()
    {
        StateMachine.ChangeState(PatrolState);
    }

    // update cooldown and active state
    private void Update()
    {
        if (Health.IsDead) return;

        if (attackCooldownTimer > 0f)
            attackCooldownTimer -= Time.deltaTime;

        StateMachine.Tick(Time.deltaTime);
    }

    // get chase or intercept target position
    public Vector3 GetHuntTargetPosition()
    {
        if (Sensors.TargetPlayer == null) return transform.position;

        if (hunterType == HunterType.Ambusher)
            return Sensors.TargetPlayer.position + Sensors.TargetPlayer.forward * ambushLeadDistance;

        return Sensors.TargetPlayer.position;
    }

    // reset attack cooldown timer
    public void StartAttackCooldown()
    {
        attackCooldownTimer = attackCooldown;
    }

    // disable ghost on death
    private void HandleDeath()
    {
        PathFollower.ClearPath();
        gameObject.SetActive(false);
    }
}