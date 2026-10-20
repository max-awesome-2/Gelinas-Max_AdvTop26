using UnityEngine;

public class EnemyHealth : MonoBehaviour
{
    public float currentHP;
    public float maxHP;

    private SpriteRenderer ren;

    private Color flashColor = Color.red;

    private LTDescr flashDescr;

    private float flashTime = 0.05f;

    protected HCEntityInstance parentInst;

    private bool dead = false;

    public bool invulnerable = false;

    public void Init()
    {
        ren = GetComponent<SpriteRenderer>();
        parentInst = GetComponent<HCEntityInstance>();
    }

    public virtual void SetHealth(float hp)
    {
        maxHP = hp;
        currentHP = hp;
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.CompareTag("PlayerProjectile"))
        {
            // take damage
            HCEntityInstance inst = collision.gameObject.GetComponentInParent<HCEntityInstance>();
            TakeDamage(inst.damage);
            inst.DespawnInstant();

        }
    }

    protected virtual void TakeDamage(float dmg)
    {

        if (parentInst.despawning || dead || invulnerable) return;

        currentHP -= dmg;
        if (currentHP <= 0)
        {
            OnHealthDepleted();
        }
        else
        {
            /*
             if (flashDescr != null)
            {
                LeanTween.cancel(gameObject, flashDescr.id);
            }

            flashDescr = LeanTween.value(gameObject, 0, 1, flashTime).setOnUpdate((float val) =>
            {
                ren.color = Color.Lerp(flashColor, Color.white, val);
            }).setOnComplete(() =>
            {
                flashDescr = null;
            });
            */
        }
    }

    protected virtual void OnHealthDepleted()
    {
        dead = true;

        parentInst.OnDeath();
    }
}
