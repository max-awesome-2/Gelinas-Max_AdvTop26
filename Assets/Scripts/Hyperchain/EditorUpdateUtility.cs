using UnityEngine;
using UnityEditor;

/// <summary>
/// This class is used to track time, deltaTime, and frames in the Editor.
/// This is necessary because the objects in the bullet behaviour preview window won't be able to use Time.time and Time.deltatime
/// because those only work in play mode.
/// </summary>
public class EditorUpdateUtility
{
    /// <summary>
    /// The amount of time that has passed since the last time UpdateTime() was called.
    /// </summary>
    public float deltaTime;

    public float unscaledDeltaTime;

    public float timeScale = 1;

    /// <summary>
    /// The amount of time that has passed since the utility began tracking time.
    /// </summary>
    public float time;

    public float unscaledTime;

    /// <summary>
    /// The absolute editor time that the utility started counting time at.
    /// </summary>
    private float startTime;

    /// <summary>
    /// The editor time last frame.
    /// </summary>
    private float lastFrameEditorTime;

    /// <summary>
    /// Used to make sure we don't get one frame with a massive delta time value when the window first opens up.
    /// </summary>
    private bool initialEditorTimeSet = false;

    /// <summary>
    /// Caps the framerate at which the preview renders / updates.
    /// </summary>
    public float PREVIEW_FRAMERATE_CAP = 60;

    /// <summary>
    /// The time accumulation value. Once this hits frameTime, it is consumed and a frame is rendered.
    /// </summary>
    private float timeAccumulated = 0;

    /// <summary>
    /// The cached frame time, based on PREVIEW_FRAMERATE_CAP.
    /// </summary>
    private float frameTime;

    public int frameCount;


    /// <summary>
    /// Updates the public time and deltaTime values.
    /// If a function is provided, calls it according to the provided framerate cap.
    /// </summary>
    public void UpdateTime(System.Action<EditorUpdateUtility> updateAction)
    {
        // get the current time
        float currentEditorTime = (float)EditorApplication.timeSinceStartup - startTime;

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
            unscaledDeltaTime = timeAccumulated;
            deltaTime = timeAccumulated * timeScale;

            time += deltaTime;
            unscaledTime += unscaledDeltaTime;            

            if (updateAction != null)
            {
                updateAction(this);
            }

            timeAccumulated = 0;

            frameCount++;


        }

        lastFrameEditorTime = currentEditorTime;
    }

    /// <summary>
    /// To be called when the preview is restarted.
    /// </summary>
    public void ResetTime()
    {
        time = 0;
        frameCount = 0;

        startTime = (float)EditorApplication.timeSinceStartup;
        lastFrameEditorTime = 0;
        timeAccumulated = 0;

        // calculate and cache frametime
        frameTime = 1 / PREVIEW_FRAMERATE_CAP;
    }

}
