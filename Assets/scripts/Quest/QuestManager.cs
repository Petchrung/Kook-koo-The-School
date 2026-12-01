
using System;
using UnityEngine;
using UnityEngine.Events;

public class QuestManager : MonoBehaviour
{
    public static QuestManager Instance { get; private set; }

    public enum QuestStage
    {
        CollectItems,
        Finished
    }

    [Header("Quest Settings")]
    [SerializeField, Min(1)] private int requiredCardFragments = 5;

    [Header("Ending Event")]
    public UnityEvent onEndingRequested;

    public event Action OnProgressChanged;

    public QuestStage CurrentStage { get; private set; }
    public int CardFragments { get; private set; }
    public int RequiredCardFragments => Mathf.Max(1, requiredCardFragments);
    public bool HasKey { get; private set; }

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        ResetQuests();
    }

    private void OnDestroy()
    {
        if (Instance == this)
            Instance = null;
    }

    public void ResetQuests()
    {
        CurrentStage = QuestStage.CollectItems;
        CardFragments = 0;
        HasKey = false;

        NotifyChanged();
    }

    // เรียกเมื่อผู้เล่นเก็บไอเทมสำเร็จ
    public void ReportItemCollected(string itemId)
    {
        if (CurrentStage == QuestStage.Finished)
            return;

        bool changed = false;

        if (itemId == "ShamanCard" && CardFragments < RequiredCardFragments)
        {
            CardFragments++;
            changed = true;
        }
        else if (itemId == "Key" && !HasKey)
        {
            HasKey = true;
            changed = true;
        }

        if (!changed)
            return;

        NotifyChanged();

        // เมื่อเก็บของครบทั้งหมด ให้จบเกมทันที
        if (CardFragments >= RequiredCardFragments && HasKey)
        {
            FinishQuest();
        }
    }

    private void FinishQuest()
    {
        if (CurrentStage == QuestStage.Finished)
            return;

        CurrentStage = QuestStage.Finished;

        NotifyChanged();

        Debug.Log("ALL ITEMS COLLECTED - GAME COMPLETED!");

        onEndingRequested?.Invoke();
    }

    private void NotifyChanged()
    {
        OnProgressChanged?.Invoke();
    }

    [ContextMenu("TEST / Collect Shaman Card")]
    private void TestCollectCard() => ReportItemCollected("ShamanCard");

    [ContextMenu("TEST / Collect Key")]
    private void TestCollectKey() => ReportItemCollected("Key");

    [ContextMenu("TEST / Reset Quests")]
    private void TestResetQuests() => ResetQuests();
}