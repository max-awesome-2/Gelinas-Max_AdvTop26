using UnityEngine;
using UnityEditor;
using GraphProcessor;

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

    protected override void InitializeWindow(BaseGraph graph)
    {
        // Set the window title
        titleContent = new GUIContent("Test Graph");

        // Here you can use the default BaseGraphView or a custom one (see section below)
        var graphView = new BaseGraphView(this);

        rootView.Add(graphView);
    }
}