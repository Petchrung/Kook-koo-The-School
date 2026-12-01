
using UnityEngine;

public class ItemPickup : MonoBehaviour
{
    public enum QuestItemType
    {
        None,
        ShamanCard,
        Key
    }

    [Header("Quest Item")]
    public QuestItemType itemType = QuestItemType.None;

    [Header("Pickup Settings")]
    public float pickupDistance = 2f;
    public float holdDuration = 1.5f;
    public KeyCode pickupKey = KeyCode.E;

    [Header("Progress Bar")]
    public float barWidth = 250f;
    public float barHeight = 20f;

    private Transform player;
    private float holdTimer = 0f;
    private bool isCollected = false;

    private void Start()
    {
        GameObject playerObject =
            GameObject.FindGameObjectWithTag("Player");

        if (playerObject != null)
            player = playerObject.transform;
    }

    private void Update()
    {
        if (isCollected || player == null)
            return;

        float distance = Vector3.Distance(
            player.position,
            transform.position
        );

        bool playerNearby = distance <= pickupDistance;

        if (!playerNearby)
        {
            holdTimer = 0f;
            return;
        }

        if (Input.GetKey(pickupKey))
        {
            holdTimer += Time.deltaTime;

            if (holdTimer >= holdDuration)
                PickUpItem();
        }
        else
        {
            holdTimer = 0f;
        }
    }

    private void PickUpItem()
    {
        if (isCollected)
            return;

        isCollected = true;

        if (QuestManager.Instance != null)
        {
            switch (itemType)
            {
                case QuestItemType.ShamanCard:
                    QuestManager.Instance.ReportItemCollected("ShamanCard");
                    break;

                case QuestItemType.Key:
                    QuestManager.Instance.ReportItemCollected("Key");
                    break;
            }
        }
        else
        {
            Debug.LogWarning("ItemPickup: QuestManager not found!");
        }

        if (ItemPickupUI.Instance != null)
            ItemPickupUI.Instance.ShowMessage("ได้รับไอเทมแล้ว!");

        Debug.Log("Item Collected: " + itemType);

        Destroy(gameObject);
    }

    private void OnGUI()
    {
        if (isCollected || player == null)
            return;

        float distance = Vector3.Distance(
            player.position,
            transform.position
        );

        if (distance > pickupDistance)
            return;

        GUIStyle textStyle = new GUIStyle
        {
            fontSize = 22,
            fontStyle = FontStyle.Bold,
            alignment = TextAnchor.MiddleCenter
        };

        textStyle.normal.textColor = Color.white;

        GUI.Label(
            new Rect(
                Screen.width / 2f - 200f,
                Screen.height - 180f,
                400f,
                40f
            ),
            "กด E ค้าง เพื่อเก็บไอเทม",
            textStyle
        );

        float progress = Mathf.Clamp01(
            holdTimer / Mathf.Max(0.01f, holdDuration)
        );

        float x = Screen.width / 2f - barWidth / 2f;
        float y = Screen.height - 130f;

        GUI.color = Color.black;
        GUI.DrawTexture(
            new Rect(x, y, barWidth, barHeight),
            Texture2D.whiteTexture
        );

        GUI.color = Color.green;
        GUI.DrawTexture(
            new Rect(
                x + 2f,
                y + 2f,
                (barWidth - 4f) * progress,
                barHeight - 4f
            ),
            Texture2D.whiteTexture
        );

        GUI.color = Color.white;
    }
}