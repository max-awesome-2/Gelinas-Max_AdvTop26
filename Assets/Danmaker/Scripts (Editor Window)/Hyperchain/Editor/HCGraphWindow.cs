using GraphProcessor;
using Unity.VisualScripting;
using UnityEditor;
using UnityEditor.Callbacks;
using UnityEngine;
using UnityEngine.UIElements;
using static Codice.CM.WorkspaceServer.WorkspaceTreeDataStore;

// Code taken from https://github.com/alelievr/NodeGraphProcessor/wiki/Graph-Window-API
public class HCGraphWindow : BaseGraphWindow
{
    public static float TOOLBAR_HEIGHT_PIXELS = 22;

    private bool unloadedFlag = false;

    public HCGraphToolbarView toolbarViewRef;

    private HCGraph hcGraph;

    public HCGraph GetActiveGraph()
    {
        return hcGraph;
    }


    public override void InitializeGraph(BaseGraph graph)
    {
        
        if (graph == this.graph && !unloadedFlag)
        {
            // trying to open the same graph that is already open, so return
            // this is necessary to check because, for some reason I don't fully understand, the GraphProcessor has code that initializes the window an additional time
            return;
        }

        unloadedFlag = false;
        

        base.InitializeGraph(graph);
    }

    // Add the window in the editor menu
    //[MenuItem("Window/Test Graph")]
    public static BaseGraphWindow Open()
    {
        var graphWindow = GetWindow<HCGraphWindow>("HC Graph Editor", true, typeof(SceneView));

        graphWindow.Show();

        return graphWindow;
    }

    /// <summary>
    /// Registers keyup / keydown callbacks to this window. Events are passed down to the PinnedPreview.
    /// </summary>
    /// <param name="graphWindow"></param>
    private static void RegisterCallbacks(HCGraphWindow graphWindow)
    {
        // https://discussions.unity.com/t/listen-to-keyboard-events-on-editorwindow/139180
        graphWindow.rootVisualElement.RegisterCallback<KeyDownEvent>(evt =>
        {
            // pass through to pinned preview
            if (graphWindow.toolbarViewRef != null)
            {
                graphWindow.toolbarViewRef.OnKeyDown(evt);
            }
        });

        graphWindow.rootVisualElement.RegisterCallback<KeyUpEvent>(evt =>
        {
            // pass through to pinned preview
            if (graphWindow.toolbarViewRef != null)
            {
                graphWindow.toolbarViewRef.OnKeyUp(evt);
            }
        });

        graphWindow.rootVisualElement.RegisterCallback<GeometryChangedEvent>(evt =>
        {
            graphWindow.graphView.OnWindowResized(evt.newRect);
        });
    }

    [OnOpenAsset]
    public static bool OnOpenAsset(int instanceID, int line)
    {

        // intercept the asset open action, and if the asset is a TestGraph, open an editor window for it
        Object asset = EditorUtility.EntityIdToObject(instanceID);

        if (asset is HCGraph graph)
        {
            graph.Initialize();
            // create a window instance, initialize the resulting window instance with the graph
            Open().InitializeGraph(graph);
        }

        else if (asset is HCSubGraph testSubGraph)
        {
            testSubGraph.Initialize();
            // create a window instance, initialize the resulting window instance with the graph
            HCSubGraphWindow.Open().InitializeGraph(testSubGraph);
        }

        return true;
    }

    protected override void InitializeWindow(BaseGraph graph)
    {
        RegisterCallbacks(this);

        // Set the window title
        titleContent = new GUIContent(graph.name);

        // add custom toolbar view
       
        graphView = new HCGraphToolbarGraphView(this); // not sure what the role of a custom toolbar graph view might be as it's empty in the example
        graphView.toolbarHeight = TOOLBAR_HEIGHT_PIXELS;

        toolbarViewRef = new HCGraphToolbarView(graphView);
        graphView.Add(toolbarViewRef);

        // set parent window reference
        toolbarViewRef.parentWindow = this;
       

        rootView.Add(graphView);

        if (graph is HCGraph hcGraph)
        {
            this.hcGraph = hcGraph;
        }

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
        //graphView = null;
        //graph = null;

        unloadedFlag = true;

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