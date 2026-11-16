using UnityEngine;
using UnityEngine.UI;

public class BossHealth : EnemyHealth
{
    #region Singleton
    public static BossHealth instance;

    void Awake()
    {
        if (instance != null)
        {
            Debug.LogError("Two instances of BossHealth exist at once - this is not supported! Make sure only one Entity has an instance of BossHealth on it at a time.");
        } else
        {
            instance = this;   
        }
    }
    #endregion

    private float phaseEndTime;

    void Update()
    {
        // TODO: if not invulnerable, update timer text
        if (!invulnerable)
        {
            float t = phaseEndTime - Time.time;
            MultiBar.instance.SetTimerText(Mathf.CeilToInt(Mathf.Max(0, t)).ToString());

            if (t <= 0)
            {
                OnHealthDepleted();
            }
        }
    }

    /// <summary>
    /// Initializes the boss health bar. Preps a number of health bars equal to the given number of spells.
    /// </summary>
    public void InitBossHealthBar(string bossName, int spells)
    {
        Init();

        MultiBar.instance.InitBossHealthBar(bossName, spells);
        invulnerable = true;
    }

    public void OnNewPhaseStart(float hp, string phaseName, float time, out float waitTime)
    {
        // set phase timer
        phaseEndTime = Time.time + time;
        MultiBar.instance.InitNewBar(phaseName, out waitTime);

        SetHealth(hp);
    }

    protected override void TakeDamage(float dmg)
    {
        base.TakeDamage(dmg);

        if (!invulnerable)
        {
            MultiBar.instance.SetBarRatio(currentHP / maxHP);
        }
    }

    protected override void OnHealthDepleted()
    {
        parentInst.BreakCurrentPhase();

        // TODO: once this is no longer a singleton, figure this out
        //ParticleManager.instance.DoParticles(ParticleType.BossPhaseKilled, transform.position);

        invulnerable = true;

        MultiBar.instance.SetBarRatio(0);

        EffectsManager.instance.FlashBackgroundCurtain();

        MultiBar.instance.OnBarComplete();
    }

}
