using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class AudioSourceObject : Poolable
{

    public void Init(float lt)
    {
        StartCoroutine(LifeTimer(lt));
    }

    private IEnumerator LifeTimer(float lt)
    {
        yield return new WaitForSecondsRealtime(lt);

        pool.ReleaseObject(gameObject);
    }
}
