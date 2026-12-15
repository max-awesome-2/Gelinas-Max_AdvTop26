using TMPro;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UI;

public class PlayerResourcesManager : MonoBehaviour
{
    #region Singleton

    public static PlayerResourcesManager instance;

    private void Awake()
    {
        instance = this;
    }

    #endregion

    [SerializeField] Spawner spawner;

    [Header("Lives")]
    [SerializeField] private int playerStartingLives = 3;
    public int playerLivesLeft = 0;
    [SerializeField] Menu gameOverMenu;

    [SerializeField] private float delayBeforeGameOverScreen = 0.5f;

    [SerializeField] string powerLevelPickupPoolName = "PowerLevelPickup";

    [SerializeField] int minPowerLevelDrops = 0;
    [SerializeField] int maxPowerLevelDrops = 1;

    [Header("Lives UI")]
    [SerializeField] private GameObject livesPrefab;
    [SerializeField] private Transform livesParent;

    [Header("Bombs")]
    [SerializeField] private int playerStartingBombs = 3;
    public int playerBombsLeft = 0;

    [Header("Bombs UI")]
    [SerializeField] private GameObject bombsUIPrefab;
    [SerializeField] private Transform bombsUIParent;

    [Header("Power")]
    private int currentPowerPoints;
    /// <summary>
    /// Tracks the maximum powerThreshold of all defined power tiers.
    /// </summary>
    private int maxPower;

    /// <summary>
    /// The player's current power tier.
    /// </summary>
    private int currentPowerTier = 0;

    /// <summary>
    /// Threshold of the previous tier (necessary for calculating a power tier bar - if we ever want to do that)
    /// </summary>
    private int lastTierThreshold = 0;

    [SerializeField] TextMeshProUGUI powerPointText;


    /// <summary>
    /// Threshold of the next tier (necessary for calculating a power tier bar - if we ever want to do that)
    /// </summary>
    private int nextTierThreshold;
    [SerializeField] PowerTierDefinition[] powerTiers;

    [System.Serializable]
    public class PowerTierDefinition
    {
        [Tooltip("The power count necessary to hit this tier.")]
        public int powerThreshold;

          
    }

    public void OnGameStart()
    {
        currentPowerPoints = 0;


        SetPowerTier(0);


        OnPowerPointsChanged();



        foreach (PowerTierDefinition pTier in powerTiers)
        {
            if (pTier.powerThreshold > maxPower) maxPower = pTier.powerThreshold;
        }

        playerLivesLeft = playerStartingLives;
        playerBombsLeft = playerStartingBombs;

        UpdateLivesUI();

        UpdateBombsUI();
    }

    public bool OnPlayerDeath()
    {


        // summon 1 power level pickup for each power tier
        for (int i = 0; i < Mathf.Min(Mathf.Max(minPowerLevelDrops, currentPowerTier), maxPowerLevelDrops); i++)
        {
            GameObject powerLevelPickupInst = spawner.GetFromPool(powerLevelPickupPoolName);

            powerLevelPickupInst.transform.position = HCSamplePlayerController.instance.transform.position;
            powerLevelPickupInst.GetComponent<Pickup>().InitPickup();
        }

        currentPowerPoints = 0;
        OnPowerPointsChanged();

        if (playerLivesLeft <= 0)
        {
            Utilities.Wait(gameObject, delayBeforeGameOverScreen).setOnComplete(() =>
            {
                // open game over screen

                MenuManager.instance.OnPauseGame(gameOverMenu);
            });

            return false;
        } else
        {
            playerLivesLeft--;

            UpdateLivesUI();

            return true;
        }


    }

    private void UpdateLivesUI()
    {
        livesParent.DestroyAllChildren();

        for (int i = 0; i < playerLivesLeft; i++)
        {
            GameObject l = Instantiate(livesPrefab);
            l.transform.SetParent(livesParent);
            l.GetComponentInChildren<Image>().enabled = true;
        }
    }

    private void UpdateBombsUI()
    {
        bombsUIParent.DestroyAllChildren();

        for (int i = 0; i < playerBombsLeft; i++)
        {
            GameObject l = Instantiate(bombsUIPrefab);
            l.transform.SetParent(bombsUIParent);
            l.GetComponentInChildren<Image>().enabled = true;
        }
    }

    public void AddLife()
    {
        playerLivesLeft++;

        UpdateLivesUI();

        // (play sound effect)
    }

    public void AddBomb()
    {
        playerBombsLeft++;

        UpdateBombsUI();

        // (play sound effect)
    }

    public bool CanUseBomb()
    {
        bool bombsLeft = playerBombsLeft > 0;
        if (bombsLeft)
        {
            playerBombsLeft--;
            UpdateBombsUI();
        }
        return bombsLeft;
    }

    private void SetPowerTier(int newTier)
    {
        currentPowerTier = newTier;

        lastTierThreshold = newTier > 0 ? powerTiers[newTier - 1].powerThreshold : -1;
        nextTierThreshold = newTier == powerTiers.Length - 1 ? int.MaxValue : powerTiers[newTier + 1].powerThreshold; 

        HCSamplePlayerController.instance.OnPowerTierChanged(newTier);
    }

    /// <summary>
    /// Called when a power pickup is collected by the player.
    /// </summary>
    /// <param name="powerPoints">The value (in power points) of the pickup the player just collected.</param>
    public void OnPowerPickupCollected(int powerPoints)
    {
        currentPowerPoints += powerPoints;
        currentPowerPoints = Mathf.Min(currentPowerPoints, maxPower);

        OnPowerPointsChanged();
    }

    public void OnPowerLevelPickupCollected()
    {
        if (nextTierThreshold != int.MaxValue)
        {
            currentPowerPoints = nextTierThreshold;
            OnPowerPointsChanged();
        }
    }
    public void OnPowerPointsChanged()
    {
        
        for (int i = powerTiers.Length - 1; i >= 0; i--)
        {
            PowerTierDefinition tierDef = powerTiers[i];

            if (currentPowerPoints >= tierDef.powerThreshold)
            {
                // found it
                if (currentPowerTier != i)
                {
                    if (currentPowerTier < i)
                    {
                        // upgrade - play power_tier_upgrade sound
                        AudioManager.PlaySound("power_tier_upgrade"); 
                    } else
                    {
                        // downgrade - don't play anything?
                    }

                    // update power tier
                    SetPowerTier(i);
                }
                break;
            }
        }

        UpdatePowerPointUI();
    }

    private void UpdatePowerPointUI()
    {
        powerPointText.text = $"{currentPowerPoints.ToString()} {((currentPowerTier == powerTiers.Length - 1) ? " MAX" : $"/ {nextTierThreshold}")}";

        // TODO: design a better way than just showing the # and the threshold. gamers hate numbers!
    }

    public void OnUseContinue()
    {
        playerLivesLeft = playerStartingLives;
        playerBombsLeft = playerStartingBombs;
        UpdateLivesUI();
        UpdateBombsUI();
    }
}
