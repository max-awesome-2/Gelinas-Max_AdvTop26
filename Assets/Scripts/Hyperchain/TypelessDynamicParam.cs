using UnityEngine;
using System;

public class TypelessDynamicParam
{

    public System.Func<object> function;

    public TypelessDynamicParam(System.Func<object> function)
    {
        this.function = function;
    }
}
