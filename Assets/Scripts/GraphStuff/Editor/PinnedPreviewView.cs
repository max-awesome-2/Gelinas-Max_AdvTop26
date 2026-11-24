using UnityEngine;
using GraphProcessor;
using UnityEngine.UIElements;
using UnityEngine.SceneManagement;
using UnityEditor.SceneManagement;
using UnityEditor;

/// <summary>
/// The UI view element that holds the little preview window. This is the box that holds the 'Start Preview' and 'Stop Preview'.
/// </summary>
public class PinnedPreviewView : PinnedElementView
{
    private VisualElement camContainer;

    public HCGraphWindow parentWindow;

    public PinnedPreviewView()
    {
        title = "Preview";
    }

    private PinnedPreview previewObject;

    protected override void Initialize(BaseGraphView graphView)
    {
        // create buttons
        Button b = new Button(StartPreview) { name = "ActionButton", text = "Start Preview" };
        content.Add(b);

        b = new Button(StopPreview) { name = "ActionButton", text = "Stop Preview" };
        content.Add(b);

        // set content organization variables
        content.style.flexDirection = FlexDirection.Column;
        content.style.flexGrow = 1;
        content.style.flexShrink = 0;

        // add IMGUI to render camera
        camContainer = new IMGUIContainer(RenderPreview);
        camContainer.style.flexDirection = FlexDirection.Column;
        camContainer.style.flexGrow = 1;
        camContainer.style.flexShrink = 0;
        content.Add(camContainer);

        Debug.Log("REGISTERING CALLBACK");
        // https://discussions.unity.com/t/listen-to-keyboard-events-on-editorwindow/139180
        content.RegisterCallback<KeyDownEvent>(evt =>
        {
            if (previewObject != null) previewObject.OnKeyDown(evt);
        });

        content.RegisterCallback<KeyUpEvent>(evt =>
        {
            if (previewObject != null) previewObject.OnKeyUp(evt);

        });
    }

    /// <summary>
    /// Sends command to the pinned element that we want to start the preview.
    /// </summary>
    private void StartPreview()
    {
        if (previewObject == null)
        {
            previewObject = new PinnedPreview();

            // pass parentwindow reference along
            previewObject.parentWindow = parentWindow;
        }

        previewObject.StartPreview();
        
    }

    /// <summary>
    /// Sends command to the pinned element that we want to stop the preview.
    /// </summary>
    private void StopPreview()
    {
        if (previewObject != null)
        {
            previewObject.StopPreview();
        }

        previewObject = null;
    }

    /// <summary>
    /// Sends command to the pinned element that we want to render the preview.
    /// </summary>
    private void RenderPreview()
    {
        if (previewObject != null && camContainer != null)
        {
            previewObject.RenderPreview(camContainer);
        }
    }

    public override void OnClosed()
    {
        base.OnClosed();
        StopPreview();
    }

    public override void OnOpened()
    {
        base.OnOpened();
    }

    /// <summary>
    /// Called when the whole graph window is closed.
    /// </summary>
    public override void DoCleanup()
    {
        base.DoCleanup();
        if (previewObject != null) previewObject.DoCleanup();
    }
    
    public void OnKeyDown(KeyDownEvent e)
    {
         if (previewObject != null)
        {
            previewObject.OnKeyDown(e);
        }
    }

    public void OnKeyUp(KeyUpEvent e)
    {
        if (previewObject != null)
        {
            previewObject.OnKeyUp(e);
        }
    }
}


