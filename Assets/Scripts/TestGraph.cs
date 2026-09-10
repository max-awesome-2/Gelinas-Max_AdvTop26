using GraphProcessor;
using UnityEditor;
using UnityEditor.Callbacks;
using UnityEngine;

[CreateAssetMenu(menuName = "Graphs/Test Graph", fileName = "Test Graph")]
[System.Serializable]
public class TestGraph : BaseGraph
{
    [OnOpenAsset]
    public static bool Test(int instanceID, int line)
    {
        Debug.Log("huh?");

        return true;
    }
}
