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

    public T GetParamValue(EntityInstance inst = null)
    {
        return paramType == DynamicParamType.Direct ? paramValue : paramOutputFunc(DynamicParamContext.GenerateContext(inst)); 
    }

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
    /// Contains a function which takes in an EntityContext value and returns a value of type T.
    /// </summary>
    Dynamic
}
