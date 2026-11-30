
using System;
using UnityEngine;
using UnityEngine.Events;

public class SkillCheckManager : MonoBehaviour
{
    public static SkillCheckManager Instance { get; private set; }

    [Header("Skill Check Settings")]
    [SerializeField] private KeyCode skillCheckKey = KeyCode.F;

    [SerializeField, Min(0.1f)]
    private float cursorSpeed = 1.5f;

    [SerializeField, Min(0.1f)]
    private float skillCheckDuration = 5f;

    [SerializeField, Range(0.05f, 0.8f)]
    private float successZoneWidth = 0.2f;

    [Header("UI")]
    [SerializeField] private GameObject skillCheckPanel;
    [SerializeField] private RectTransform cursor;
    [SerializeField] private RectTransform successZone;
    [SerializeField] private RectTransform barArea;

    [Header("Events")]
    [SerializeField] private UnityEvent onSuccess;
    [SerializeField] private UnityEvent onFailure;

    public event Action<bool> OnFinished;

    public bool IsActive { get; private set; }

    private float cursorPosition;
    private float cursorDirection = 1f;
    private float zoneStart;
    private float timeRemaining;
    private float previousTimeScale = 1f;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;

        if (skillCheckPanel != null)
            skillCheckPanel.SetActive(false);
    }

    private void OnDestroy()
    {
        if (Instance == this)
            Instance = null;

        if (IsActive)
            Time.timeScale = previousTimeScale;
    }

    private void Update()
    {
        if (!IsActive)
            return;

        UpdateCursor();
        UpdateTimer();

        if (Input.GetKeyDown(skillCheckKey))
        {
            CheckTiming();
        }
    }

    public void StartSkillCheck()
    {
        if (IsActive)
            return;

        if (barArea == null || cursor == null || successZone == null)
        {
            Debug.LogError(
                "SkillCheckManager: UI references are missing."
            );
            return;
        }

        previousTimeScale = Time.timeScale;
        Time.timeScale = 0f;

        IsActive = true;
        timeRemaining = skillCheckDuration;

        cursorPosition = 0f;
        cursorDirection = 1f;

        zoneStart = UnityEngine.Random.Range(
            0.1f,
            Mathf.Max(0.1f, 0.9f - successZoneWidth)
        );

        if (skillCheckPanel != null)
            skillCheckPanel.SetActive(true);

        UpdateUI();
    }

    private void UpdateCursor()
    {
        cursorPosition +=
            cursorDirection * cursorSpeed * Time.unscaledDeltaTime;

        if (cursorPosition >= 1f)
        {
            cursorPosition = 1f;
            cursorDirection = -1f;
        }
        else if (cursorPosition <= 0f)
        {
            cursorPosition = 0f;
            cursorDirection = 1f;
        }

        UpdateUI();
    }

    private void UpdateTimer()
    {
        timeRemaining -= Time.unscaledDeltaTime;

        if (timeRemaining <= 0f)
        {
            FinishSkillCheck(false);
        }
    }

    private void CheckTiming()
    {
        bool success =
            cursorPosition >= zoneStart &&
            cursorPosition <= zoneStart + successZoneWidth;

        FinishSkillCheck(success);
    }

    private void UpdateUI()
    {
        float barWidth = barArea.rect.width;

        cursor.anchoredPosition = new Vector2(
            cursorPosition * barWidth,
            cursor.anchoredPosition.y
        );

        successZone.sizeDelta = new Vector2(
            successZoneWidth * barWidth,
            successZone.sizeDelta.y
        );

        successZone.anchoredPosition = new Vector2(
            zoneStart * barWidth,
            successZone.anchoredPosition.y
        );
    }

    private void FinishSkillCheck(bool success)
    {
        if (!IsActive)
            return;

        IsActive = false;
        Time.timeScale = previousTimeScale;

        if (skillCheckPanel != null)
            skillCheckPanel.SetActive(false);

        if (success)
            onSuccess?.Invoke();
        else
            onFailure?.Invoke();

        OnFinished?.Invoke(success);

        Debug.Log(success ? "SKILL CHECK SUCCESS!" : "SKILL CHECK FAILED!");
    }

    //For Test naja
    [ContextMenu("Test Skill Check")]
    public void TestSkillCheck()
    {
        StartSkillCheck();
    }

}
