using UnityEngine.Rendering.RenderGraphModule;
using UnityEngine.Rendering.Universal;
using UnityEngine.Rendering;
using UnityEngine;


// https://discussions.unity.com/t/urp-14-full-screen-pass-can-we-use-volumes-with-these/912665/4

[System.Serializable, VolumeComponentMenu("Custom/Intensity")]
public class IntensityEffectVolume : VolumeComponent, IPostProcessComponent
{
    public ClampedFloatParameter intensity = new(0f, 0f, 1f);

    public bool IsActive() => intensity.value > 0f;
    public bool IsTileCompatible() => false;
}
