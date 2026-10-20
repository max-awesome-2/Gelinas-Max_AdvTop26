using GraphProcessor;
using UnityEditor;
using Status = UnityEngine.UIElements.DropdownMenuAction.Status;

public class HCGraphToolbarView : ToolbarView
{
    ToolbarButtonData showPreview;

    public HCGraphToolbarView(BaseGraphView graphView) : base(graphView) { }

    protected override void AddButtons()
    {
        AddButton("Center", graphView.ResetPositionAndZoom);

        bool previewViewVisible = graphView.GetPinnedElementStatus<PinnedPreviewView>() != Status.Hidden;
        showPreview = AddToggle("Show Preview", previewViewVisible, (v) => graphView.ToggleView<PinnedPreviewView>());

        AddButton("Show In Project", () => EditorGUIUtility.PingObject(graphView.graph), false);
    }

}
