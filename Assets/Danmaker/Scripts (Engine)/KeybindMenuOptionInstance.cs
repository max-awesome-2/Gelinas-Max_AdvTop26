using TMPro;
using Unity.VisualScripting;
using UnityEngine;
using static UnityEngine.InputSystem.InputActionRebindingExtensions;

public class KeybindMenuOptionInstance : MenuOptionInstance
{
    [Header("Additional References - Keybind")]
    [SerializeField] TextMeshProUGUI bindingText;

    [Header("Animation Params")]
    [SerializeField] float textBounceTime = 0.2f;
    [SerializeField] float textBounceMaxSize = 1.25f;

    private string lastBindingText = "";

    public override void Init(MenuOption op)
    {
        base.Init(op);

        // get initial binding
        ResetBindingText();

        SettingsManager.instance.onBindingChanged.AddListener(ResetBindingText);
    }

    public override void OnDismiss()
    {
        base.OnDismiss();

        SettingsManager.instance.onBindingChanged.RemoveListener(ResetBindingText);

    }

    public void ResetBindingText()
    {
        bindingText.text = option.keybind.action.GetBindingDisplayString();

        // if the binding has changed:
        if (bindingText.text != lastBindingText && lastBindingText != "")
        {
            LeanTween.cancel(bindingText.gameObject);
            // bounce size of the binding text
            LeanTween.value(textBounceMaxSize, 1, textBounceTime).setOnUpdate((float val) =>
            {
                bindingText.transform.localScale = Vector3.one * val;
            }).setIgnoreTimeScale(true).setEaseOutQuad();
        }

        lastBindingText = bindingText.text;
    }
}
