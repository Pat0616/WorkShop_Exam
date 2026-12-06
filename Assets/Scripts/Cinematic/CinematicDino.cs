using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;

public class CinematicDino : MonoBehaviour
{
    [Header("Existing refs")]
    public Transform target;
    public NavMeshAgent navMeshAgent;
    public Animator animator;

    public float speed = 3.5f;
    public float walkSpeed = 2f;
    public float rotationSpeed = 5f;

    [Header("Wander")]
    public float wanderRadius = 8f;
    public float wanderMinPause = 1f;
    public float wanderMaxPause = 3f;

    [Header("Click Detection")]
    public Camera raycastCamera;
    public LayerMask clickableLayers = ~0;
    public float maxClickDistance = 100f;

    [Header("Highlight (optional)")]
    public Renderer[] highlightRenderers;
    public Color highlightColor = Color.yellow;

    [Header("UI (optional)")]
    public TMPro.TMP_Text behaviorLabel;

    // ---- Runtime ----
    private CinemaStateMachine machine;
    private DinosaurContext ctx;
    private int currentIndex;
    private MaterialPropertyBlock mpb;
    private bool isHovering;

    // Cycle order (matches the enum order you click through)
    private readonly List<System.Type> cycle = new()
    {
        //To add: Eat State, Dead State, Sleep State, etc.
        typeof(CinemaIdleState),
        typeof(CinemaRunTowardState),
        typeof(CinemaRunAwayState),
        typeof(CinemaWanderState),
        typeof(CinemaAttackState),
        typeof(CinemaWalkTowardState)
    };

    private void Awake()
    {
        if (raycastCamera == null) raycastCamera = Camera.main;
        mpb = new MaterialPropertyBlock();

        ctx = new DinosaurContext
        {
            Transform = transform,
            Target = target,
            Agent = navMeshAgent,
            Animator = animator,
            Speed = speed,
            RotationSpeed = rotationSpeed,
            WanderRadius = wanderRadius,
            WanderMinPause = wanderMinPause,
            WanderMaxPause = wanderMaxPause,
        };

        machine = new CinemaStateMachine();
        machine.Register(new CinemaIdleState(ctx));
        machine.Register(new CinemaRunTowardState(ctx));
        machine.Register(new CinemaRunAwayState(ctx));
        machine.Register(new CinemaWanderState(ctx));
        machine.Register(new CinemaWalkTowardState(ctx));
        machine.Register(new CinemaAttackState(ctx, 1.5f));

        ctx.OnStateFinished = () => machine.ChangeState<CinemaIdleState>();

        machine.OnStateChanged += s =>
        {
            currentIndex = cycle.IndexOf(s.GetType());
            if (behaviorLabel != null) behaviorLabel.text = s.Name;
        };

        machine.ChangeState<CinemaIdleState>();
    }

    private void Update()
    {
        HandleHover();
        HandleClick();
        machine.Tick(Time.deltaTime);
    }

    // ---------- INPUT ----------

    private void HandleHover()
    {
        if (highlightRenderers == null || highlightRenderers.Length == 0) return;
        bool hov = RaycastDino();
        if (hov != isHovering) { isHovering = hov; SetHighlight(hov); }
    }

    private void HandleClick()
    {
        if (Input.GetMouseButtonDown(0) && RaycastDino())
            CycleBehavior();
    }

    private bool RaycastDino()
    {
        if (raycastCamera == null) return false;
        var ray = raycastCamera.ScreenPointToRay(Input.mousePosition);
        if (Physics.Raycast(ray, out var hit, maxClickDistance, clickableLayers))
            return hit.transform == transform || hit.transform.IsChildOf(transform);
        return false;
    }

    // ---------- PUBLIC API ----------

    public void CycleBehavior()
    {
        if (cycle.Count == 0) return;
        currentIndex = (currentIndex + 1) % cycle.Count;
        ChangeTo(cycle[currentIndex]);
    }

    public void SetBehaviorByIndex(int index)
    {
        if (index < 0 || index >= cycle.Count) return;
        currentIndex = index;
        ChangeTo(cycle[index]);
    }

    private void ChangeTo(System.Type stateType)
    {
        if (stateType == null) return;
        var state = machine.Get(stateType);   // ✅ uses your new overload
        if (state == null)
        {
            Debug.LogError($"[CinematicDino] State {stateType.Name} is not registered.");
            return;
        }
        machine.ChangeState(state);
    }

    // ---------- HIGHLIGHT ----------

    private void SetHighlight(bool on)
    {
        foreach (var r in highlightRenderers)
        {
            if (r == null) continue;
            r.GetPropertyBlock(mpb);
            mpb.SetColor("_EmissionColor", on ? highlightColor * 0.4f : Color.black);
            r.SetPropertyBlock(mpb);
        }
    }

    public string CurrentStateName => machine?.Current?.Name ?? "None";
}