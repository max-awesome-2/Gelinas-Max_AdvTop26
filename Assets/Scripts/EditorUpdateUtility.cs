using UnityEngine;
using UnityEditor;

public static class EditorUpdateUtility
{
    public static float deltaTime;
    public static float time;

    private static float startTime;

    /// <summary>
    /// The editor time last frame.
    /// </summary>
    private static float lastFrameEditorTime;

    /// <summary>
    /// Used to make sure we don't get one frame with a massive delta time value when the window first opens up.
    /// </summary>
    private static bool initialEditorTimeSet = false;

    /// <summary>
    /// Updates the public time and deltaTime values.
    /// </summary>
    /// <returns></returns>
    public static void UpdateTime()
    {
        float currentEditorTime = (float)EditorApplication.timeSinceStartup - startTime;

        time = currentEditorTime;

        if (!initialEditorTimeSet)
        {
            initialEditorTimeSet = true;
            lastFrameEditorTime = currentEditorTime;
        }

        deltaTime = currentEditorTime - lastFrameEditorTime;

        lastFrameEditorTime = currentEditorTime;
    }

    /// <summary>
    /// To be called when the preview is restarted.
    /// </summary>
    public static void ResetTime()
    {
        startTime = (float)EditorApplication.timeSinceStartup;
        lastFrameEditorTime = 0;
    }

}
