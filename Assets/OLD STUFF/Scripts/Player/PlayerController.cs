using UnityEngine;
using Unity.Cinemachine;
using System.Collections.Generic;
using UnityEngine.InputSystem;

public class PlayerController : MonoBehaviour
{
    #region Singleton

    public static PlayerController instance;

    private void Awake()
    {
        instance = this;
    }

    #endregion

    #region Static Accessors

    public static float xPosition
    {
        get
        {
            return instance.transform.position.x;
        }
    }

    public static float yPosition
    {
        get
        {
            return instance.transform.position.y;
        }
    }

    public static Vector2 position
    {
        get
        {
            return instance.transform.position;
        }
    }

    #endregion

    private static string BOMB_STACK_ID = "%BOMB%";
    
    [Header("Collision")]
    [SerializeField] private Collider2D collider;

    [Header("Respawning")]
    [SerializeField] private float respawnTime = 1f;
    [SerializeField] private float invulnTime = 2.5f;
    [SerializeField] private Transform respawnStartMarker, respawnEndMarker;
    [SerializeField] private float respawnMarkerReachTime = 1f;
    [SerializeField] private GameObject visualsParent;
    [SerializeField] private Vector2 flashTimeRange = new Vector2(0.1f, 0.5f);

    [HideInInspector]
    public bool dead = true;
    private bool controlLockout = true;
    private bool invuln = false;

    private float respawnTimer, invulnTimer;
    private float invulnFlashTimer;

    [Header("Movement")]
    [SerializeField] private float moveSpeed = 4f;
    [SerializeField] private float focusSpeed = 1f;

    private EntityManager shotManager;

    /// <summary>
    /// Invisible, intangible entity that handles generation of player shots.
    /// </summary>
    private EntityInstance shotEntity;
    
    /// <summary>
    /// Invisible, intangible entity that handles bomb behaviour.
    /// </summary>
    private EntityInstance bombEntity;

    [Header("Sprites")]
    [SerializeField] Animator animator;

    [Header("Effects")]
    [SerializeField] CinemachineImpulseSource deathImpulseSource;
    [SerializeField] CinemachineImpulseSource bombImpulseSource;


    [Header("Bombs")]
    [Tooltip("The time for which the player is invulnerable after bombing. This also functions as the bomb's cooldown time.")]
    [SerializeField] float bombInvulnTime = 3f;
    
    private float bombCooldownTimer;

    // CONTROLS
    private Vector2 move;
    private bool focusHeld = false;
    private bool attackHeld = false;

    private void Start()
    {
        // this prevents the player from being spawned in before the gamemanager says so
        respawnTimer = Time.time + Mathf.Infinity;
        transform.position = respawnStartMarker.position;
        visualsParent.SetActive(false);
    }

    public void PlayerSetup()
    {
        transform.position = respawnStartMarker.position;

        // let gamemanager have command over when the player enters the scene
        // 100000 is an arbitrary number
        respawnTimer = Time.time + 100000f;

        // destroy old shotmanager, create new one
        if (shotManager != null) Destroy(shotManager.gameObject);

        shotManager = GameManager.instance.GetNewEntityManager();

        // define stack for basic player shot definition (so we don't have to repeat this a bunch of times later)
        shotManager
        .CreateNewStack()
            .SetStackIdentifer("player_shot_definition_basic")
            .SetBombImmune(true)
            .SetIsPlayerProjectile(true)
            .SetDamage(1)
            .SetMovementDirection(180)
            .SetSpeed(20)
            .SetSize(0.25f)
            .GotoPrevStack()
        ;


        // DEFINING SHOT PATTERNS FOR EACH POWER TIER
        // as the player picks up power pickups, they will progressively hit thresholds that increase their power tier.
        // each power tier should have an associated shot pattern, so the player shoots more / stronger bullets as their power tier increases.
        // each power tier has its own stack. When PlayerResourcesManager registers that the player has changed power tiers, it calls here and
        // changes the player-shot-stack-traversal's current stack to the correct one for the new power tier.

        // define power tier 0 shot pattern
        shotManager
        .CreateNewStack()
            .SetStackIdentifer(ConstructPowerTierStackIdentifier(0)) // this line is what identifies the stack as a given tier's shot pattern
            .CreateNewSpawn_DOUBLE_INDENT(EntityType.Circle, "pl_t0_1", 1, 0)
                .BindSpawnPositionToFunction((float val) =>
                {
                    return new Vector2(-0.2f, 0.3f);
                }, FuncTimeType.SpawnIndex)
                .SetMirrorMode(MirrorMode.yAxis)
                .SetPlayerSafeguard(false)
                .SetPlayShootSound(false)
                .DoneSpawnDescription_UNINDENT()
                    .GotoStackByID("player_shot_definition_basic")
                    .SetColor(Color.yellow)
                    .BackMeta_UNINDENT()
            .Loop_INDENT(-1)
            .SpawnRatio(1)
            .PlaySound("player_shoot")
            .Wait(0.05f)
            .EndLoop_UNINDENT()
            ;

        // define power tier 1 shot pattern
        shotManager
        .CreateNewStack()
            .SetStackIdentifer(ConstructPowerTierStackIdentifier(1))
            .CreateNewSpawn_DOUBLE_INDENT(EntityType.Circle, "pl_t1_1", 1, 0)
                .BindSpawnPositionToFunction((float val) =>
                {
                    return new Vector2(-0.2f, 0.3f);
                }, FuncTimeType.SpawnIndex)
                .SetMirrorMode(MirrorMode.yAxis)
                .SetPlayerSafeguard(false)
                .SetPlayShootSound(false)
                .DoneSpawnDescription_UNINDENT()
                    .GotoStackByID("player_shot_definition_basic")
                    .SetColor(Color.yellow)
                    .BackMeta_UNINDENT()
            .Loop_INDENT(-1)
            .SpawnRatio(1)
            .PlaySound("player_shoot")
            .Wait(0.05f)
            .EndLoop_UNINDENT()
            ;

        // bomb stack
        shotManager
            .CreateNewStack()
                .SetStackIdentifer(BOMB_STACK_ID)
                .DespawnAllBullets(true)
                .PlaySound("bomb")
            ;

        
        // now that stacks are defined, we create the shot entity and bomb entity
     
        shotEntity = GameManager.instance.SpawnEntity();
        shotEntity.InitEntity(shotManager, shotManager.GetStackIndexById(ConstructPowerTierStackIdentifier(0)), 0, 0, false); // start on power tier 0
        CommandeerEntity(shotEntity);

        bombEntity = GameManager.instance.SpawnEntity();
        bombEntity.InitEntity(shotManager, 0, 0, 0, false);
        CommandeerEntity(bombEntity);

        
        // make sure to create stack traversal last since, on creation, it will instantly executeUntilWait
        // start on power tier 0
        //shotStackTraversal = new EntityInstance.StackTraversal(, 0);

    }

    /// <summary>
    /// Strips all interactible features of a given entity and parents it to the player object.
    /// </summary>
    private void CommandeerEntity(EntityInstance inst)
    {
      
        inst.destroyOnScreenExit = false; // keep it from self-destructing if the player hits the edge of the screen
        inst.SetVisible(false); // make invisible
        inst.AddTag(GameManager.SPAWNER_TAG); // to make sure it doesn't despawn on DespawnAllBullets()
        inst.col.enabled = false; // make intangible
        inst.gameObject.tag = "Untagged"; // remove default "Hostile" tag
        inst.gameObject.name = "PlayerShotEntityInst"; // change name to make it identifiable in scene
        inst.transform.SetParent(transform); // parent it to player
        inst.transform.localPosition = Vector3.zero; // set local position to zero so it's right on top of the player
        inst.bombImmune = true; // make it immune to bombs
    }

    // Update is called once per frame
    void Update()
    {

        if (MenuManager.instance.paused) return;



        if (dead)
        {
            if (Time.time > respawnTimer)
            {
                RespawnPlayer(true);
            }
            else
            {
                return;
            }
        }

        #region Invulnerability
        if (invuln && Time.time < invulnTimer)
        {

            if (Time.time > invulnFlashTimer)
            {
                visualsParent.SetActive(!visualsParent.activeSelf);
                float invulnRatio = (invulnTimer - Time.time) / invulnTime;
                float flashTime = Utilities.GetRangeValue(flashTimeRange, invulnRatio);
                invulnFlashTimer = Time.time + flashTime;
            }

        }
        else if (invuln)
        {
            invuln = false;
            visualsParent.SetActive(true);
        }
        #endregion

        if (controlLockout) return;

        if (bombEntity.AnyTraversalsExecuting())
        {
            bombEntity.UpdateTraversals();

        }


        // there's a bug I can't be bother to figure out that's making the root shot entity move on respawn. can't be bothered to figure that out rn so here's this
        shotEntity.transform.localPosition = Vector3.zero;

        #region Movement

        //float x = Input.GetAxisRaw("Horizontal"), y = Input.GetAxisRaw("Vertical");
        //Vector2 move = Vector2.right * x + Vector2.up * y;

        if (move.magnitude > 1) move.Normalize();

        Vector2 newPos = transform.position;
        newPos += (focusHeld ? focusSpeed : moveSpeed) * Time.deltaTime * move;
        
        if (PlayAreaManager.instance.PointWithinPlayArea(newPos))
        {
            transform.position = newPos;
        }
        else
        {
            transform.position = PlayAreaManager.instance.ConstrainWithinPlayArea(newPos);
        }

        if (animator != null)
        {
            /*
            // set sprite based on movement direction
            bool yPredominant = Mathf.Abs(move.y) > Mathf.Abs(move.x);

            if (move.magnitude > 0.5f)
            {
            
                if (yPredominant)
                {
                    animator.SetInteger("direction", move.y > 0 ? 1 : 0);
                } else
                {
                    animator.SetInteger("direction", move.x > 0 ? 2 : 3);

                }
            }
            else
            {
                animator.SetInteger("direction", 0);
            }
            */
        }

        #endregion

        #region Shooting

        // while not shooting, only update the shotEntity traversals' time variable, but DON'T execute any commands on them
        // while shooting, update as normal (time increment + execute commands if t > nextCommandTimer)
        shotEntity.UpdateTraversals(!attackHeld);


        #endregion
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.CompareTag("Hostile") && !dead && !invuln)
        {
            Die();
        }
        else if (collision.gameObject.CompareTag(Pickup.PICKUP_TAG))
        {
            collision.gameObject.GetComponent<Pickup>().OnPickup();
        }
    }
    
    private void Die()
    {

        // play sound, do particles
        AudioManager.PlaySound("player_death");
        ParticleManager.instance.DoParticles(ParticleType.PlayerKilled, transform.position);

        // shake screen
        deathImpulseSource.GenerateImpulse();

        dead = true;
        collider.enabled = false;

        visualsParent.SetActive(false);

        if (PlayerResourcesManager.instance.OnPlayerDeath())
        {
            respawnTimer = Time.time + respawnTime;
        }
        else
        {
            respawnTimer = Mathf.Infinity;

            // TODO: wait for a second before going to game over screen
        }
    }

    public void OnUseContinue()
    {
        respawnTimer = Time.time;
    }

    public void RespawnPlayer(bool doInvuln)
    {
        dead = false;
        collider.enabled = true;
        transform.position = respawnStartMarker.position;
       
        if (doInvuln)
        {
            invuln = true;
            invulnTimer = Time.time + invulnTime;
        }

        visualsParent.SetActive(true);


        controlLockout = true;
        LeanTween.cancel(gameObject);
        LeanTween.value(gameObject, respawnStartMarker.position, respawnEndMarker.position, respawnMarkerReachTime).setOnUpdate((Vector3 v) =>
        {
            transform.position = v;
        }).setOnComplete(() =>
        {
            controlLockout = false;
        });
    }

    private void TryBomb()
    {
        if (Time.time > bombCooldownTimer && PlayerResourcesManager.instance.CanUseBomb())
        {

            // TODO: later put these both into the bomb stack as commands 
            AudioManager.PlaySound("bomb");
            bombImpulseSource.GenerateImpulse();

            bombCooldownTimer = Time.time + bombInvulnTime;

            invulnTimer = Time.time + bombInvulnTime;
            invuln = true;

            bombEntity.baseStackTraversal.GoToNewStack(shotManager.GetStackIndexById(BOMB_STACK_ID), true);

        } else
        {
            // TODO: play err-err sound effect
            AudioManager.PlaySound("cant_use_bomb");
        }
    }

    /// <summary>
    /// Constructs the name of the power tier stack given the particular tier. 
    /// </summary>
    public static string ConstructPowerTierStackIdentifier(int tier)
    {
        return $"%POWER_TIER_{tier}";
    }

    /// <summary>
    /// Called when the player changes power tiers, this function returns the stack ID of the defined shot pattern closest to the target tier. For example, if tier 4 is requested, but only up to 3 are defined, tier 3's stack ID will be provided.
    /// </summary>

    public string GetStackIDForPowerTier(int tier)
    {
        for (int i = tier; i >= 0; i--)
        {
            string tierStackID = ConstructPowerTierStackIdentifier(i);
            if (shotManager.GetStackIndexById(tierStackID) >= 0)
            {
                if (tier != i)
                {
                    Debug.Log($"No power tier shot pattern stack defined for tier {tier}. Next-highest defined power tier shot pattern ({i}) will be used instead.");
                }
                return tierStackID;
            }
            
        }

        return "";
    }

    public void OnPowerTierChanged(int newTier)
    {

        string targetStack = GetStackIDForPowerTier(newTier);

        if (targetStack == "")
        {
            Debug.LogError("Tried to set player's power tier, but there are no shot patterns defined for any tier!");
            return;
        }

        // stop parallels and send shotEntity to the new stack
        shotManager.StopParallels(shotEntity);
        shotEntity.baseStackTraversal.GoToNewStack(shotManager.GetStackIndexById(targetStack), true);

    }

    #region Input Action Callbacks

    public void OnMove(InputAction.CallbackContext ct)
    {
        // movement input
        move = ct.ReadValue<Vector2>();

        animator.SetFloat("xMove", move.x);
        animator.SetFloat("yMove", move.y);
    }

    public void OnAttack(InputAction.CallbackContext ct)
    {
        // attack / confirm
        if (ct.phase == InputActionPhase.Performed)
        {
            attackHeld = true;  
        }
        else if (ct.phase == InputActionPhase.Canceled)
        {
            attackHeld = false;
        }
    }


    public void OnFocus(InputAction.CallbackContext ct)
    {
        // focus
        if (ct.phase == InputActionPhase.Performed)
        {
            focusHeld = true;
        }
        else if (ct.phase == InputActionPhase.Canceled)
        {
            focusHeld = false;
        }
    }

    public void OnBomb(InputAction.CallbackContext ct)
    {
        
        // bomb
        if (ct.phase == InputActionPhase.Performed)
        {
            if (!MenuManager.instance.paused)
            {
                TryBomb();
            }
        }
    }

    #endregion
}
