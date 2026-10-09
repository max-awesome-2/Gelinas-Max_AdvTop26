using GraphProcessor;
using UnityEditor;
using UnityEditor.Callbacks;
using UnityEngine;

public class TestSubGraphWindow : SubGraphWindow
{
    /// <summary>
    /// I guess we can just put this in here. I'm crazy! I'm the joker, baby!
    /// </summary>
    /// <returns></returns>
    public static TestSubGraphWindow Open()
    {
        var graphWindow = GetWindow<TestSubGraphWindow>("Uhhh,", true, typeof(SceneView));

        graphWindow.Show();

        return graphWindow;
    }

}
