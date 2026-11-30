
using UnityEngine;
using TMPro;

public class QuestHUD : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private QuestManager questManager;

    [Header("Objective 1")]
    [SerializeField] private TMP_Text firstObjectiveText;
    [SerializeField] private TMP_Text firstStatusText;

    [Header("Objective 2")]
    [SerializeField] private TMP_Text secondObjectiveText;
    [SerializeField] private TMP_Text secondStatusText;

    [Header("UI")]
    [SerializeField] private GameObject questRowsRoot;

    private void Start()
    {
        if (questManager == null)
            questManager = QuestManager.Instance;

        if (questManager != null)
        {
            questManager.OnProgressChanged += Refresh;
            Refresh();
        }
    }

    private void OnDestroy()
    {
        if (questManager != null)
            questManager.OnProgressChanged -= Refresh;
    }

    public void Refresh()
    {
        if (questManager == null)
            return;

        switch (questManager.CurrentStage)
        {
            case QuestManager.QuestStage.CollectItems:

                if (questRowsRoot != null)
                    questRowsRoot.SetActive(true);

                firstObjectiveText.text =
                    "Collect Shaman Card Fragments";

                firstStatusText.text =
                    questManager.CardFragments + " / " +
                    questManager.RequiredCardFragments;

                secondObjectiveText.text = "Find the Key";

                secondStatusText.text =
                    questManager.HasKey ? "Found" : "Not Found";

                break;

            case QuestManager.QuestStage.ReachExitAndCall:

                if (questRowsRoot != null)
                    questRowsRoot.SetActive(true);

                firstObjectiveText.text = "Reach the Exit";

                firstStatusText.text =
                    questManager.HasReachedExit
                        ? "Completed"
                        : "In Progress";

                secondObjectiveText.text = "Call the Shaman";

                secondStatusText.text =
                    questManager.HasCalledShaman
                        ? "Completed"
                        : "Find the telephone";

                break;

            case QuestManager.QuestStage.Finished:

                if (questRowsRoot != null)
                    questRowsRoot.SetActive(false);

                break;
        }
    }
}
