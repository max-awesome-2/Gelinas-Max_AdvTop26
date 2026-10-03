using Unity.VisualScripting;
using UnityEditor;
using UnityEditor.UIElements;
using UnityEngine;
using UnityEngine.UIElements;

[CustomEditor(typeof(Spawner))]
public class Spawner_Inspector : Editor
{
    public override void OnInspectorGUI()
    {
        base.OnInspectorGUI();

        GUIStyle wrapStyle = new GUIStyle(GUI.skin.label)
        {
            wordWrap = true
        };

        GUILayout.Label($"Press this button to regenerate the {Spawner.ENTITY_TYPES_ENUM_NAME} enum - it will regenerate with one entry for each pool that starts with the word 'Entity'.", wrapStyle);
        GUILayout.Label("Ensure that pool names contain only alphanumeric characters - no spaces or special characters - or they won't be included in the enum!", wrapStyle);

        if (GUILayout.Button($"Regenerate {Spawner.ENTITY_TYPES_ENUM_NAME} Enum"))
        {
            Spawner s = (Spawner)target;

            s.RegenerateEnum();
        }
    }
}
