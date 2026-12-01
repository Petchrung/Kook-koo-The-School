
using UnityEngine;

public class FlashlightController : MonoBehaviour
{
    [Header("Flashlight Settings")]
    public Light flashlightLight;

    private bool isOn = true;

    
    // BATTERY SYSTEM (ระบบพลังงาน)
    
    // public float maxBattery = 100f;
    // public float currentBattery = 100f;
    // public float batteryDrainPerSecond = 1f;

    
    // BATTERY PICKUP (ระบบเก็บถ่าน)
    

    // public float batteryPickupAmount = 30f;

    
    // BATTERY DRAIN (ระบบลดพลังงาน)
    

    // void DrainBattery()
    // {
    //     currentBattery -= batteryDrainPerSecond * Time.deltaTime;
    // }

    void Start()
    {
        UpdateFlashlight();
    }

    void Update()
    {
        // กด F เพื่อเปิด / ปิดไฟฉาย
        if (Input.GetKeyDown(KeyCode.F))
        {
            isOn = !isOn;
            UpdateFlashlight();
        }
    }

    void UpdateFlashlight()
    {
        if (flashlightLight != null)
        {
            flashlightLight.enabled = isOn;
        }
    }
}
