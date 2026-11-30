
using UnityEngine;
using UnityEngine.Events;

[RequireComponent(typeof(GhostCatch))]
public class GhostSkillCheckBridge : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private KookKooGhostAI ghostAI;
    [SerializeField] private GhostCatch ghostCatch;
    [SerializeField] private SkillCheckManager skillCheckManager;

    [Header("Events")]
    [SerializeField] private UnityEvent onSkillCheckFailed;

    private bool waitingForSkillCheck;

    private void Awake()
    {
        if (ghostAI == null)
            ghostAI = GetComponent<KookKooGhostAI>();

        if (ghostCatch == null)
            ghostCatch = GetComponent<GhostCatch>();
    }

    private void OnEnable()
    {
        if (ghostCatch != null)
            ghostCatch.onPlayerCaught.AddListener(OnPlayerCaught);

        if (skillCheckManager != null)
            skillCheckManager.OnFinished += OnSkillCheckFinished;
    }

    private void OnDisable()
    {
        if (ghostCatch != null)
            ghostCatch.onPlayerCaught.RemoveListener(OnPlayerCaught);

        if (skillCheckManager != null)
            skillCheckManager.OnFinished -= OnSkillCheckFinished;
    }

    private void OnPlayerCaught()
    {
        if (waitingForSkillCheck)
            return;

        if (skillCheckManager == null)
        {
            Debug.LogError("SkillCheckManager is missing!");
            return;
        }

        waitingForSkillCheck = true;

        Debug.Log("Ghost caught player! Starting Skill Check.");

        skillCheckManager.StartSkillCheck();
    }

    private void OnSkillCheckFinished(bool success)
    {
        if (!waitingForSkillCheck)
            return;

        waitingForSkillCheck = false;

        if (success)
        {
            Debug.Log("SKILL CHECK SUCCESS! Player escaped.");

            if (ghostAI != null)
                ghostAI.ResolveCatch(true);
        }
        else
        {
            Debug.Log("SKILL CHECK FAILED! Game Over.");

            onSkillCheckFailed?.Invoke();
        }
    }
}
