using UnityEngine;
using System.Collections.Generic;

public class ParticleSystemGroup : MonoBehaviour
{

    [System.Serializable]
    public class PlayParams
    {
        public ParticleSystem system;
        public PSGPlayType playType = PSGPlayType.Emit;
        public int emitCount = 10;

    }

    public List<PlayParams> systems;

    public void Play(Vector3 pos)
    {
        // play / emit from each of the systems
        foreach (PlayParams p in systems)
        {
            p.system.transform.position = pos;
            
            if (p.playType == PSGPlayType.Play)
            {
                p.system.Play();
            } else
            {
                p.system.Emit(p.emitCount);
            }
        }
    }

    public void Stop()
    {
        // stop each of our systems
        foreach (PlayParams p in systems)
        {
            p.system.Stop();
        }
    }
}

public enum PSGPlayType
{
    Play, Emit
}
