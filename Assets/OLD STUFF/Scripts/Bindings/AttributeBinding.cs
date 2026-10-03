using UnityEngine;
using UnityEngine.SocialPlatforms;

public class AttributeBinding<T>
{

    /// <summary>
    /// The time scale of the function. Is automatically multiplied by the input time value in GetOutput. 
    /// </summary>
    public float timeScale = 1;


    /// <summary>
    /// A flat value which our output is multiplied by.
    /// </summary>
    protected float outputMultiplier = 1;

    /// <summary>
    /// The actual mutating function.
    /// </summary>
    protected System.Func<float, T> outputFunction;

    /// <summary>
    /// Determines how this binding's output value combines with the outputs of other bindings assigned to the same attribute.
    /// </summary>
    public BindingCombine combineType;

    public AttributeBinding (System.Func<float, T> outputFunction, BindingCombine combineType)
    {
        this.outputFunction = outputFunction;
        this.combineType = combineType;
    }

    #region Construction


    /// <summary>
    /// Sets the timescale of this binding.
    /// </summary>
    public AttributeBinding<T> SetTimeScale(float timeScale)
    {
        this.timeScale = timeScale;
        return this;
    }

    /// <summary>
    /// Sets a multiplier for the output. 
    /// </summary>
    /// <param name="outputMultiplier"></param>
    /// <returns></returns>
    public AttributeBinding<T> ScaleOutput(float outputMultiplier)
    {
        this.outputMultiplier = outputMultiplier;

        return this;
    }
    #endregion


    #region Runtime
    /// <summary>
    /// Returns the value of this binding's output function given a time value.
    /// </summary>
    /// <param name="t"></param>
    /// <returns></returns>
    public T GetOutput(float t, float startTime)
    {
        if (outputFunction == null)
        {
            Debug.LogError("GetOutput called on AttributeBinding with no outputFunction set! Returning default value.");
            return default(T);
        }
        else
        {
            return ModifyOutput(outputFunction((t - startTime) * timeScale));
        }
    }

    /// <summary>
    /// Do whatever we need to the output before returning it.
    /// </summary>
    protected virtual T ModifyOutput(T output)
    {
        return output;
    }
    #endregion
}
