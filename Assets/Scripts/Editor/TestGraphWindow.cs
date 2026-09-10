using GraphProcessor;
using UnityEditor;
using UnityEditor.Callbacks;
using UnityEngine;

// Code taken from https://github.com/alelievr/NodeGraphProcessor/wiki/Graph-Window-API
public class TestGraphWindow : BaseGraphWindow
{
    // Add the window in the editor menu
    [MenuItem("Window/Test Graph")]
    public static BaseGraphWindow Open()
    {
        var graphWindow = GetWindow<TestGraphWindow>();

        graphWindow.Show();

        return graphWindow;
    }

    [OnOpenAsset]
    public static bool Test(int instanceID, int line)
    {
        // intercept the asset open action, and if the asset is a TestGraph, open an editor window for it
        Object asset = EditorUtility.EntityIdToObject(instanceID);

        if (asset is TestGraph)
        {
            // create a window instance, initialize the resulting window instance with the graph
            Open().InitializeGraph((TestGraph)asset);
        }

        return true;
    }

    protected override void InitializeWindow(BaseGraph graph)
    {
        // Set the window title
        titleContent = new GUIContent("Test Graph");

        // Here you can use the default BaseGraphView or a custom one (see section below)
        var graphView = new BaseGraphView(this);

        rootView.Add(graphView);

    }
}