using UnityEngine;

[CreateAssetMenu(fileName = "Menu", menuName = "Scriptable Objects/Menu")]
public class Menu : ScriptableObject
{
    public string menuTitle = "Menu";
    public string menuSubtitle = "So many choices...";
    public MenuOption[] options;
}
