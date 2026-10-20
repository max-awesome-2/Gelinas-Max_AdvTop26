using UnityEngine;
using UnityEngine.InputSystem;

public class RuntimeGraphParserTest : MonoBehaviour
{
    public HCGraph graph;

    void Update()
    {
        if (Keyboard.current.spaceKey.wasPressedThisFrame)
        {
            StartCoroutine(RuntimeGraphParser.ProcessGraph(graph, null));
        }
    }
}
