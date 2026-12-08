using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class SliderMenuOptionInstance : MenuOptionInstance
{
    [Header("Additional References - Slider")]
    [SerializeField] Slider slider;
    [SerializeField] TextMeshProUGUI valueText;
    
    public override void Init(MenuOption op)
    {
        base.Init(op);

        // get initial slider value from settings manager
        SetSliderValue(SettingsManager.instance.GetFloatValue(option.floatAttribute), false);
    }

    public void ReceiveSliderInput(float input)
    {
        float val = Mathf.Clamp01(slider.value + input);

        SetSliderValue(val);
    }

    private void SetSliderValue(float val, bool updateSettings = true)
    {
        slider.SetValueWithoutNotify(val);

        valueText.text = Mathf.Round(val * 100).ToString() + "%";

        if (updateSettings)
        {
            SettingsManager.instance.SetFloatAttribute(option.floatAttribute, val);
        }
    }
}
