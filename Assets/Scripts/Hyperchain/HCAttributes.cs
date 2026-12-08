using System;
using Unity.VisualScripting;
using UnityEngine;

/// <summary>
/// This attribute allows the developer to attach a tooltip description to a parameter of an HCConstruction method.
/// This tooltip is then displayed in the inspector when the method's corresponding node is selected in the node editor.
/// </summary>
[AttributeUsage(AttributeTargets.All, Inherited = true, AllowMultiple = true)]
public class HCPortTooltipAttribute : Attribute
{
    public string portName, portTooltip;

    public HCPortTooltipAttribute(string portName, string portTooltip)
    {
        this.portName = portName;
        this.portTooltip = portTooltip;
    }
}

/// <summary>
/// This attribute can be placed on an HCConstruction-tagged method or on a direct HC node definition.
/// </summary>
[AttributeUsage(AttributeTargets.All, Inherited = false, AllowMultiple = false)]
public class HCNodeDescriptionAttribute : Attribute
{
    public string description;

    public HCNodeDescriptionAttribute(string description)
    {
        this.description = description;
    }
}

/// <summary>
/// This attribute allows the developer to manually define default values for DynamicParam parameters 
/// in HCConstruction functions (which ordinarily cannot have default values). These default values
/// then carry over to newly created HCNodes of the corresponding type.
/// NOTE THAT default values for DynamicParam parameters must be of their contained generic type!
/// For example, a default value for a param of type DynamicParam-int- must be of type int.
/// </summary>
[AttributeUsage(AttributeTargets.Method, Inherited = false, AllowMultiple = true)]
public class HCDefaultParamValueAttribute : Attribute
{
    public string paramName;
    public object defaultValue;

    public HCDefaultParamValueAttribute(string paramName, object defaultValue)
    {
        this.paramName = paramName;
        this.defaultValue = defaultValue;
    }
}


