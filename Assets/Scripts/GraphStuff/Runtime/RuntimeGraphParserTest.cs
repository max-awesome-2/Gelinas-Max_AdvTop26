using UnityEngine;
using UnityEngine.InputSystem;

public class RuntimeGraphParserTest : MonoBehaviour
{
    public TestGraph graph;

    void Update()
    {
        if (Keyboard.current.spaceKey.wasPressedThisFrame)
        {
            StartCoroutine(RuntimeGraphProcessor.ProcessGraph(graph, null));
        }
    }
}
