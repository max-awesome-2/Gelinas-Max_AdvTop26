using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Sound : ScriptableObject
{

    public virtual AudioClip GetClip(out float volMultiplier)
    {
        volMultiplier = 1;
        return null;
    }

}
