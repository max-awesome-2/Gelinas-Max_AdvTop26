using UnityEngine;

/// <summary>
/// The class from which all poolable objects inherit.
/// </summary>
public class Poolable : MonoBehaviour
{
    protected GameObjectPool pool;

    public void SetPool(GameObjectPool pool)
    {
        this.pool = pool;
    }
}
