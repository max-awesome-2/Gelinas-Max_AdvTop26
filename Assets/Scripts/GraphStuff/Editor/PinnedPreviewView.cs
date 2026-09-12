using UnityEngine;
using GraphProcessor;
using UnityEngine.Audio;
using UnityEngine.UIElements;

using UnityEditor.Experimental.SceneManagement;
using UnityEngine.SceneManagement;

public class PinnedPreviewView : PinnedElementView
{
    public PinnedPreviewView()
    {
        title = "Preview";
    }

    protected override void Initialize(BaseGraphView graphView)
    {

        Button b = new Button(StartPreview) { name = "ActionButton", text = "Start Preview" };

        content.Add(b);
    }

    void StartPreview()
    {
        Debug.Log("Starting preview!");
    }

}


