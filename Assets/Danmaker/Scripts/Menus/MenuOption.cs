using UnityEngine;
using UnityEngine.InputSystem;

[System.Serializable]
public class MenuOption
{
    public string displayName = "Option";
    public string description = "This, too, is an option...";

    public MenuOptionAction action = MenuOptionAction.SubMenu;
    public Menu subMenu;

    [Header("Settings (Leave blank if this is not a settings option)")]
    public SettingsAttributeFloat floatAttribute;

    public InputActionReference keybind;

}

/// <summary>
/// An enum containing all the different possible actions a menu element can perform when you select it.
/// </summary>
public enum MenuOptionAction
{
    SubMenu, ExitToTitle, ReturnToGame, Slider, Keybind, ResetKeybinds, StartGame, ExitGame, UseContinue, StartFromBeginning
}
