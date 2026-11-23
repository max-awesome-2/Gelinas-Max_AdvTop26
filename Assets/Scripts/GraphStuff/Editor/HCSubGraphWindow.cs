using GraphProcessor;
using UnityEditor;
using UnityEditor.Callbacks;
using UnityEngine;

public class HCSubGraphWindow : SubGraphWindow
{
    /// <summary>
    /// I guess we can just put this in here. I'm crazy! I'm the joker, baby!
    /// </summary>
    /// <returns></returns>
    public static HCSubGraphWindow Open()
    {
        var graphWindow = GetWindow<HCSubGraphWindow>("Uhhh,", true, typeof(SceneView));

        graphWindow.Show();

        return graphWindow;
    }

    protected override void InitializeWindow(BaseGraph graph)
    {
        base.InitializeWindow(graph);

        titleContent = new GUIContent(graph.name);

    }

}
