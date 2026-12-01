
using UnityEngine;

public class ItemPickupUI : MonoBehaviour
{
    public static ItemPickupUI Instance;

    private string message = "";
    private float messageTimer = 0f;

    void Awake()
    {
        Instance = this;
    }

    void Update()
    {
        if (messageTimer > 0)
        {
            messageTimer -= Time.deltaTime;
        }
        else
        {
            message = "";
        }
    }

    public void ShowMessage(string newMessage)
    {
        message = newMessage;
        messageTimer = 2f;
    }

    void OnGUI()
    {
        if (messageTimer > 0)
        {
            GUIStyle style = new GUIStyle();
            style.fontSize = 28;
            style.fontStyle = FontStyle.Bold;
            style.normal.textColor = Color.green;
            style.alignment = TextAnchor.MiddleCenter;

            GUI.Label(
                new Rect(
                    Screen.width / 2 - 200,
                    Screen.height / 2 + 100,
                    400,
                    60
                ),
                message,
                style
            );
        }
    }
}