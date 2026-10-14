using UnityEngine;
using System;

public class TypelessDynamicParam
{

    public System.Func<DynamicParamContext, object> function;

    public TypelessDynamicParam(System.Func<DynamicParamContext, object> function)
    {
        this.function = function;
    }
}
