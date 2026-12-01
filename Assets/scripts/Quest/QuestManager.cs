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
    [SerializeField, Min(1)] private int requiredCardFragments = 5;

    [Header("Ending Event")]
    public UnityEvent onEndingRequested;

    public event Action OnProgressChanged;

    public QuestStage CurrentStage { get; private set; }
    public int CardFragments { get; private set; }
    public int RequiredCardFragments => Mathf.Max(1, requiredCardFragments);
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
        HasReachedExit = false;
        HasCalledShaman = false;
        NotifyChanged();
    }

    // Called after holding E to successfully collect an item.
    public void ReportItemCollected(string itemId)
    {
        if (CurrentStage != QuestStage.CollectItems)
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

        // Stage 2 starts only after BOTH stage 1 quests are completed.
        if (CardFragments >= RequiredCardFragments && HasKey)
        {
            CurrentStage = QuestStage.ReachExitAndCall;
            Debug.Log("Quest stage 2 unlocked: Reach the Exit + Call the Shaman");
        }

        NotifyChanged();
    }

    // Called by the exit area's trigger.
    public void ReportExitReached()
    {
        if (CurrentStage != QuestStage.ReachExitAndCall || HasReachedExit)
            return;

        HasReachedExit = true;
        CheckFinalQuests();
    }

    // Called AFTER the player finishes interacting with the phone.
    public void ReportShamanCalled()
    {
        if (CurrentStage != QuestStage.ReachExitAndCall ||
            !HasReachedExit || HasCalledShaman)
            return;

        HasCalledShaman = true;
        CheckFinalQuests();
    }

    private void CheckFinalQuests()
    {
        if (HasReachedExit && HasCalledShaman)
        {
            CurrentStage = QuestStage.Finished;
            NotifyChanged();
            Debug.Log("ALL QUESTS COMPLETED - REQUEST ENDING");
            // Ending controller must play Ending first, then Jump Scare.
            onEndingRequested?.Invoke();
            return;
        }

        NotifyChanged();
    }

    private void NotifyChanged()
    {
        OnProgressChanged?.Invoke();
    }

    // Optional inspector testing (only during Play mode).
    [ContextMenu("TEST / Collect Shaman Card")]
    private void TestCollectCard() => ReportItemCollected("ShamanCard");

    [ContextMenu("TEST / Collect Key")]
    private void TestCollectKey() => ReportItemCollected("Key");

    [ContextMenu("TEST / Reach Exit")]
    private void TestReachExit() => ReportExitReached();

    [ContextMenu("TEST / Call Shaman")]
    private void TestCallShaman() => ReportShamanCalled();

    [ContextMenu("TEST / Reset Quests")]
    private void TestResetQuests() => ResetQuests();
}