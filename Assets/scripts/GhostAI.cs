
using UnityEngine;
using UnityEngine.AI;

public class GhostAI : MonoBehaviour
{
    [Header("Detection")]
    public float detectionRange = 15f;
    public float loseRange = 20f;
    public float catchDistance = 1.5f;

    [Header("Movement")]
    public float moveSpeed = 3.5f;
    public float wanderRadius = 10f;
    public float wanderInterval = 4f;

    [Header("Attack")]
    public int damage = 1;
    public float attackCooldown = 1.5f;

    [Header("Animation")]
    public Animator animator;
    public string runParameter = "IsRunning";

    private NavMeshAgent agent;
    private Transform player;
    private PlayerHealth playerHealth;

    private bool isChasing = false;

    private float nextAttackTime = 0f;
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

            playerHealth =
                playerObject.GetComponent<PlayerHealth>();
        }

        agent.speed = moveSpeed;

        Wander();
    }

    void Update()
    {
        if (player == null || agent == null)
            return;

        if (!agent.isOnNavMesh)
            return;

        float distance = Vector3.Distance(
            transform.position,
            player.position
        );

        // ตรวจจับผู้เล่น
        if (!isChasing && distance <= detectionRange)
        {
            isChasing = true;
        }

        // ผู้เล่นหนีออกนอกระยะ
        if (isChasing && distance >= loseRange)
        {
            isChasing = false;
            nextWanderTime = 0f;
        }

        if (isChasing)
        {
            ChasePlayer(distance);
        }
        else
        {
            RandomWalk();
        }
    }

    // ไล่ตามผู้เล่น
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

    // เดินสุ่ม
    void RandomWalk()
    {
        agent.isStopped = false;

        // ถ้าถึงจุดหมายแล้ว หรือหมดเวลา ให้สุ่มจุดใหม่
        if (!agent.pathPending &&
            (!agent.hasPath ||
             agent.remainingDistance <= 0.5f ||
             Time.time >= nextWanderTime))
        {
            Wander();
        }

        SetRunning(agent.velocity.sqrMagnitude > 0.1f);
    }

    // เลือกตำแหน่งเดินใหม่
    void Wander()
    {
        nextWanderTime = Time.time + wanderInterval;

        for (int i = 0; i < 10; i++)
        {
            Vector3 randomDirection =
                Random.insideUnitSphere * wanderRadius;

            randomDirection += transform.position;

            NavMeshHit hit;

            if (NavMesh.SamplePosition(
                randomDirection,
                out hit,
                wanderRadius,
                NavMesh.AllAreas))
            {
                agent.isStopped = false;

                agent.SetDestination(hit.position);

                return;
            }
        }

        // ถ้าหาจุดเดินไม่ได้ ให้ลองใหม่ภายหลัง
        nextWanderTime = Time.time + 2f;
    }

    // โจมตีผู้เล่น
    void AttackPlayer()
    {
        if (Time.time < nextAttackTime)
            return;

        nextAttackTime = Time.time + attackCooldown;

        if (playerHealth != null)
        {
            playerHealth.TakeDamage(damage);
        }
    }

    // ควบคุม Animation
    void SetRunning(bool running)
    {
        if (animator != null)
        {
            animator.SetBool(runParameter, running);
        }
    }
}