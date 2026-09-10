using UnityEngine;
using UnityEditor;
using Unity.GraphToolkit.Editor;

// referenced code from https://www.youtube.com/watch?v=Spa8au6cOmo

[System.Serializable]
[Graph(assetExtension)]
public class TestNodeGraph : Graph
{

    private const string assetExtension = "nodegraph"; 

    // right-click -> create path to make a new graph
    [MenuItem("Assets/Create/Test Graph", false)]

    private static void CreateAssetFile()
    {
        GraphDatabase.PromptInProjectBrowserToCreateNewAsset<TestNodeGraph>();
    }


}
