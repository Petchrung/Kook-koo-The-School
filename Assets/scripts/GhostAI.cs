
using UnityEngine;
using UnityEngine.AI;

public class GhostAI : MonoBehaviour
{
    [Header("Detection")]
    public float detectionRange = 15f;
    public float loseRange = 20f;
    public float catchDistance = 1.5f;

    [Header("Movement")]
    public float moveSpeed = 4f;

    [Header("Wander Settings")]
    public float wanderRadius = 10f;
    public float wanderInterval = 4f;
    public float wanderWaitTime = 2f;

    [Header("Attack")]
    public int damage = 1;
    public float attackCooldown = 1.5f;

    [Header("Animation")]
    public Animator animator;
    public string runParameter = "IsRunning";

    [Header("Skill Check")]
    [SerializeField] private SkillCheckManager skillCheckManager;
    [SerializeField] private float escapeSafeTime = 3f;

    private NavMeshAgent agent;
    private Transform player;
    private PlayerHealth playerHealth;

    private bool isChasing = false;
    private bool isSkillChecking = false;

    private float nextAttackTime = 0f;
    private float safeUntil = 0f;

    private float nextWanderTime = 0f;

    void Start()
    {
        agent = GetComponent<NavMeshAgent>();

        if (animator == null)
            animator = GetComponentInChildren<Animator>();

        GameObject playerObject =
            GameObject.FindGameObjectWithTag("Player");

        if (playerObject != null)
        {
            player = playerObject.transform;
            playerHealth = playerObject.GetComponent<PlayerHealth>();
        }

        if (agent != null)
            agent.speed = moveSpeed;

        if (skillCheckManager == null)
            skillCheckManager = SkillCheckManager.Instance;

        if (skillCheckManager != null)
        {
            skillCheckManager.OnFinished += OnSkillCheckFinished;
        }
        else
        {
            Debug.LogWarning("GhostAI: SkillCheckManager not found.");
        }

        nextWanderTime = Time.time + 1f;
    }

    void Update()
    {
        if (player == null || agent == null)
            return;

        if (!agent.isOnNavMesh)
            return;

        if (isSkillChecking)
        {
            agent.isStopped = true;
            SetRunning(false);
            return;
        }

        if (Time.time < safeUntil)
        {
            agent.isStopped = true;
            SetRunning(false);
            return;
        }

        float distance = Vector3.Distance(
            transform.position,
            player.position
        );

        // ตรวจจับผู้เล่น
        if (distance <= detectionRange)
            isChasing = true;

        // ถ้าผู้เล่นหนีไกลเกินระยะ ให้หยุดไล่
        if (distance >= loseRange)
            isChasing = false;

        if (isChasing)
        {
            ChasePlayer(distance);
        }
        else
        {
            WanderAround();
        }
    }

    // ไล่ตาม Player
    void ChasePlayer(float distance)
    {
        if (distance > catchDistance)
        {
            agent.isStopped = false;
            agent.SetDestination(player.position);
            SetRunning(true);
        }
        else
        {
            agent.isStopped = true;
            SetRunning(false);
            AttackPlayer();
        }
    }

    // เดินสุ่มไปตามพื้นที่
    void WanderAround()
    {
        agent.isStopped = false;

        // ถ้ายังเดินไม่ถึงจุดหมาย ให้เดินต่อ
        if (agent.pathPending)
        {
            SetRunning(true);
            return;
        }

        if (agent.hasPath &&
            agent.remainingDistance > agent.stoppingDistance + 0.3f)
        {
            SetRunning(true);
            return;
        }

        SetRunning(false);

        // รอก่อนสุ่มจุดใหม่
        if (Time.time < nextWanderTime)
            return;

        Vector3 randomDirection =
            Random.insideUnitSphere * wanderRadius;

        randomDirection.y = 0;

        Vector3 randomPosition =
            transform.position + randomDirection;

        NavMeshHit hit;

        if (NavMesh.SamplePosition(
            randomPosition,
            out hit,
            wanderRadius,
            NavMesh.AllAreas))
        {
            agent.SetDestination(hit.position);
            SetRunning(true);

            nextWanderTime = Time.time + wanderInterval;
        }
        else
        {
            nextWanderTime = Time.time + wanderWaitTime;
        }
    }

    // โจมตี Player
    void AttackPlayer()
    {
        if (isSkillChecking || Time.time < safeUntil)
            return;

        if (Time.time < nextAttackTime)
            return;

        if (skillCheckManager == null)
            return;

        isSkillChecking = true;
        agent.isStopped = true;
        SetRunning(false);

        Debug.Log("Ghost caught player! Starting Skill Check.");

        skillCheckManager.StartSkillCheck();
    }

    // ผล Skill Check
    void OnSkillCheckFinished(bool success)
    {
        if (!isSkillChecking)
            return;

        isSkillChecking = false;

        if (success)
        {
            Debug.Log("SKILL CHECK SUCCESS!");

            safeUntil = Time.time + escapeSafeTime;
            isChasing = false;

            if (agent != null && agent.isOnNavMesh)
            {
                agent.isStopped = true;
                agent.ResetPath();
            }
        }
        else
        {
            Debug.Log("SKILL CHECK FAILED!");

            nextAttackTime = Time.time + attackCooldown;

            if (playerHealth != null)
                playerHealth.TakeDamage(damage);
        }
    }

    void SetRunning(bool running)
    {
        if (animator != null)
            animator.SetBool(runParameter, running);
    }

    void OnDestroy()
    {
        if (skillCheckManager != null)
            skillCheckManager.OnFinished -= OnSkillCheckFinished;
    }
}