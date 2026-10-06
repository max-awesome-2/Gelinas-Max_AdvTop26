using UnityEngine;
using UnityEditor;

/// <summary>
/// This class is used to track time, deltaTime, and frames in the Editor.
/// This is necessary because the objects in the bullet behaviour preview window won't be able to use Time.time and Time.deltatime
/// because those only work in play mode.
/// TODO: Make this local to each preview window
/// </summary>
public static class EditorUpdateUtility
{
    /// <summary>
    /// The amount of time that has passed since the last time UpdateTime() was called.
    /// </summary>
    public static float deltaTime;

    /// <summary>
    /// The amount of time that has passed since the utility began tracking time.
    /// </summary>
    public static float timeSinceStart;

    /// <summary>
    /// The absolute editor time that the utility started counting time at.
    /// </summary>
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
    /// Caps the framerate at which the preview renders / updates.
    /// </summary>
    public static float PREVIEW_FRAMERATE_CAP = 60;

    /// <summary>
    /// The time accumulation value. Once this hits frameTime, it is consumed and a frame is rendered.
    /// </summary>
    private static float timeAccumulated = 0;

    /// <summary>
    /// The cached frame time, based on PREVIEW_FRAMERATE_CAP.
    /// </summary>
    private static float frameTime;


    /// <summary>
    /// Updates the public time and deltaTime values.
    /// If a function is provided, calls it according to the provided framerate cap.
    /// </summary>
    public static void UpdateTime(System.Action<float, float> updateAction)
    {
        // get the current time
        float currentEditorTime = (float)EditorApplication.timeSinceStartup - startTime;

        timeSinceStart = currentEditorTime;

        if (!initialEditorTimeSet)
        {
            initialEditorTimeSet = true;
            lastFrameEditorTime = currentEditorTime;
        }

        // set the delta time
        deltaTime = currentEditorTime - lastFrameEditorTime;
        
        timeAccumulated += deltaTime;

        // if we've hit one frame's worth of time, consume that much time from the accumulator and execute the update action once
        while (timeAccumulated >= frameTime)
        {
            if (updateAction != null)
            {
                updateAction(frameTime, timeSinceStart);
            }

            timeAccumulated -= frameTime;

        }

        lastFrameEditorTime = currentEditorTime;
    }

    /// <summary>
    /// To be called when the preview is restarted.
    /// </summary>
    public static void ResetTime()
    {
        startTime = (float)EditorApplication.timeSinceStartup;
        lastFrameEditorTime = 0;
        timeAccumulated = 0;

        // calculate and cache frametime
        frameTime = 1 / PREVIEW_FRAMERATE_CAP;
    }

}
