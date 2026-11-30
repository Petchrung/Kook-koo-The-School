
using System;
using UnityEngine;
using UnityEngine.Events;

public class SkillCheckManager : MonoBehaviour
{
    public static SkillCheckManager Instance { get; private set; }

    public enum Difficulty
    {
        Easy,
        Normal,
        Hard
    }

    [Header("Difficulty")]
    [SerializeField]
    private Difficulty difficulty = Difficulty.Normal;

    [Header("Input")]
    [SerializeField]
    private KeyCode skillCheckKey = KeyCode.F;

    [Header("UI")]
    [SerializeField]
    private GameObject skillCheckPanel;

    [SerializeField]
    private RectTransform cursor;

    [SerializeField]
    private RectTransform successZone;

    [SerializeField]
    private RectTransform barArea;

    [Header("Events")]
    [SerializeField]
    private UnityEvent onSuccess;

    [SerializeField]
    private UnityEvent onFailure;

    public event Action<bool> OnFinished;

    public bool IsActive { get; private set; }

    private float cursorSpeed;
    private float skillCheckDuration;
    private float successZoneWidth;

    private float cursorPosition;
    private float cursorDirection;
    private float zoneStart;
    private float timeRemaining;

    private float previousTimeScale = 1f;
    private bool gameOver;

    // =========================
    // INITIALIZATION
    // =========================

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;

        ApplyDifficulty();

        if (skillCheckPanel != null)
            skillCheckPanel.SetActive(false);
    }

    private void OnDestroy()
    {
        if (IsActive && !gameOver)
            Time.timeScale = previousTimeScale;

        if (Instance == this)
            Instance = null;
    }

    // =========================
    // DIFFICULTY
    // =========================

    private void ApplyDifficulty()
    {
        switch (difficulty)
        {
            case Difficulty.Easy:
                cursorSpeed = 0.35f;
                skillCheckDuration = 8f;
                successZoneWidth = 0.30f;
                break;

            case Difficulty.Normal:
                cursorSpeed = 0.65f;
                skillCheckDuration = 6f;
                successZoneWidth = 0.20f;
                break;

            case Difficulty.Hard:
                cursorSpeed = 1.00f;
                skillCheckDuration = 4f;
                successZoneWidth = 0.12f;
                break;
        }
    }

    public void SetDifficulty(Difficulty newDifficulty)
    {
        if (IsActive)
            return;

        difficulty = newDifficulty;
        ApplyDifficulty();
    }

    public void SetEasy()
    {
        SetDifficulty(Difficulty.Easy);
    }

    public void SetNormal()
    {
        SetDifficulty(Difficulty.Normal);
    }

    public void SetHard()
    {
        SetDifficulty(Difficulty.Hard);
    }

    // =========================
    // UPDATE
    // =========================

    private void Update()
    {
        if (!IsActive || gameOver)
            return;

        UpdateCursor();

        // กด F เพื่อตรวจจังหวะ
        if (Input.GetKeyDown(skillCheckKey))
        {
            CheckTiming();
            return;
        }

        UpdateTimer();
    }

    // =========================
    // START SKILL CHECK
    // =========================

    public void StartSkillCheck()
    {
        if (IsActive || gameOver)
            return;

        if (skillCheckPanel == null ||
            cursor == null ||
            successZone == null ||
            barArea == null)
        {
            Debug.LogError(
                "SkillCheckManager: UI references are missing!"
            );
            return;
        }

        ApplyDifficulty();

        previousTimeScale = Time.timeScale;

        IsActive = true;

        timeRemaining = skillCheckDuration;
        cursorPosition = 0f;
        cursorDirection = 1f;

        // สุ่มตำแหน่งโซนสีเขียว
        zoneStart = UnityEngine.Random.Range(
            0.05f,
            0.95f - successZoneWidth
        );

        skillCheckPanel.SetActive(true);

        // หยุดการเคลื่อนไหวของเกม
        Time.timeScale = 0f;

        UpdateUI();

        Debug.Log(
            "SKILL CHECK STARTED - " + difficulty
        );
    }

    // =========================
    // CURSOR MOVEMENT
    // =========================

    private void UpdateCursor()
    {
        cursorPosition +=
            cursorDirection *
            cursorSpeed *
            Time.unscaledDeltaTime;

        // สะท้อนตัวชี้เมื่อชนขอบ
        if (cursorPosition >= 1f)
        {
            cursorPosition = 2f - cursorPosition;
            cursorDirection = -1f;
        }
        else if (cursorPosition <= 0f)
        {
            cursorPosition = -cursorPosition;
            cursorDirection = 1f;
        }

        cursorPosition = Mathf.Clamp01(cursorPosition);

        UpdateUI();
    }

    // =========================
    // TIMER
    // =========================

    private void UpdateTimer()
    {
        timeRemaining -= Time.unscaledDeltaTime;

        if (timeRemaining <= 0f)
        {
            FinishSkillCheck(false);
        }
    }

    // =========================
    // CHECK TIMING
    // =========================

    private void CheckTiming()
    {
        bool success =
            cursorPosition >= zoneStart &&
            cursorPosition <=
                zoneStart + successZoneWidth;

        FinishSkillCheck(success);
    }

    // =========================
    // UPDATE UI
    // =========================

    private void UpdateUI()
    {
        if (barArea == null ||
            cursor == null ||
            successZone == null)
            return;

        float barWidth = barArea.rect.width;

        // ตำแหน่งตัวชี้สีแดง
        cursor.anchoredPosition = new Vector2(
            cursorPosition * barWidth,
            cursor.anchoredPosition.y
        );

        // ขนาดโซนสีเขียว
        successZone.SetSizeWithCurrentAnchors(
            RectTransform.Axis.Horizontal,
            successZoneWidth * barWidth
        );

        // ตำแหน่งโซนสีเขียว
        successZone.anchoredPosition = new Vector2(
            zoneStart * barWidth,
            successZone.anchoredPosition.y
        );
    }

    // =========================
    // FINISH SKILL CHECK
    // =========================

    private void FinishSkillCheck(bool success)
    {
        if (!IsActive || gameOver)
            return;

        IsActive = false;

        if (skillCheckPanel != null)
            skillCheckPanel.SetActive(false);

        Time.timeScale = previousTimeScale;

        if (success)
        {
            Debug.Log("SKILL CHECK SUCCESS!");
            onSuccess?.Invoke();
        }
        else
        {
            Debug.Log("SKILL CHECK FAILED!");
            onFailure?.Invoke();
        }

        // ส่งผลให้ GhostAI
        OnFinished?.Invoke(success);
    }

    // =========================
    // CANCEL
    // =========================

    public void CancelSkillCheck()
    {
        if (!IsActive)
            return;

        IsActive = false;

        if (skillCheckPanel != null)
            skillCheckPanel.SetActive(false);

        Time.timeScale = previousTimeScale;

        Debug.Log("SKILL CHECK CANCELLED");
    }

    // =========================
    // GAME OVER
    // =========================

    public void CancelForGameOver()
    {
        // ป้องกัน Skill Check เปิดขึ้นมาอีก
        gameOver = true;
        IsActive = false;

        if (skillCheckPanel != null)
            skillCheckPanel.SetActive(false);

        // คงเกมไว้ในสถานะหยุด
        Time.timeScale = 0f;

        Debug.Log(
            "GAME OVER - SKILL CHECK DISABLED"
        );
    }

    // ใช้เมื่อ Restart เกมใน Scene เดิม
    public void ResetSkillCheck()
    {
        IsActive = false;
        gameOver = false;

        if (skillCheckPanel != null)
            skillCheckPanel.SetActive(false);

        Time.timeScale = 1f;
    }

    // =========================
    // TESTING
    // =========================

    [ContextMenu("TEST / Start Skill Check")]
    public void TestSkillCheck()
    {
        StartSkillCheck();
    }

    [ContextMenu("TEST / Cancel Skill Check")]
    public void TestCancel()
    {
        CancelSkillCheck();
    }

    [ContextMenu("TEST / Game Over")]
    public void TestGameOver()
    {
        CancelForGameOver();
    }

    [ContextMenu("TEST / Reset Skill Check")]
    public void TestReset()
    {
        ResetSkillCheck();
    }
}
