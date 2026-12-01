
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class MouseSensitivitySettings : MonoBehaviour
{
    [Header("UI")]
    [SerializeField] private Slider sensitivitySlider;
    [SerializeField] private TMP_Text valueText;

    private const string SensitivityKey = "MouseSensitivity";

    public static float CurrentSensitivity { get; private set; } = 1f;

    private void Awake()
    {
        CurrentSensitivity = PlayerPrefs.GetFloat(SensitivityKey, 1f);

        if (sensitivitySlider != null)
        {
            sensitivitySlider.SetValueWithoutNotify(CurrentSensitivity);
            sensitivitySlider.onValueChanged.AddListener(SetSensitivity);
        }

        UpdateValueText(CurrentSensitivity);
    }

    public void SetSensitivity(float value)
    {
        CurrentSensitivity = value;

        PlayerPrefs.SetFloat(SensitivityKey, value);
        PlayerPrefs.Save();

        UpdateValueText(value);
    }

    public void ResetSensitivity()
    {
        if (sensitivitySlider != null)
            sensitivitySlider.value = 1f;
        else
            SetSensitivity(1f);
    }

    private void UpdateValueText(float value)
    {
        if (valueText != null)
            valueText.text = value.ToString("0.00") + "x";
    }

    private void OnDestroy()
    {
        if (sensitivitySlider != null)
            sensitivitySlider.onValueChanged.RemoveListener(SetSensitivity);
    }
}
