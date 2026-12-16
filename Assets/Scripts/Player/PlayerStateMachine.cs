using UnityEngine;

[RequireComponent(typeof(CharacterController))]
public class PlayerStateMachine : MonoBehaviour, IDamageable
{
    [SerializeField] private InputReader inputReader;

    [SerializeField] private float moveSpeed = 6.5f;
    [SerializeField] private float dashSpeed = 16f;
    [SerializeField] private float dashDuration = 0.2f;
    [SerializeField] private float dashCooldown = 0.8f;
    [SerializeField] private float punchDuration = 0.22f;
    [SerializeField] private float punchRange = 2.4f;
    [SerializeField] private float punchRadius = 1.2f;
    [SerializeField] private LayerMask ghostLayer;
    [SerializeField] private LayerMask interactableLayer;

    [SerializeField] private float shockwaveNoiseRadius = 20f;
    [SerializeField] private float shockwaveRadius = 8f;
    [SerializeField] private float shockwaveDamage = 25f;
    [SerializeField] private float shockwaveCooldown = 3f;

    [SerializeField] private AudioEvent audioEvent;
    [SerializeField] private VFXEvent vfxEvent;
    [SerializeField] private CameraShakeEvent cameraShakeEvent;
    [SerializeField] private GameEvent onPlayerDamaged;
    [SerializeField] private StringEvent onPromptChanged;
    [SerializeField] private AudioClip punchClip;
    [SerializeField] private AudioClip dashClip;
    [SerializeField] private AudioClip hurtClip;
    [SerializeField] private AudioClip shockwaveClip;

    private CharacterController controller;
    private PlayerBaseState currentState;
    private float dashCooldownTimer;
    private float shockwaveCooldownTimer;
    private float invulnerableTimer;

    public Vector2 MoveInput { get; private set; }
    public bool DashTriggered { get; private set; }
    public bool AttackTriggered { get; private set; }
    public bool InteractTriggered { get; private set; }
    public bool StunTriggered { get; private set; }

    public PlayerMoveState MoveState { get; private set; }
    public PlayerDashState DashState { get; private set; }
    public PlayerPunchState PunchState { get; private set; }

    public CharacterController Controller => controller;
    public InputReader InputReader => inputReader;
    public float MoveSpeed => moveSpeed;
    public float DashSpeed => dashSpeed;
    public float DashDuration => dashDuration;
    public float PunchDuration => punchDuration;
    public float PunchRange => punchRange;
    public float PunchRadius => punchRadius;
    public LayerMask GhostLayer => ghostLayer;
    public LayerMask InteractableLayer => interactableLayer;
    public bool CanDash => dashCooldownTimer <= 0f;

    // cache controller and initialize player states
    private void Awake()
    {
        controller = GetComponent<CharacterController>();
        MoveState = new PlayerMoveState(this);
        DashState = new PlayerDashState(this);
        PunchState = new PlayerPunchState(this);
    }

    // subscribe to input reader events
    private void OnEnable()
    {
        if (inputReader == null) return;
        inputReader.MoveEvent += HandleMove;
        inputReader.DashEvent += HandleDash;
        inputReader.AttackEvent += HandleAttack;
        inputReader.InteractEvent += HandleInteract;
        inputReader.StunEvent += HandleStun;
    }

    // unsubscribe from input reader events
    private void OnDisable()
    {
        if (inputReader == null) return;
        inputReader.MoveEvent -= HandleMove;
        inputReader.DashEvent -= HandleDash;
        inputReader.AttackEvent -= HandleAttack;
        inputReader.InteractEvent -= HandleInteract;
        inputReader.StunEvent -= HandleStun;
    }

    // enter default move state and clear prompt
    private void Start()
    {
        SwitchState(MoveState);
        SetPrompt("PUNCH [LMB] | SHOCKWAVE [E]");
    }

    // update timers, active state, and clear triggers
    private void Update()
    {
        if (dashCooldownTimer > 0f) dashCooldownTimer -= Time.deltaTime;
        if (shockwaveCooldownTimer > 0f) shockwaveCooldownTimer -= Time.deltaTime;
        if (invulnerableTimer > 0f) invulnerableTimer -= Time.deltaTime;

        currentState?.Tick(Time.deltaTime);

        DashTriggered = false;
        AttackTriggered = false;
        InteractTriggered = false;
        StunTriggered = false;
    }

    private void HandleMove(Vector2 value) => MoveInput = value;
    private void HandleDash() => DashTriggered = true;
    private void HandleAttack() => AttackTriggered = true;
    private void HandleInteract() => InteractTriggered = true;
    private void HandleStun() => StunTriggered = true;

    // transition cleanly between player states
    public void SwitchState(PlayerBaseState newState)
    {
        currentState?.Exit();
        currentState = newState;
        currentState?.Enter();
    }

    // start dash cooldown timer
    public void StartDashCooldown()
    {
        dashCooldownTimer = dashCooldown;
    }

    // trigger punch audio and vfx feedback
    public void PlayPunchFeedback()
    {
        if (audioEvent != null && punchClip != null) audioEvent.Raise(punchClip, transform.position);
        if (vfxEvent != null) vfxEvent.Raise(VFXType.Hit, transform.position + transform.forward * 0.8f, transform.rotation);
        if (cameraShakeEvent != null) cameraShakeEvent.Raise(0.25f, transform.forward);
    }

    // trigger dash audio and vfx feedback
    public void PlayDashFeedback()
    {
        if (audioEvent != null && dashClip != null) audioEvent.Raise(dashClip, transform.position);
        if (vfxEvent != null) vfxEvent.Raise(VFXType.Jump, transform.position, transform.rotation);
    }

    // allow punch without pickup charge
    public bool TryConsumePunchCharge() => true;

    // placeholder to keep state references valid
    public void TryActivateTeleport() { }

    // trigger area shockwave damage on ghosts
    public void TryActivateStun()
    {
        if (shockwaveCooldownTimer > 0f) return;

        shockwaveCooldownTimer = shockwaveCooldown;

        Collider[] hits = Physics.OverlapSphere(transform.position, shockwaveRadius, ghostLayer);
        for (int i = 0; i < hits.Length; i++)
        {
            if (hits[i].TryGetComponent<IDamageable>(out var target))
            {
                Vector3 hitNormal = (hits[i].transform.position - transform.position).normalized;
                target.TakeHit(shockwaveDamage, hits[i].transform.position, hitNormal, 8f);
            }
        }

        // alert nearby ghosts within noise radius
        Collider[] heard = Physics.OverlapSphere(transform.position, shockwaveNoiseRadius, ghostLayer);
        for (int i = 0; i < heard.Length; i++)
        {
            if (heard[i].TryGetComponent<GhostSensors>(out var sensors))
                sensors.HearNoise(transform.position);
        }

        if (audioEvent != null && shockwaveClip != null) audioEvent.Raise(shockwaveClip, transform.position);
        if (vfxEvent != null) vfxEvent.Raise(VFXType.Explosion, transform.position, Quaternion.identity);
        if (cameraShakeEvent != null) cameraShakeEvent.Raise(0.5f, Vector3.down);
        // log shockwave hit and alert counts
        Debug.Log($"Shockwave fired! Damaged: {hits.Length}, Alerted: {heard.Length}");
    }

    // update interaction prompt text on hud
    public void SetPrompt(string promptText)
    {
        if (onPromptChanged != null)
            onPromptChanged.Raise(promptText);
    }

    // handle ghost damage with brief invulnerability
    public void TakeHit(float amount, Vector3 hitPoint, Vector3 hitNormal, float knockbackForce = 6f)
    {
        if (invulnerableTimer > 0f) return;

        invulnerableTimer = 1.5f;
        if (audioEvent != null && hurtClip != null) audioEvent.Raise(hurtClip, transform.position);
        if (vfxEvent != null) vfxEvent.Raise(VFXType.Hit, hitPoint, Quaternion.identity);
        if (cameraShakeEvent != null) cameraShakeEvent.Raise(0.45f, -hitNormal);
        if (onPlayerDamaged != null) onPlayerDamaged.Raise();
    }
}