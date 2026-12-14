using UnityEngine;
using UnityEngine.Audio;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.Controls;
using static UnityEngine.InputSystem.InputActionRebindingExtensions;
using TMPro;
using UnityEngine.Events;
using Unity.VisualScripting;
using static UnityEngine.Rendering.DebugUI;
using System;

public class SettingsManager : MonoBehaviour
{
#   region Singleton

    public static SettingsManager instance;

    void Awake()
    {
         instance = this;
    }

    #endregion


    [Header("Input References")]
    [SerializeField] PlayerInput playerInput;
    [SerializeField] InputActionAsset inputAsset;

    [Header("Sound Settings")]
    [SerializeField] AudioMixer masterMixer;
    [SerializeField] float defaultMusicVolume = 0.5f;
    [SerializeField] float defaultSoundVolume = 0.5f;

    [Header("Rebind Popup Window")]
    [SerializeField] GameObject rebindWindowParent;
    [SerializeField] TextMeshProUGUI rebindActionLabel, rebindTimeoutLabel;
    [SerializeField] float rebindTimeoutTime = 5f;
    private float rebindTimer;
    private RebindingOperation activeRebind;

    [Header("Rebindable Actions")]
    [SerializeField] InputActionReference[] actionRefs;

    public UnityEvent onBindingChanged;


    void Start()
    {
        // TODO: load initial settings + keybinds from config file
        SetFloatAttribute(SettingsAttributeFloat.MasterVolume, 0.8f);
        SetFloatAttribute(SettingsAttributeFloat.MusicVolume, 1f);
        SetFloatAttribute(SettingsAttributeFloat.SoundVolume, 1f);


        // until we're able to SWAP bindings, do this at the start
        inputAsset.RemoveAllBindingOverrides();
    }

    #region Rebinding

    public void InitiateRebind(KeybindMenuOptionInstance rebindOption)
    {
        var action = rebindOption.option.keybind.action;
        SetActionsEnabled(false);

        string controlScheme = playerInput.currentControlScheme;

        int bindingIndex = controlScheme == "Keyboard&Mouse" ? 0 : 1;

        string oldBinding = action.bindings[bindingIndex].effectivePath;

        // set rebind timer
        rebindTimer = Time.unscaledTime + rebindTimeoutTime;

        var rebind = new RebindingOperation()
            .WithAction(action)
            .WithExpectedControlType<ButtonControl>()
            .WithBindingGroup(controlScheme)
            .WithTargetBinding(bindingIndex)
            .WithControlsExcluding("<Keyboard>/w")
            .WithControlsExcluding("<Keyboard>/a")
            .WithControlsExcluding("<Keyboard>/s")
            .WithControlsExcluding("<Keyboard>/d")
            .OnMatchWaitForAnother(0.05f)
            //.WithCancelingThrough(controlScheme == "Keyboard&Mouse" ? "<Keyboard>/escape" : "<Gamepad>/start")
            .WithTimeout(rebindTimeoutTime);

        // bactivate window
        activeRebind = rebind;
        rebindActionLabel.text = $"[{action.name}]";
        rebindWindowParent.SetActive(true);
            
        
        rebind.OnApplyBinding((RebindingOperation rebind, string newBinding) =>
        {
            print($"control {rebind.action} rebound to " + newBinding);

            TrySwapBindings(newBinding, oldBinding, bindingIndex, controlScheme);

            action.ApplyBindingOverride(new InputBinding { overridePath = newBinding, groups = controlScheme});

            onBindingChanged?.Invoke();

            rebind.action.Enable();
            rebind.Dispose(); 
        });
        

        rebind.OnCancel((RebindingOperation rebind) =>
        {
            //print($"control {rebind.action} rebinding cancelled.");

            activeRebind = null;
            rebindWindowParent.SetActive(false);

            rebind.Dispose();
            SetActionsEnabled(true);

        });

        rebind.OnComplete((RebindingOperation rebind) =>
        {
            //print($"control {rebind.action} rebinding completed.");

            activeRebind = null;
            rebindWindowParent.SetActive(false);

            onBindingChanged?.Invoke();

            rebind.Dispose();
            SetActionsEnabled(true);

        });

        rebind.Start();
    }

    /// <summary>
    /// Called after a control is rebound - ensures that no two controls have the same binding.
    /// </summary>
    private void TrySwapBindings(string newBinding, string oldBinding, int bindingIndex, string controlScheme)
    {
        bool swapMade = false;

        foreach (InputActionReference actionRef in actionRefs)
        {
            string path = actionRef.action.bindings[bindingIndex].effectivePath;

            if (path.Equals(newBinding))
            {
                // swap with the old binding
                actionRef.action.ApplyBindingOverride(new InputBinding { overridePath = oldBinding, groups = controlScheme });
                swapMade = true;
                break;
            }
        }

        if (swapMade)
        {
            onBindingChanged?.Invoke();
        }
    }

    private void SetActionsEnabled(bool enabled)
    {
        foreach (InputActionReference actionRef in actionRefs)
        {
            if (enabled) actionRef.action.Enable();
            else actionRef.action.Disable();
        }
    }

    public void ResetAllBindings()
    {
        inputAsset.RemoveAllBindingOverrides();
        onBindingChanged?.Invoke();
    }

    #endregion

    private void Update()
    {
        // if a rebind is active, update timer text
        if (activeRebind != null)
        {
            int rebindTimeSeconds = Mathf.CeilToInt(rebindTimer - Time.unscaledTime);

            rebindTimeoutLabel.text = $"Cancelling in {rebindTimeSeconds}...";
        }
    }

    public float GetFloatValue(SettingsAttributeFloat attribute)
    {
        // TODO: load these from a config file later.
        if (attribute == SettingsAttributeFloat.MasterVolume)
        {
            masterMixer.GetFloat("MasterVolume", out float val);
            return Mathf.Pow(10, val / 20f);
            // TODO: also save this somewhere?
        }
        else if (attribute == SettingsAttributeFloat.MusicVolume)
        {
            masterMixer.GetFloat("MusicVolume", out float val);
            return Mathf.Pow(10, val / 20f);
        }
        else if (attribute == SettingsAttributeFloat.SoundVolume)
        {
            masterMixer.GetFloat("SoundVolume", out float val);
            return Mathf.Pow(10, val / 20f);
        }

        Debug.LogWarning($"No initial value has been set up for attribute '{attribute}' - returning 0.");
        return 0;
    }

    public void SetFloatAttribute(SettingsAttributeFloat attribute, float value)
    {
        if (attribute == SettingsAttributeFloat.MasterVolume)
        {
            value = Mathf.Max(0.01f, value);
            masterMixer.SetFloat("MasterVolume", Mathf.Log10(value) * 20);
            // TODO: also save this somewhere?
        }
        else if (attribute == SettingsAttributeFloat.MusicVolume)
        {
            value = Mathf.Max(0.01f, value);
            masterMixer.SetFloat("MusicVolume", Mathf.Log10(value) * 20);
        }
        else if (attribute == SettingsAttributeFloat.SoundVolume)
        {
            value = Mathf.Max(0.01f, value);
            masterMixer.SetFloat("SoundVolume", Mathf.Log10(value) * 20);
        }
    }

}

/// <summary>
/// All the settings that are defined with a single float value (e.g. master volume).
/// </summary>
public enum SettingsAttributeFloat
{
    None, MasterVolume, MusicVolume, SoundVolume
}
