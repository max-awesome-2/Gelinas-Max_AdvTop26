using GraphProcessor;
using UnityEditor;
using UnityEditor.Callbacks;
using UnityEngine;

// Code taken from https://github.com/alelievr/NodeGraphProcessor/wiki/Graph-Window-API
public class TestGraphWindow : BaseGraphWindow
{
    // Add the window in the editor menu
    //[MenuItem("Window/Test Graph")]
    public static BaseGraphWindow Open()
    {
        var graphWindow = GetWindow<TestGraphWindow>("Uhhh,", true, typeof(SceneView));

        graphWindow.Show();

        return graphWindow;
    }

    [OnOpenAsset]
    public static bool OnOpenAsset(int instanceID, int line)
    {

        // intercept the asset open action, and if the asset is a TestGraph, open an editor window for it
        Object asset = EditorUtility.EntityIdToObject(instanceID);

        if (asset is TestGraph)
        {
            // create a window instance, initialize the resulting window instance with the graph
            Open().InitializeGraph((TestGraph)asset);
        }

        else if (asset is TestSubGraph testSubGraph)
        {
            testSubGraph.Initialize();
            // create a window instance, initialize the resulting window instance with the graph
            TestSubGraphWindow.Open().InitializeGraph(testSubGraph);
        }

        return true;
    }

    protected override void InitializeWindow(BaseGraph graph)
    {

        Debug.Log("window initialized: " + graph.name);
        if (graphView != null)
        {
            Debug.Log("GRAPH EXISTS - NEW GRAPH OPENED!");
        } else
        {
            Debug.Log("No graph - OPENING FRESH");
        }

        // Set the window title
        titleContent = new GUIContent("Test Graph");

        // add custom toolbar view
        graphView = new TestGraphToolbarGraphView(this); // not sure what the role of a custom toolbar graph view might be as it's empty in the example
        graphView.Add(new TestGraphToolbarView(graphView));

       

        rootView.Add(graphView);

    }

    /// <summary>
    /// Called when a graph is closed. All related cleanup (e.g. closing preview scene) should go in here.
    /// </summary>
    private void GraphCleanup()
    {
        if (graphView != null)
        {
            // pass the cleanup call to our graphView, which passes it to all nested pinned elements (e.g. the preview window)
            graphView.DoCleanup();
        }
    }

    protected override void OnDisable()
    {
        base.OnDisable();


        // notify graph view that window is closing, so we can dispose preview scenes etc.
        GraphCleanup();

        // on disable, set graphview to null so that we know that next time the window opens, it knows it's opening fresh
        graphView = null;
        graph = null;
    }

    protected override void OnEnable()
    {
        base.OnEnable();

    }


    /// <summary>
    /// This actually is called every frame even in-editor! Who knew.
    /// https://discussions.unity.com/t/repainting-an-editorwindow-when-its-not-the-current-focus/11838
    /// </summary>
    protected override void Update()
    {
        base.Update();

        // TODO: only do this if there's something in our view which needs constant repainting, e.g. the preview scene is actve
        Repaint();
    }
}