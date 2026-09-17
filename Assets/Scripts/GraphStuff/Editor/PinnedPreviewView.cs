using UnityEngine;
using GraphProcessor;
using UnityEngine.UIElements;
using UnityEngine.SceneManagement;
using UnityEditor.SceneManagement;
using UnityEditor;

[ContainsPinnedElement(typeof(PinnedPreviewElement))]
public class PinnedPreviewView : PinnedElementView
{

    private VisualElement camContainer;

    public PinnedPreviewView()
    {
        title = "Preview";
    }

    protected override void Initialize(BaseGraphView graphView)
    {

        Button b = new Button(StartPreview) { name = "ActionButton", text = "Start Preview" };
        content.Add(b);

        b = new Button(StopPreview) { name = "ActionButton", text = "Stop Preview" };
        content.Add(b);

        content.style.flexDirection = FlexDirection.Column;
        content.style.flexGrow = 1;
        content.style.flexShrink = 0;

        // add IMGUI to render camera
        camContainer = new IMGUIContainer(RenderPreview);
        camContainer.style.flexDirection = FlexDirection.Column;
        camContainer.style.flexGrow = 1;
        camContainer.style.flexShrink = 0;
        content.Add(camContainer);
    }

    /// <summary>
    /// Sends command to the pinned element that we want to start the preview.
    /// </summary>
    private void StartPreview()
    {
        if (pinnedElement != null)
        {
            ((PinnedPreviewElement)pinnedElement).StartPreview();
        }
    }

    /// <summary>
    /// Sends command to the pinned element that we want to stop the preview.
    /// </summary>
    private void StopPreview()
    {
        if (pinnedElement != null)
        {
            ((PinnedPreviewElement)pinnedElement).StopPreview();
        }
    }

    /// <summary>
    /// Sends command to the pinned element that we want to render the preview.
    /// </summary>
    private void RenderPreview()
    {
        if (pinnedElement != null && camContainer != null)
        {
            ((PinnedPreviewElement)pinnedElement).RenderPreview(camContainer);
        }
    }
}


