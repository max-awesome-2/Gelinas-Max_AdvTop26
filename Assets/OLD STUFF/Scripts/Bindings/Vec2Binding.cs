using System;
using UnityEngine;

public class Vec2Binding : AttributeBinding<Vector2>
{
    public VecBindingRotationMode rotationMode;

    public Vec2Binding(Func<float, Vector2> outputFunction, BindingCombine combineType, VecBindingRotationMode rotationMode) : base(outputFunction, combineType)
    {
        this.rotationMode = rotationMode;
    }

    protected override Vector2 ModifyOutput(Vector2 output)
    {
        return base.ModifyOutput(output) * outputMultiplier;
    }

}
