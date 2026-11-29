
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
        if (distance <= detectionRange)
        {
            isChasing = true;
        }

        // หยุดไล่เมื่อผู้เล่นหนีไกล
        if (distance >= loseRange)
        {
            isChasing = false;
        }

        if (isChasing)
        {
            ChasePlayer(distance);
        }
        else
        {
            agent.isStopped = true;
            SetRunning(false);
        }
    }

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
            // จับผู้เล่นได้
            agent.isStopped = true;

            SetRunning(false);

            AttackPlayer();
        }
    }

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

    void SetRunning(bool running)
    {
        if (animator != null)
        {
            animator.SetBool(runParameter, running);
        }
    }
}