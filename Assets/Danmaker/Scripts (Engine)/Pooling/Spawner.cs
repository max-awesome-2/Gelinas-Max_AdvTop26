using NUnit.Framework;
using UnityEngine;
using System.Collections.Generic;
using System.Linq;

public class Spawner : MonoBehaviour
{
    private bool poolsInitialized = false;

    private List<IUpdateable> editorUpdateablesList;

    private void InitializePools()
    {
        // initialize pool dict and create pools
        poolDict = new Dictionary<string, GameObjectPool>();

        foreach (PoolCategory pc in poolCategories)
        {
            foreach (Pool pool in pc.pools)
            {
                {
                    GameObject poolParent = new GameObject($"Pool: {pool.name}");
                    poolParent.transform.SetParent(transform);

                    GameObjectPool p = new GameObjectPool(pool.prefab, pool.defaultSize, pool.maxSize, poolParent.transform, editorUpdateablesList);

                    poolDict[pool.name] = p;
                }
            }
        }
    }

    [System.Serializable]
    public class PoolCategory
    {
        public string categoryName = "Default";
        public List<Pool> pools;
    }

    [System.Serializable]
    public class Pool {
        public string name;
        public GameObject prefab;

        public bool repoolAllOnGameReset = true;
        public int defaultSize = 100;
        public int maxSize = 500;
    }

    public List<PoolCategory> poolCategories;

    private Dictionary<string, GameObjectPool> poolDict;

    public static string ENTITY_TYPES_ENUM_NAME = "EntityType";
    public static string ENTITY_TYPE_NAME_PREFIX = "Entity";

    public GameObject GetFromPool(string poolName)
    {
        if (poolDict.ContainsKey(poolName))
        {
            return poolDict[poolName].GetObject();
        }
        else
        {
            Debug.LogError($"No pool found with name '{poolName}'");
            return null;
        }
    }

    public async void RegenerateEnum()
    {
        List<string> entityTypeNames = new List<string>();

        foreach (PoolCategory pc in poolCategories)
        {
            foreach (Pool pool in pc.pools)
            {
                if (pool.name.StartsWith(ENTITY_TYPE_NAME_PREFIX))
                {
                    if (pool.name.All(char.IsLetterOrDigit))
                    {
                        entityTypeNames.Add(pool.name.Substring(ENTITY_TYPE_NAME_PREFIX.Length));

                    }
                    else
                    {
                        Debug.LogError($"Pool name '{pool.name}' contains non-alphanumeric characters, so it will NOT be added to the {ENTITY_TYPES_ENUM_NAME} enum.");
                    }
                }
            }
        }

        string[] enumMembers = entityTypeNames.ToArray();

        EnumGenerator generator = new EnumGenerator();
        await generator.UpdateEnums(ENTITY_TYPES_ENUM_NAME, enumMembers, "", "Assets/Scripts/Entity System");
    }

    public void OnGameReset()
    {
        if (!poolsInitialized)
        {
            poolsInitialized = true;
            InitializePools();
        }

        foreach (PoolCategory pc in poolCategories)
        {
            foreach (Pool pool in pc.pools)
            {
                if (pool.repoolAllOnGameReset) poolDict[pool.name].RepoolAllSpawned();
            }
        } 
    }

    /// <summary>
    /// This is called from PinnedPreview when a preview scene is initialized.
    /// </summary>
    public void SetEditorUpdateablesList(List<IUpdateable> updateables)
    {
        editorUpdateablesList = updateables;
    }
}
