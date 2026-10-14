using UnityEngine;

/// <summary>
///  A dynamic parameter type that accepts a value of type T OR a function which takes in a DynamicParamContext and returns a value of type T.
/// </summary>
/// <typeparam name="T"></typeparam>
public class DynamicParam<T>
{

    public DynamicParamType paramType = DynamicParamType.Direct;

    private T paramValue;
    private System.Func<DynamicParamContext, T> paramOutputFunc;

    private TypelessDynamicParam wrappedTypelessParam;

    public DynamicParam(T value)
    {
        paramType= DynamicParamType.Direct;
        paramValue = value;
    }

    public DynamicParam(System.Func<DynamicParamContext, T> func)
    {
        paramType = DynamicParamType.Dynamic;
        paramOutputFunc= func;
    }

    public DynamicParam(TypelessDynamicParam tdp)
    {
        paramType = DynamicParamType.TypelessWrapper;
        wrappedTypelessParam = tdp;
    }

    public T GetParamValue(EntityInstance inst = null)
    {
        if (paramType == DynamicParamType.Direct) return paramValue;
        else if (paramType == DynamicParamType.Dynamic) return paramOutputFunc(DynamicParamContext.GenerateContext(inst));
        else if (paramType == DynamicParamType.TypelessWrapper && wrappedTypelessParam != null) return (T) wrappedTypelessParam.function(DynamicParamContext.GenerateContext(inst));

        return default(T);
    }

    public static implicit operator DynamicParam<T>(TypelessDynamicParam tdp) => new DynamicParam<T>(tdp);
    public static implicit operator DynamicParam<T>(T val) => new DynamicParam<T>(val);
    public static implicit operator DynamicParam<T>(System.Func<DynamicParamContext, T> func) => new DynamicParam<T>(func);
}

public enum DynamicParamType
{
    /// <summary>
    /// Contains a flat value of type T.
    /// </summary>
    Direct,
    /// <summary>
    /// Contains a function which takes in an DynamicParamContext value and returns a value of type T.
    /// </summary>
    Dynamic,

    /// <summary>
    /// Constructed from a TypelessDynamicParam, contains a func that takes in a DynamicParamContext and returns an object that will be cast to type T.
    /// </summary>
    TypelessWrapper
}
