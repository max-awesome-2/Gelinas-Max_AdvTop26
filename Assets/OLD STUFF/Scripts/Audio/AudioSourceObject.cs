using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class AudioSourceObject : MonoBehaviour
{
    private Spawner spawner;

    private void Start()
    {
        spawner = Spawner.instance;
    }

    public void Init(float lt)
    {
        StartCoroutine(LifeTimer(lt));
    }

    private IEnumerator LifeTimer(float lt)
    {
        yield return new WaitForSecondsRealtime(lt);

        spawner.ReturnToPool(gameObject, "AudioSourceObject");
    }
}
