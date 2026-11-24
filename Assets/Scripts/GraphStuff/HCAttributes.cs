using System;
using UnityEngine;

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