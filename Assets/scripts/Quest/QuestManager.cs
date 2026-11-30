
using System;
using UnityEngine;
using UnityEngine.Events;

public class QuestManager : MonoBehaviour
{
    public static QuestManager Instance { get; private set; }

    public enum QuestStage
    {
        CollectItems,
        ReachExitAndCall,
        Finished
    }

    [Header("Quest Settings")]
    [SerializeField] private int requiredCardFragments = 5;

    [Header("Ending Event")]
    public UnityEvent onEndingRequested;

    public event Action OnProgressChanged;

    public QuestStage CurrentStage { get; private set; }

    public int CardFragments { get; private set; }
    public int RequiredCardFragments => requiredCardFragments;

    public bool HasKey { get; private set; }
    public bool HasReachedExit { get; private set; }
    public bool HasCalledShaman { get; private set; }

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

    public void ResetQuests()
    {
        CurrentStage = QuestStage.CollectItems;

        CardFragments = 0;
        HasKey = false;
        HasReachedExit = false;
        HasCalledShaman = false;

        NotifyChanged();
    }

    // เมื่อผู้เล่นเก็บไอเทม
    public void ReportItemCollected(string itemId)
    {
        if (CurrentStage != QuestStage.CollectItems)
            return;

        if (itemId == "ShamanCard")
        {
            CardFragments = Mathf.Min(
                CardFragments + 1,
                requiredCardFragments
            );
        }
        else if (itemId == "Key")
        {
            HasKey = true;
        }

        if (CardFragments >= requiredCardFragments && HasKey)
        {
            CurrentStage = QuestStage.ReachExitAndCall;
        }

        NotifyChanged();
    }

    // เมื่อผู้เล่นถึงทางออก
    public void ReportExitReached()
    {
        if (CurrentStage != QuestStage.ReachExitAndCall)
            return;

        HasReachedExit = true;
        CheckFinalQuests();
    }

    // เมื่อผู้เล่นโทรหาหมอผี
    public void ReportShamanCalled()
    {
        if (CurrentStage != QuestStage.ReachExitAndCall)
            return;

        if (!HasReachedExit)
            return;

        HasCalledShaman = true;
        CheckFinalQuests();
    }

    private void CheckFinalQuests()
    {
        NotifyChanged();

        if (HasReachedExit && HasCalledShaman)
        {
            CurrentStage = QuestStage.Finished;

            NotifyChanged();

            Debug.Log("ALL QUESTS COMPLETED!");

            // เรียก Ending ก่อน
            onEndingRequested?.Invoke();
        }
    }

    private void NotifyChanged()
    {
        OnProgressChanged?.Invoke();
    }

    [ContextMenu("TEST / Collect Shaman Card")]
    public void TestCollectCard()
    {
        ReportItemCollected("ShamanCard");
    }

    [ContextMenu("TEST / Collect Key")]
    public void TestCollectKey()
    {
        ReportItemCollected("Key");
    }

    [ContextMenu("TEST / Reach Exit")]
    public void TestReachExit()
    {
        ReportExitReached();
    }

    [ContextMenu("TEST / Call Shaman")]
    public void TestCallShaman()
    {
        ReportShamanCalled();
    }

    [ContextMenu("TEST / Reset Quests")]
    public void TestResetQuests()
    {
        ResetQuests();
    }

}
