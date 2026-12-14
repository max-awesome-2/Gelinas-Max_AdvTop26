using GraphProcessor;
using UnityEditor;
using UnityEngine.UIElements;
using Status = UnityEngine.UIElements.DropdownMenuAction.Status;

public class HCGraphToolbarView : ToolbarView
{
    ToolbarButtonData showPreview;

    /// <summary>
    /// Reference to the parent window. This is needed so that we can pass it into PinnedPreview, so PinnedPreview can grab the graph object off of it.
    /// </summary>
    public HCGraphWindow parentWindow;

    public HCGraphToolbarView(BaseGraphView graphView) : base(graphView) { }

    protected override void AddButtons()
    {
        AddButton("Center", graphView.ResetPositionAndZoom);

        bool previewViewVisible = graphView.GetPinnedElementStatus<PinnedPreviewView>() != Status.Hidden;
        showPreview = AddToggle("Show Preview", previewViewVisible, (v) =>
        {
            graphView.ToggleView<PinnedPreviewView>();

            // pass parent window reference down to the preview view
            PinnedPreviewView view = graphView.GetView(typeof(PinnedPreviewView)) as PinnedPreviewView;
            if (view != null) view.parentWindow = parentWindow;

        });

        // if view is already open on initialization (e.g. we close the window with it open, then reopen)
        // then pass it the parentwindow reference
        PinnedPreviewView view = graphView.GetView(typeof(PinnedPreviewView)) as PinnedPreviewView;
        if (view != null) view.parentWindow = parentWindow;

        AddButton("Show In Project", () => EditorGUIUtility.PingObject(graphView.graph), false);
    }

    public void OnKeyDown(KeyDownEvent e)
    {
        PinnedPreviewView view = graphView.GetView(typeof(PinnedPreviewView)) as PinnedPreviewView;

        if (view != null)
        {
            view.OnKeyDown(e);
        }

    }

    public void OnKeyUp(KeyUpEvent e)
    {
        PinnedPreviewView view = graphView.GetView(typeof(PinnedPreviewView)) as PinnedPreviewView;

        if (view != null)
        {
            view.OnKeyUp(e);
        }
    }
}
