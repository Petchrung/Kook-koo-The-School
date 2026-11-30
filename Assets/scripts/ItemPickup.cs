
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
    public float holdDuration = 1.5f;
    public KeyCode pickupKey = KeyCode.E;

    [Header("Progress Bar")]
    public float barWidth = 250f;
    public float barHeight = 20f;

    private bool playerNearby = false;
    private float holdTimer = 0f;
    private bool isCollected = false;

    void Update()
    {
        if (isCollected)
            return;

        if (!playerNearby)
        {
            holdTimer = 0f;
            return;
        }

        if (Input.GetKey(pickupKey))
        {
            holdTimer += Time.deltaTime;

            if (holdTimer >= holdDuration)
            {
                PickUpItem();
            }
        }
        else
        {
            holdTimer = 0f;
        }
    }

    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            playerNearby = true;
        }
    }

    void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            playerNearby = false;
            holdTimer = 0f;
        }
    }

    void PickUpItem()
    {
        if (isCollected)
            return;

        isCollected = true;

        // อัปเดต Quest Manager
        if (QuestManager.Instance != null)
        {
            switch (itemType)
            {
                case QuestItemType.ShamanCard:
                    QuestManager.Instance.ReportItemCollected(
                        "ShamanCard"
                    );
                    break;

                case QuestItemType.Key:
                    QuestManager.Instance.ReportItemCollected(
                        "Key"
                    );
                    break;
            }
        }
        else
        {
            Debug.LogWarning(
                "ItemPickup: QuestManager not found!"
            );
        }

        // แจ้งเตือนเมื่อเก็บสำเร็จ
        if (ItemPickupUI.Instance != null)
        {
            ItemPickupUI.Instance.ShowMessage(
                "ได้รับไอเทมแล้ว!"
            );
        }

        Debug.Log("Item Collected: " + itemType);

        // ลบไอเทมออกจาก Scene
        Destroy(gameObject);
    }

    void OnGUI()
    {
        if (!playerNearby || isCollected)
            return;

        GUIStyle textStyle = new GUIStyle();
        textStyle.fontSize = 22;
        textStyle.fontStyle = FontStyle.Bold;
        textStyle.normal.textColor = Color.white;
        textStyle.alignment = TextAnchor.MiddleCenter;

        GUI.Label(
            new Rect(
                Screen.width / 2 - 200,
                Screen.height - 180,
                400,
                40
            ),
            "กด E ค้าง เพื่อเก็บไอเทม",
            textStyle
        );

        float progress = Mathf.Clamp01(
            holdTimer / Mathf.Max(0.01f, holdDuration)
        );

        float x = Screen.width / 2 - barWidth / 2;
        float y = Screen.height - 130;

        GUI.color = Color.black;

        GUI.DrawTexture(
            new Rect(x, y, barWidth, barHeight),
            Texture2D.whiteTexture
        );

        GUI.color = Color.green;

        GUI.DrawTexture(
            new Rect(
                x + 2,
                y + 2,
                (barWidth - 4) * progress,
                barHeight - 4
            ),
            Texture2D.whiteTexture
        );

        GUI.color = Color.white;
    }
}
