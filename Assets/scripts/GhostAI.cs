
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

        if (agent != null)
            agent.speed = moveSpeed;

        // ค้นหา SkillCheckManager หากยังไม่ได้ลากใน Inspector
        if (skillCheckManager == null)
            skillCheckManager = SkillCheckManager.Instance;

        // รับผล SUCCESS / FAILED
        if (skillCheckManager != null)
        {
            skillCheckManager.OnFinished += OnSkillCheckFinished;
        }
        else
        {
            Debug.LogWarning(
                "GhostAI: SkillCheckManager not found."
            );
        }
    }

    void Update()
    {
        if (player == null || agent == null)
            return;

        if (!agent.isOnNavMesh)
            return;

        // ระหว่าง Skill Check ให้ผีหยุด
        if (isSkillChecking)
        {
            agent.isStopped = true;
            SetRunning(false);
            return;
        }

        // เวลาปลอดภัยหลังผ่าน Skill Check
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
            // ผีจับผู้เล่นได้
            agent.isStopped = true;
            SetRunning(false);

            AttackPlayer();
        }
    }

    void AttackPlayer()
    {
        if (isSkillChecking || Time.time < safeUntil)
            return;

        if (Time.time < nextAttackTime)
            return;

        if (skillCheckManager == null)
        {
            Debug.LogWarning(
                "GhostAI: SkillCheckManager not assigned."
            );
            return;
        }

        isSkillChecking = true;

        agent.isStopped = true;
        SetRunning(false);

        Debug.Log("Ghost caught player! Starting Skill Check.");

        // เปิด Skill Check แทนการลดเลือดทันที
        skillCheckManager.StartSkillCheck();
    }

    void OnSkillCheckFinished(bool success)
    {
        if (!isSkillChecking)
            return;

        isSkillChecking = false;

        if (success)
        {
            Debug.Log("SKILL CHECK SUCCESS!");

            // ให้ผู้เล่นมีเวลาหนี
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

            // ลดเลือดตามระบบเดิมของเพื่อน
            if (playerHealth != null)
            {
                playerHealth.TakeDamage(damage);
            }
        }
    }

    void SetRunning(bool running)
    {
        if (animator != null)
        {
            animator.SetBool(runParameter, running);
        }
    }

    void OnDestroy()
    {
        // ยกเลิก Event เพื่อป้องกันการเรียกซ้ำ
        if (skillCheckManager != null)
        {
            skillCheckManager.OnFinished -= OnSkillCheckFinished;
        }
    }
}
