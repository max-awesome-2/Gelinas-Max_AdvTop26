using System;
using UnityEngine;

/// <summary>
/// A function that mutates an attribute of an entity over time.
/// </summary>
public class FloatBinding : AttributeBinding<float>
{
    public FloatBinding(Func<float, float> outputFunction, BindingCombine combineType) : base(outputFunction, combineType)
    {

    }

    protected override float ModifyOutput(float output)
    {
        return base.ModifyOutput(output) * outputMultiplier;
    }
}
