using System;
using UnityEngine;
using UnityEngine.AI;

// AI: Uprav skript NPCWander tak, aby postava chodila jen tam, kam se jí řekne (veřejná metoda s parametrem Transform), jinak hrála Idle, a aby šel použít na různé postavy.

/// <summary>
/// Dovede postavu na zadané místo po NavMeshi. Sama od sebe nikam nechodí, bez cíle hraje Idle.
/// Patří na stejný objekt jako NavMeshAgent. Model s Animatorem může být jeho child.
/// Rychlost, zrychlení i vzdálenost zastavení se berou z NavMeshAgentu.
/// </summary>
[RequireComponent(typeof(NavMeshAgent))]
public class NPCMovement : MonoBehaviour
{
    private static readonly int SpeedHash = Animator.StringToHash("Speed");
    private static readonly int SitHash = Animator.StringToHash("Sitting");

    [Tooltip("Jak daleko od cíle se smí hledat nejbližší místo na NavMeshi (v metrech).")]
    [SerializeField, Min(0.1f)] private float targetSearchRadius = 4f;

    [Header("Plynulost animace (sekundy)")]
    [SerializeField, Min(0f)] private float startDamping = 0.1f;
    [SerializeField, Min(0f)] private float stopDamping = 0.04f;

    [SerializeField] private AudioSource stepsAudioSource;
    private bool stepsShouldBePlaying;

    private NavMeshAgent agent;
    private Animator animator;
    private NavMeshPath path;

    /// <summary>True, dokud je postava na cestě k cíli.</summary>
    public bool IsMoving { get; private set; }

    /// <summary>Zavolá se, když postava dojde do cíle. Při Stop() se nevolá.</summary>
    public event Action Arrived;
    private bool isInit;

    private void Awake()
    {
        isInit = false;
    }

    public void Init()
    {
        agent = GetComponent<NavMeshAgent>();
        animator = GetComponentInChildren<Animator>();
        path = new NavMeshPath();
        
        stepsAudioSource.mute = true;
        Player.Instance.onPause += OnPause;
        Player.Instance.onUnpause += OnUnpause;
        
        isInit = true;
    }

    private void OnPause()
    {
        stepsShouldBePlaying = stepsAudioSource.isPlaying;
        if (stepsShouldBePlaying)
            stepsAudioSource.Pause();
    }

    private void OnUnpause()
    {
        if (stepsShouldBePlaying)
            stepsAudioSource.UnPause();
    }

    private void Update()
    {
        if (!isInit) return;

        if (IsMoving && !agent.pathPending && agent.remainingDistance <= agent.stoppingDistance)
        {
            Stop();
            Arrived?.Invoke();
        }

        UpdateAnimation();
    }

    /// <summary>
    /// Pošle postavu na pozici, kterou má target v okamžiku zavolání.
    /// Nové zavolání během chůze změní cíl.
    /// </summary>
    public void MoveTo(Transform target)
    {
        if (target == null)
        {
            Debug.LogWarning("NPCMovement: cíl není přiřazený.", this);
            return;
        }

        if (!agent.isOnNavMesh)
        {
            Debug.LogWarning("NPCMovement: postava nestojí na NavMeshi.", this);
            return;
        }

        if (!NavMesh.SamplePosition(target.position, out NavMeshHit hit, targetSearchRadius, agent.areaMask))
        {
            Debug.LogWarning($"NPCMovement: poblíž cíle '{target.name}' není NavMesh.", this);
            return;
        }

        if (!agent.CalculatePath(hit.position, path) || path.status != NavMeshPathStatus.PathComplete)
        {
            Debug.LogWarning($"NPCMovement: k cíli '{target.name}' nevede cesta.", this);
            return;
        }

        IsMoving = agent.SetPath(path);
        stepsAudioSource.Play();
        if (!IsMoving)
        {
            Debug.LogError("Failed to assign path!");
        }
    }

    /// <summary>Okamžitě zastaví postavu a přejde do Idle.</summary>
    public void Stop()
    {
        IsMoving = false;
        stepsAudioSource.Stop();

        if (!agent.isOnNavMesh)
            return;

        agent.ResetPath();
        agent.velocity = Vector3.zero;
    }

    private void UpdateAnimation()
    {
        if (animator == null)
            return;

        // Speed je podíl maximální rychlosti (0 = stojí, 1 = plná chůze),
        // takže stejný Animator Controller funguje pro každou postavu a velikost.
        float speed = IsMoving && agent.speed > 0f ? agent.velocity.magnitude / agent.speed : 0f;
        float damping = IsMoving ? startDamping : stopDamping;
        animator.SetFloat(SpeedHash, speed, damping, Time.deltaTime);
    }

    public void Sit(Transform sitPoint)
    {
        agent.enabled = false;
        transform.position = sitPoint.position;
        transform.rotation = sitPoint.rotation;
        animator.SetBool(SitHash, true);
    }

    public void GetUp(Transform getUpPoint)
    {
        transform.position = getUpPoint.position;
        transform.rotation = getUpPoint.rotation;
        agent.enabled = true;
        animator.SetBool(SitHash, false);
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.layer == 7)
            Player.Instance.playerWatchedByCount++;
        else if (other.gameObject.layer == 8)
            stepsAudioSource.mute = false;
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.gameObject.layer == 7)
            Player.Instance.playerWatchedByCount--;
        else if (other.gameObject.layer == 8)
            stepsAudioSource.mute = true;
    }
}
