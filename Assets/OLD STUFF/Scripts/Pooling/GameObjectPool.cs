using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Pool;

// referenced https://medium.com/@HMarcusWilliamson/how-to-object-pooling-with-unitys-objectpool-class-aa41dfb1bdad
public class GameObjectPool
{
    GameObject prefab;
    ObjectPool<GameObject> pool;

    public int defaultSize;
    public int maxSize;

    private Transform parent;

    private int objectsSpawned = 0;

    private List<GameObject> allActiveObjects = new List<GameObject>();

    public GameObjectPool(GameObject prefab, int defSize, int maxSize, Transform parent)
    {
        this.prefab = prefab;
        this.defaultSize = defSize;
        this.maxSize = maxSize;
        this.parent = parent;

        pool = new ObjectPool<GameObject>(
            CreatePooledObject,
            OnGetFromPool,
            OnReturnToPool,
            OnDestroyPooledObject,
            true,
            defaultSize,
            maxSize);
    }

    private GameObject CreatePooledObject()
    {
        
        GameObject newObject = GameObject.Instantiate(prefab);
        newObject.name = prefab.name + " " + objectsSpawned;
        newObject.transform.SetParent(parent);

        newObject.GetComponent<Poolable>().SetPool(this);

        objectsSpawned++;
        return newObject;
    }

    private void OnGetFromPool(GameObject pooledObject)
    {
       if (pooledObject != null)
        {
            allActiveObjects.Add(pooledObject);
            pooledObject.SetActive(true);
        }
    }

    private void OnReturnToPool(GameObject pooledObject)
    {
        if (pooledObject != null)
        {
            allActiveObjects.Remove(pooledObject);
            pooledObject.SetActive(false);
            pooledObject.transform.SetParent(parent);
        }
    }

    private void OnDestroyPooledObject(GameObject pooledObject)
    {
        allActiveObjects.Remove(pooledObject);
        GameObject.DestroyImmediate(pooledObject);
    }

    // wrappers
    public GameObject GetObject()
    {
        GameObject obj = pool.Get();
        return obj;
    }

    public void ReleaseObject(GameObject obj)
    {
        allActiveObjects.Remove(obj);
        pool.Release(obj);
    }

    public void RepoolAllSpawned()
    {
        for (int i = allActiveObjects.Count - 1; i >= 0; i--)
        {
            GameObject g = allActiveObjects[i];
            ReleaseObject(g);
        }
    }
}
