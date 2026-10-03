using UnityEngine;
using System.Collections.Generic;


public class ParticleManager : MonoBehaviour
{
    #region Singleton

    public static ParticleManager instance;

    private void Awake()
    {
        instance = this;

        // init systems dict (do this in awake instead of start)
        systemsDict = new Dictionary<ParticleType, ParticleTypeToSystemPair>();

        foreach (ParticleTypeToSystemPair pair in systems)
        {
            systemsDict.Add(pair.type, pair);
        }
    }

    #endregion

    public bool logWarnings = true;

    public List<ParticleTypeToSystemPair> systems;

    [System.Serializable]
    public class ParticleTypeToSystemPair
    {
        public ParticleType type;
        public ParticleSystemGroup system;
    }

    private Dictionary<ParticleType, ParticleTypeToSystemPair> systemsDict;

    public void DoParticles(ParticleType type, Vector3 position)
    {
        if (systemsDict.ContainsKey(type))
        {
            ParticleTypeToSystemPair system = systemsDict[type];

            system.system.Stop();
            system.system.Play(position);


        } else
        {
            if (logWarnings)
            {
                Debug.LogWarning($"No particle system is defined for particle type '{type.ToString()}'");
            }
        }
    }
}

public enum ParticleType
{
    EnemyShotSpawn, EnemyShotDespawn, EnemyDie, BossPhaseKilled, BossKilled, BossDeathBuildup, PlayerShotSpawn, PlayerKilled
}
