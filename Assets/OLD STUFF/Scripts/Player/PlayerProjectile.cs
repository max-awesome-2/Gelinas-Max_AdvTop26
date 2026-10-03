using UnityEngine;

public class PlayerProjectile : MonoBehaviour
{
    public float damage = 1;
    private float moveSpeed;

    private Vector2 vel = Vector2.zero;

    public float lifeTime = 3.5f;
    private float lifeTimer = 0;

    public void InitProjectile(Vector3 spawnPos, float dmg, float angle, float speed)
    {
        transform.position = spawnPos;

        damage = dmg;

        vel = Utilities.AngleToVector(angle);

        transform.rotation = Quaternion.LookRotation(Vector3.forward, vel);

        moveSpeed = speed;

        lifeTimer = Time.time + lifeTime;

    }

    // Update is called once per frame
    void Update()
    {

        transform.Translate(vel * moveSpeed * Time.deltaTime);

        // if lifetimer is up or this shot goes off the screen, despawn it
        if (!PlayAreaManager.instance.PointWithinPlayArea(transform.position) || Time.time > lifeTimer)
        {
            Despawn();
        }
    }

    public void Despawn()
    {
        Spawner.instance.ReturnToPool(gameObject, "PlayerProjectile");
    }
}
