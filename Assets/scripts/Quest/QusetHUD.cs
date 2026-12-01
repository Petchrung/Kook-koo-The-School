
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

                if (firstObjectiveText != null)
                    firstObjectiveText.text =
                        "Collect Shaman Card Fragments";

                if (firstStatusText != null)
                    firstStatusText.text =
                        questManager.CardFragments + " / " +
                        questManager.RequiredCardFragments;

                if (secondObjectiveText != null)
                    secondObjectiveText.text = "Find the Key";

                if (secondStatusText != null)
                    secondStatusText.text =
                        questManager.HasKey ? "Found" : "Not Found";

                break;

            case QuestManager.QuestStage.Finished:

                if (questRowsRoot != null)
                    questRowsRoot.SetActive(false);

                break;

            default:

                // Exit and Shaman objective

                if (questRowsRoot != null)
                    questRowsRoot.SetActive(true);

                if (firstObjectiveText != null)
                    firstObjectiveText.text = "Reach the Exit";

                if (firstStatusText != null)
                    firstStatusText.text = "In Progress";

                if (secondObjectiveText != null)
                    secondObjectiveText.text = "Call the Shaman";

                if (secondStatusText != null)
                    secondStatusText.text = "Find the telephone";

                break;
        }
    }
}