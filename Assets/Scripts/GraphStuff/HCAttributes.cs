using System;
using UnityEngine;

[AttributeUsage(AttributeTargets.All, Inherited = true, AllowMultiple = true)]
public class HCPortTooltip : Attribute
{
    public string portName, portTooltip;

    public HCPortTooltip(string portName, string portTooltip)
    {
        this.portName = portName;
        this.portTooltip = portTooltip;
    }
}