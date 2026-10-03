using UnityEngine;
using System.Collections.Generic;

public class GameManager : MonoBehaviour
{
    #region Static Variables
    public static string SPAWNER_TAG = "spawner";

    #endregion

    #region Singleton
    public static GameManager instance;

    private void Awake()
    {
        instance = this;
    }
    #endregion

    [SerializeField] private GameObject entityInstancePrefab, entityParentPrefab;

    // tag management
    // for optimal performanace - keep lists of entities that are under each tag
    private Dictionary<string, List<EntityInstance>> tagDict = new Dictionary<string, List<EntityInstance>>();

    private List<EntityInstance> activeEntities = new List<EntityInstance>();

    [HideInInspector]
    public EntityManager activeEntityManager;

    // the base instance that is executing all the base level stuff for the entity manager
    private EntityInstance parentInstance;

    [SerializeField] bool enableDebugHotkeys = true;

    private void Start()
    {
        Curtain.instance.DoFrontCurtain(false, 1.5f).setEaseInQuad().setOnComplete(() =>
        {
            RestartGame();
            
        });
    }

    public void RestartGame(bool resetPlayer = true)
    {
        LevelCleanup();
        Spawner.instance.OnGameReset();
        StartLevel(resetPlayer);
        PlayerResourcesManager.instance.OnGameStart();
    }

    /// <summary>
    /// Called when a level ends or when the player dies.
    /// Repools all active entitites in the scene.
    /// </summary>
    private void LevelCleanup()
    {
        if (activeEntityManager != null)
        {
            //Destroy(activeEntityManager.gameObject);
        }

        for (int i = activeEntities.Count - 1; i >= 0; i--)
        {
            activeEntities[i].DespawnInstant();
        }

        activeEntities.Clear();

        // clear tag list as well
        tagDict.Clear();
    }

    /// <summary>
    /// Put all the actual level logic here!!
    /// </summary>
    void StartLevel(bool resetPlayer = true)
    {

        activeEntityManager = CreateEntityManager();

        activeEntityManager.SetVisible(false).SetCollideable(false);

        #region Setup

        // set up tags
        string tag_basic_shot = "basic_shot";
        string tag_enemy = "enemy";
        string tag_basic_enemy_skin = "basic_enemy_skin";
        string tag_big_enemy_skin = "big_enemy_skin";

        activeEntityManager.CreateNewStack()
            .SetStackIdentifer(tag_basic_shot)
            .SetSize(0.4f)
            .SetColor(Color.red)
            .GotoPrevStack()
            .BackMeta_UNINDENT();

        activeEntityManager.CreateNewStack()
          .SetStackIdentifer(tag_enemy)
          .SetDestroyOnScreenExit(false)
          .SetFacingDirection(180)
          .SetMaterialFloat("doWobble", 0) // enemies don't wobble
          .GotoPrevStack()
          .BackMeta_UNINDENT();

        activeEntityManager.CreateNewStack()
           .GotoStackByID(tag_enemy)
          .SetStackIdentifer(tag_basic_enemy_skin)
          .SetSize(0.65f)
          .SetSprite("Fishe")
          .GotoPrevStack()
          .BackMeta_UNINDENT();

        activeEntityManager.CreateNewStack()
          .GotoStackByID(tag_enemy)
         .SetStackIdentifer(tag_big_enemy_skin)
         .SetSize(1.5f)
         .SetSprite("Fishe")
         .GotoPrevStack()
         .BackMeta_UNINDENT();


        // variables used by all stages
        float waitBeforeStageStart = 1f;

        int default_entity_health_low = 5;
        #endregion

        #region Stage 1

        #region Predefined stacks
        // set up our tags


        string tag_s1_e1 = "s1_enemy1";

        // setup our predefined stacks (e.g. for certain enemy types, bullet types, etc. that need special behaviour sets that we pre-arrange
        activeEntityManager.CreateNewStack()
            .SetStackIdentifer(tag_s1_e1)
            .GotoStackByID(tag_basic_enemy_skin) // grab basic enemy skin setup
            .MakeKillable(default_entity_health_low) // health
                             // presuming we're spawning at the top of the screen, move down a few units then start shooting + moving forward
            .DriftRelative(new Vector2(0, -5), 1.5f)
            .WaitRandom(0.5f, 2f)
            .Loop_INDENT(3)
                .CreateNewSpawn_DOUBLE_INDENT(EntityType.Circle, "straight_shots_1", 1, 0)
                        .DoneSpawnDescription_UNINDENT()
                    .GotoStackByID(tag_basic_shot)
                    .FaceTowardsPlayer()
                    .VaryFloatBy(EntityFloatAttribute.facingDirection, 5, 10)
                    .SetSpeed(6)
                    .BackMeta_UNINDENT()
                .SpawnCount(1)
                .EndLoop_UNINDENT()
            .GotoPrevStack()
        .BackMeta_UNINDENT();



        #endregion

        #region Stage 1 First Half

        activeEntityManager
            .Wait(waitBeforeStageStart)

            .CreateNewSpawn_DOUBLE_INDENT(EntityType.Circle, "enemy_line_1", 10, 0)
                    .BindSpawnPositionToFunction((System.Func<float, Vector2>)((float val) =>
                    {
                        return new Vector2(Utilities.Map(val, 0, 1, PlayAreaManager.leftBound + 1, PlayAreaManager.rightBound - 1), PlayAreaManager.topBound + 2);
                    }), FuncTimeType.SpawnIndexRatioArc)
                    .Stagger(0.25f)
                    .DoneSpawnDescription_UNINDENT()
                .GotoStackByID(tag_s1_e1)
                .WaitRandom(0.5f, 2f)
                .TweenSpeed(3, 1.5f)
                .Wait(5)
                .BackMeta_UNINDENT()
            .SpawnRatio(1)

            .Wait(3)

            // spawn big guy, moves slowly down center shooting shots
            .SpawnOne_INDENT()
                .GotoStackByID(tag_big_enemy_skin)
                .MakeKillable(20)
                .SetPosition(0, PlayAreaManager.topBound + 3)
                .SetSpeed(3)
                .TweenSpeed(1, 1.5f, LeanTweenType.easeInOutQuad)
                .Wait(2)
                // guns blazing - 3 shots in an arc straight forward
                .CreateNewSpawnArc_DOUBLE_INDENT(EntityType.Circle, "arc", 3, 0, 45, 0)
                        .DoneSpawnDescription_UNINDENT()
                    .GotoStackByID(tag_basic_shot)
                    .SetSpeed(5)
                    .BackMeta_UNINDENT()
                // shoot in infinite loop
                .Loop_INDENT(-1)
                    .Wait(1.5f)
                    .SpawnRatio(1)
                    .EndLoop_UNINDENT()
                .BackMeta_UNINDENT()
            //

            .Wait(5f)

                                 // spawn a bunch of dudes randomly
            .CreateNewSpawn_DOUBLE_INDENT(EntityType.Circle, "random_guys", 20, 0)
                    .Stagger(1)
                    .DoneSpawnDescription_UNINDENT()
                .GotoStackByID(tag_basic_enemy_skin)
                .MakeKillable(default_entity_health_low)
                .SetPosition((System.Func<DynamicParamContext, float>)((DynamicParamContext ct) =>
                {
                    return Utilities.Map(Random.value, 0, 1, PlayAreaManager.leftBound, PlayAreaManager.rightBound);
                }), PlayAreaManager.topBound + 3)
                .SetBaseBinding(EntityFloatAttribute.speed, new FloatBinding((float t) =>
                {
                    float freq = 2f;
                    float amplitude = 5f;
                    return Utilities.Map(Mathf.Sin(t * freq), -1, 1, 1, amplitude);
                }, BindingCombine.Multiply))
                .Wait(2)
                    .CreateNewSpawn_DOUBLE_INDENT(EntityType.Circle, "straight_shots_2", 1, 0)
                        .DoneSpawnDescription_UNINDENT()
                    .GotoStackByID(tag_basic_shot)
                    .VaryFloatBy(EntityFloatAttribute.facingDirection, 15, 30)
                    .SetSpeed(6)
                    .BackMeta_UNINDENT()
                .SpawnCount(1)
                .BackMeta_UNINDENT()
            .Wait(1f)
            .SpawnRatio(1)
            .Wait(6f)
            // spawn two big guys (formidable) on the left and right
            // then one in the middle (big scary) moving really slow
            // then two more on the side flanking it
            // then spawn crazy orbs doing a sort of sin pattern and shooting out rings of 4 projectiles
            // at this point probably we're good for the midboss

            // spawn big guy, moves slowly down center shooting shots
            .CreateNewSpawn_DOUBLE_INDENT(EntityType.Circle, "big_dude", 1, 0)
                    .BindSpawnPositionToFunction((float t) => { return new Vector2(PlayAreaManager.leftBound * 0.5f, PlayAreaManager.topBound + 3); })
                    .SetMirrorMode(MirrorMode.yAxis)
                    .DoneSpawnDescription_UNINDENT()
                .GotoStackByID(tag_big_enemy_skin)
                .MakeKillable(20)
                .SetSpeed(3)
                .TweenSpeed(1, 1.5f, LeanTweenType.easeInOutQuad)
                .Wait(2)
                // now the 3 shot is in an arc at the player and repeats!
                .CreateNewSpawnArc_DOUBLE_INDENT(EntityType.Circle, "arc", 3, 0, 45, 0)
                        .PointAtPlayer(true)
                        .DoneSpawnDescription_UNINDENT()
                    .GotoStackByID(tag_basic_shot)
                    .SetSpeed(5)
                    .BackMeta_UNINDENT()
                // shoot in infinite loop
                .Loop_INDENT(-1)
                    .Wait(1.5f)
                    .SpawnRatio(1)
                    .EndLoop_UNINDENT()
                .Wait(30)
                .Despawn()
                .BackMeta_UNINDENT()
            .SpawnRatio(1)
            //
            ;


        #endregion

        #region Stage 1 Midboss

        #endregion

        #region Stage 1 Second Half

        #endregion

        #region Stage 1 Boss

        #endregion
        /*
        // lvl 1 boss 1st spellcard?
        activeEntityManager.SetVisible(false)
            .SpawnOne()
            .SetColor(Color.tan)
            .SetSprite("Fishe")
            .SetRotationMode(EntityRotationMode.FacingDirection)
            .SetFacingDirection(180)
            .SetBombImmune(true)
            .MakeKillable(100)
            .SetPosition(0, 4)
            .Wait(1.5f)
            .SetSize(1)
             .Parallel_INDENT("waves")
                .Loop_INDENT(-1)
                    .CreateNewSpawn_DOUBLE_INDENT(EntityType.Circle, "small_wave", 1, 0)
                            .BindSpawnPositionToFunction((float t) => {
                                return new Vector2(0, 0.5f);
                            }, FuncTimeType.SpawnIndex)
                            .SetRadialSymmetry(30)
                            .DoneSpawnDescription_UNINDENT()

                        .SetColor((System.Func<DynamicParamContext, Color>)((DynamicParamContext ct) =>
                            {
                                int rand = ct.entity.radialSymmetryIndex % 3;
                                return rand == 0 ? Color.orange : (rand == 1 ? Color.red : Color.pink);
                            }))
                        .Fade(true, 0.5f)
                        .SetSize(0.8f)
                        .FaceAwayFromParent(0)

                       .TweenFloatAbsolute(EntityFloatAttribute.speed, 2, 0.5f)
                       .Wait(0.5f)
                       .TweenFloatAbsolute(EntityFloatAttribute.speed, 0, 0.5f)
                       .Wait(0.5f)

                        .Wait((System.Func<DynamicParamContext, float>)((DynamicParamContext ct) =>
                            {
                                float freq = 1;
                                float ampl = 1;
                                return (Mathf.Sin(ct.entity.radialSymmetryIndex * freq) * 0.5f + 0.5f) * ampl;
                            }))
                        .TweenFloatAbsolute(EntityFloatAttribute.speed, 3f, 1.5f)

                        .BackMeta_UNINDENT()

                    .SpawnCount(1)
                    .IncrementSpawnRadialOffset(45)

                    .Wait(2f)

                    .EndLoop_UNINDENT()
                .BackMeta_UNINDENT()

            .Parallel_INDENT("moving") // moving in front of the player every few seconds
                .Wait(5)
                .Loop_INDENT(-1)
                    .DriftTo((System.Func<DynamicParamContext, Vector2>)((DynamicParamContext ct) =>
                    {
                        return Vector2.MoveTowards(ct.myPos, new Vector2(PlayerController.xPosition, ct.myY), 2.5f);
                    }), 0.75f)
                    .Wait(1)
                    .EndLoop_UNINDENT()
                .BackMeta_UNINDENT()

            .Parallel_INDENT("rocks") // dropping 'rock' bullets - mines that stop near the bottom of the screen before despawning
                .CreateNewSpawn_DOUBLE_INDENT(EntityType.Circle, "rocks", 1, 0)
                        .Stagger(2f, -0.3f, 0.1f)
                        .DoneSpawnDescription_UNINDENT()
                    .SetColor(Color.gray)
                    .GrowIn(1.5f, 0.5f)
                    .SetMovementDirection(0)
                    .VaryFloatBy(EntityFloatAttribute.movementDirection, -35, 35)
                    .SetSpeed(10)
                    .TweenFloatAbsolute(EntityFloatAttribute.speed, 0, (System.Func<DynamicParamContext, float>)((DynamicParamContext ct) =>
                    {
                        return Random.Range(2.5f, 3.5f);
                    }), LeanTweenType.easeOutSine)
                    .Wait(6)
                    .Fade(false, 0.5f)
                    .Wait(0.5f)
                    .Despawn()
                    .BackMeta_UNINDENT()
                .SpawnCount(int.MaxValue)       
           ;
        */

        #endregion

        parentInstance = SpawnEntity();
        parentInstance.gameObject.name = "PARENT INSTANCE";
        parentInstance.AddTag(SPAWNER_TAG);
        parentInstance.InitEntity(activeEntityManager, 0, 0, 0);

        if (resetPlayer)
        {
            PlayerController.instance.RespawnPlayer(false);
        }

        // setup player shots
        PlayerController.instance.PlayerSetup();
    }

    // Update is called once per frame
    void Update()
    {
        if (enableDebugHotkeys)
        {
            if (Input.GetKeyDown(KeyCode.L))
            {
                RestartGame(false);
            }

            if (Input.GetKeyDown(KeyCode.H))
            {
                if (activeEntityManager != null)
                {
                    activeEntityManager.PrintCurrentStackInfo();
                }
                else
                {
                    Debug.LogError("No active entity manager exists!");
                }

                if (parentInstance != null)
                {
                    parentInstance.PrintStackInfo();
                } else
                {
                    Debug.LogError("No parent instance exists!");
                }
            }
        }
    }

    public void OnEntitySpawned(EntityInstance i)
    {
        activeEntities.Add(i);
    }

    public void OnEntityDespawned(EntityInstance i)
    {
        // might be an unnecessary performance cost to call remove on every despawned projectile... investigate later
        activeEntities.Remove(i);
    }


    public EntityInstance SpawnEntity(EntityType eType = EntityType.Circle)
    {
        string s = Spawner.ENTITY_TYPE_NAME_PREFIX + eType.ToString();
        EntityInstance inst = Spawner.instance.GetFromPool(s).GetComponent<EntityInstance>();
        inst.SetPool(s);
        return inst;
    }

    public void OnTagAdded(EntityInstance i, string tag)
    {
        // NOTE that there is no protection against adding the same entity multiple times to the same tag list
        // (this is for performance)
        // so be wary of accidentally doing that

        if (tagDict.ContainsKey(tag))
        {
            tagDict[tag].Add(i);
        }
        else
        {
            tagDict[tag] = new List<EntityInstance>();
        }
    }

    public void OnTagRemoved(EntityInstance i, string tag)
    {
        if (tagDict.ContainsKey(tag))
        {
            tagDict[tag].Remove(i);
        }
        else
        {
            Debug.LogError($"No list found for tag '{tag}'!");
        }
    }

    public void DespawnAllBullets(bool bomb = false)
    {
        for (int i = activeEntities.Count - 1; i >= 0; i--)
        {
            EntityInstance inst = activeEntities[i];
            if (!inst.HasTag(SPAWNER_TAG))
            {
                inst.Despawn(bomb ? DespawnMode.Bomb : DespawnMode.Standard);
            }
        }
    }

    /// <summary>
    /// Creates and returns a new EntityManager with no pre-added stacks or commands.
    /// </summary>
    /// <returns></returns>
    public EntityManager GetNewEntityManager()
    {
        return Instantiate(entityParentPrefab).GetComponent<EntityManager>();
    }

    /// <summary>
    /// Creates and returns the EntityManager that will handle the main game stack. Adds the despawn and despawn_sweep stacks before returning.
    /// </summary>
    /// <returns></returns>
    private EntityManager CreateEntityManager()
    {
        EntityManager e = GetNewEntityManager();

        e.CreateNewStack()
            .SetStackIdentifer(EntityInstance.DESPAWN_STACK_IDENTIFIER)
            //.SetFloatAttribute(FloatAttribute.speed, 0)
            .SetCollideable(false)
            .RemoveKillable()
            .PlaySound("despawn")
            .Fade(false, 0.15f, LeanTweenType.easeOutSine)
            .Wait(0.15f)
            .DespawnInstant()
            .BackMeta_UNINDENT();

        // despawn sweep
        e.CreateNewStack()
            .SetStackIdentifer(EntityInstance.DESPAWN_SWEEP_STACK_IDENTIFIER)
            .Wait((System.Func<DynamicParamContext, float>)((DynamicParamContext ct) => { /*return Utilities.Map(ct.myY, -ct.playAreaHeight / 2, ct.playAreaHeight / 2, 0.3f, 0f);*/
                return Utilities.Map(Vector2.Distance(ct.myPos, ct.playerPos), 0, Mathf.Max(ct.playAreaWidth, ct.playAreaHeight), 0.5f, 0); // take longer to despawn the closer we are to the player
            }))
            .GotoStackByID(EntityInstance.DESPAWN_STACK_IDENTIFIER)
            .BackMeta_UNINDENT();

        // despawn bomb (from player outwards)
        e.CreateNewStack()
            .SetStackIdentifer(EntityInstance.DESPAWN_BOMB_IDENTIFIER)
            .Wait((System.Func<DynamicParamContext, float>)((DynamicParamContext ct) => { /*return Utilities.Map(ct.myY, -ct.playAreaHeight / 2, ct.playAreaHeight / 2, 0.3f, 0f);*/
                return Utilities.Map(Vector2.Distance(ct.myPos, ct.playerPos), 0, Mathf.Max(ct.playAreaWidth, ct.playAreaHeight), 0, 0.5f); // take longer to despawn the further we are from the player
            }))
            .GotoStackByID(EntityInstance.DESPAWN_STACK_IDENTIFIER)
            .BackMeta_UNINDENT();

        e.CreateNewStack()
            .SetStackIdentifer(EntityInstance.BOSS_DEATH_STACK_IDENTIFIER)
            .DespawnAllSpawned()
            .DoParticles(ParticleType.BossDeathBuildup)
            .SetCollideable(false)
            .RemoveKillable()
            .Loop_INDENT(7)
                .PlaySound("boss_explode_buildup")
                .Wait(0.2f)
                .EndLoop_UNINDENT()
            .PlaySound("boss_explode")
            .DoParticles(ParticleType.BossKilled)
            .DoBossDeathEffects()
            .DespawnInstant()
            .BackMeta_UNINDENT();

        return e;
    }

    public static string GetDespawnStack(DespawnMode despawnMode)
    {
        string targetStack = EntityInstance.DESPAWN_STACK_IDENTIFIER;

        switch (despawnMode) {
            case DespawnMode.Sweep:
                targetStack = EntityInstance.DESPAWN_SWEEP_STACK_IDENTIFIER;
                break;
            case DespawnMode.Bomb:
                targetStack = EntityInstance.DESPAWN_BOMB_IDENTIFIER;
            break;
        }

        return targetStack;
    }

    // don't actually ever call this function, just using it to store old test code we may need to reference later
    private void StuffForReference()
    {
        // BOSS TEST
        /*
        activeEntityManager.SetVisible(false)
            .SpawnOne()
            .SetSize(1)
            .SetBombImmune(true)
            .Wait(1)
            .StartBossCombat("Test Boss", 3)
            .BossPhase_INDENT("", 50, 10)
                .AddOverlayPositionBinding(new Vec2Binding(FunctionLibrary.SinPosition(true, -1, 1, 300), BindingCombine.Add, VecBindingRotationMode.Relative))
                .Loop_INDENT(-1)
                    .Wait(1.5f)
                    .SetColor((System.Func<DynamicParamContext, Color>) ((DynamicParamContext dpc) => { return Random.ColorHSV();}))
                    .EndLoop_UNINDENT()
                .MarkBossPhaseEnd_UNINDENT()
            .FreezeMovement()
            .DriftTo(Vector2.zero, 1)
            .Wait(1)
            .BossPhase_INDENT("Super Ultra Attack (Ultra Awesome)", 50, 10)
                .AddOverlayPositionBinding(new Vec2Binding(FunctionLibrary.SinPosition(false, -1, 1, 300), BindingCombine.Add, VecBindingRotationMode.Relative))
                .Loop_INDENT(-1)
                    .Wait(1.5f)
                    .SetColor((System.Func<DynamicParamContext, Color>) ((DynamicParamContext dpc) => { return Random.ColorHSV();}))
                    .EndLoop_UNINDENT()
                .MarkBossPhaseEnd_UNINDENT()
            .FreezeMovement()
            .DriftTo(Vector2.zero, 1)
            .Wait(1)
            .BossPhase_INDENT("Super Ultra Attack (Ultra Awesome) 2", 50, 10)
                .AddOverlayPositionBinding(new Vec2Binding(FunctionLibrary.SinPosition(true, -1, 1, 300), BindingCombine.Add, VecBindingRotationMode.Relative))
                .Loop_INDENT(-1)
                    .Wait(1.5f)
                    .SetColor((System.Func<DynamicParamContext, Color>) ((DynamicParamContext dpc) => { return Random.ColorHSV();}))
                    .EndLoop_UNINDENT()
                .MarkBossPhaseEnd_UNINDENT()
            .FreezeMovement()
            .DriftTo(Vector2.zero, 1)
            .Wait(1)
             .BossPhase_INDENT("Super Ultra Attack (Ultra Awesome) 3", 50, 10)
                .Wait(0.1f)
                .SetColor((System.Func<DynamicParamContext, Color>) ((DynamicParamContext dpc) => { return Random.ColorHSV();}))
                .MarkBossPhaseEnd_UNINDENT()
            .FreezeMovement()
            .DieBoss()
            ;
        */

        /*
        activeEntityManager
        .SpawnOne()
        .SetColor(Color.green)
        .SetBombImmune(true)
        .SetSize(1)
        .SetSortingOrder(15)
        .Parallel_INDENT("spawn_corkscrew")
                .Loop_INDENT(-1)
                    .CreateNewSpawn_DOUBLE_INDENT(EntityType.Bean, "corkscrew1", 50, 0)
                            .Stagger(0.02f)
                            .BindSpawnPositionToFunction((float t) =>
                            {
                                return new Vector2(0.05f * t * Mathf.Cos(t / 2), 0.05f * t * Mathf.Sin(t / 2));
                                //return new Vector2(3, 1);
                            }, FuncTimeType.SpawnIndex)
                            //.SetRadialSymmetry(3)
                            .DoneSpawnDescription_UNINDENT()
                        .SetRotationMode(EntityRotationMode.MovementDirection)
                       
                        .ClearSymmetry()
                        .MakeKillable(5)
                        .DropOnDeath("PowerPickup", 3)
                
           
                        .FaceAwayFromParent(0)
                        .Fade(true, 0.2f)
                        //.GrowIn(0.7f, 0.2f)
                        .SetSize(0.7f)
                        .WaitRandom(0.5f, 0.75f)
                        //.SetVariable<Vector2>("playerPos", (System.Func<DynamicParamContext, Vector2>)((DynamicParamContext ct) => { return ct.playerPos; }))
                        .Wait(0.25f)
                        //.FaceTowardsLocation((System.Func<DynamicParamContext, Vector2>)((DynamicParamContext ct) => { return ct.entity.GetVariable<Vector2>("playerPos"); }))
                        .PickByIndex_INDENT((int i) => { return i % 2 == 1;  })
                        
                            .TweenFloatAbsolute(EntityFloatAttribute.speed, 2.5f, 1f)

                            .AddOverlayBinding(EntityFloatAttribute.movementDirection,
                            new FloatBinding((float t) =>
                            {
                                // facing direction is rotating at a linear pace
                                return t;
                            }, BindingCombine.Add).ScaleOutput(60))
                        
                             .Wait(2)
                            .Despawn()
                            .SetStackIdentifer("a1")
                            .BackMeta_UNINDENT()
                        .Wait(3)
                        .PickByIndex_INDENT((int i) => { return i % 2 == 0;  }, "a1")
                            .BackMeta_UNINDENT()
                        .BackMeta_UNINDENT()
                    .ResetSpawn()
                    .SpawnRatio(1)
                    .IncrementSpawnRadialOffset(30)
                 
                    .Wait(10f)
                .EndLoop_UNINDENT()


        .BackMeta_UNINDENT() // exit parallel
        

       .Loop_INDENT(-1)
           .Wait(1f)
           .DriftTo(
           (System.Func<DynamicParamContext, Vector2>)((DynamicParamContext context) =>
           {
               return Vector2.MoveTowards(context.myPos, context.playerPos, 0.5f);
           }), 0.5f, LeanTweenType.easeOutSine)
       .EndLoop_UNINDENT()
        ;
        */


        /*
        activeEntityManager.SetVisible(false)
        .SpawnOne()
        .MakeKillable(10)
        .SetDestroySpawnedEntitiesOnDeath(true)
        .SetColor(Color.green)
        .SetFloatAttribute(EntityFloatAttribute.size, 1)
        .SetSortingOrder(15)
            .Parallel("shots")
                .Loop(-1)
                    .CreateNewSpawn(EntityType.Bean, "rapid1", 1, 0)
                        //.Stagger(0.02f, 0f, 0.02f)

                        .BindSpawnPositionToFunction((float t) =>
                        {
                            return new Vector2(0, 0f);
                            //return new Vector2(0.05f * t * Mathf.Cos(t / 2), 0.05f * t * Mathf.Sin(t / 2));
                            //return new Vector2(3, 1);
                        }, FuncTimeType.SpawnIndex)
                        //.PointAtPlayer(true)
                        .SetRadialSymmetry(3)
                        .SetMirrorMode(MirrorMode.yAxis)
                        .SetMirrorSource(MirrorSource.FacingAngle)
                        .SetPlayerSafeguard(false)
                        .DoneSpawnDescription()
                    .Fade(true, 0.1f)
                    .SetRotationMode(EntityRotationMode.ActualMovement)
                    .SetFloatAttribute(EntityFloatAttribute.size, 0.7f)
                    .SetFloatAttribute(EntityFloatAttribute.speed, 4)
                    .SetFloatAttribute(EntityFloatAttribute.movementDirection, 25)
                    .Wait(0.5f)
                    .WaitRandom(0, 0.5f)
                    .ClearSymmetry()
                    .SetRotationMode(EntityRotationMode.MovementDirection)
                    .FaceTowardsPlayer()
                    .SetFloatAttribute(EntityFloatAttribute.speed, 2f)
                    .VaryFloatBy(EntityFloatAttribute.movementDirection, -3f, 3f)
                    .Wait(15)
                    .Despawn()
                    .Back()
                .ResetSpawn()
                //.Branch((System.Func<DynamicParamContext, bool>) ((DynamicParamContext ct) => { return ct.playerX < 0; }))
                    .SpawnCount(1)
                    //.EndBranch()
                .IncrementSpawnRadialOffset(5)
                .Wait(0.25f)
                .EndLoop()
                .Back()
            .Wait(5)
            .DespawnAllSpawned()
        ;
        */



        /*
        levelParent.SetVisible(false)
            .Spawn()
            .SetColor(Color.green)
                .CreateNewSpawnArc("circ1", 50, 0, 360, 0)
                .Stagger(0.5f, -0.05f, 0.2f)
                .DoneSpawnDescription()
                .SetFloatAttribute(FloatAttribute.speed, 10)
                .Wait(3)
                .Despawn()
                .Back()
            .SpawnRatio(5f)
            .Wait(1.5f)
                .CreateNewSpawnArc("arc1", 6, 0, 60, 0)
                .PointAtPlayer(true)
                .DoneSpawnDescription()
                .SetColor(Color.red)
                    .SetFloatAttribute(FloatAttribute.speed, 12)
                    .SetFloatAttribute(FloatAttribute.size, 0.4f)
                    .Wait(3f)
                    .Despawn()
                .Back()
            .Loop(20)
                .SpawnRatio(0.5f)
                .Wait(0.5f)
            .EndLoop()
            ;

        */


        /*
        // THE GRABBER
        currentLevelParent.SetVisible(false)
        .Spawn()
        .SetSprite("TheGrabber")
        .SetDestroyOnScreenExit(false)
        .MakeKillable(100)
        .SetPosition(new Vector2(0, 7))
        .SetAnchorToPosition()
        .BindFloatToFunction(FloatAttribute.xPos, (float t) => { return Mathf.Sin(t * 1.5f) * 3; })
        .Wait(2f)
        .Loop(100)
        .SpawnArcAtPlayer(50, 0, 5, false)
        .SetDestroyOnScreenExit(false)
        .SetFloatAttribute(FloatAttribute.size, 0.3f)
        .SetFloatAttribute(FloatAttribute.speed, 3)
        .SetColor(Color.red)
        .Wait(5)
        .Despawn()
        .Back()
        .Wait(1f)
        .SpawnArc(10, 0, 180, 0, false)
        .SetDestroyOnScreenExit(false)
        .SetFloatAttribute(FloatAttribute.size, 0.3f)
        .SetFloatAttribute(FloatAttribute.speed, 3)
        .SetColor(Color.blue)
        .Wait(5)
        .Despawn()
        .Back()
        .Wait(1f)
        .SpawnArcAtPlayer(0, 0, 10, false)
        .SetDestroyOnScreenExit(false)
        .SetColor(Color.green)
        .SetFloatAttribute(FloatAttribute.size, 0.3f)
        .VaryFloatBy(FloatAttribute.facingDirection, -3, 3)
        .DistributeFloatByIndex(FloatAttribute.speed, 0.25f, 1f)
        .VaryFloatBy(FloatAttribute.speed, -0.1f, 0.1f)
        .Wait(1f)
        .TweenFloatAbsolute(FloatAttribute.speed, 0, 0.5f)
        .Wait(2f)
        .WaitRandom(0, 2f)
        .FaceTowardsPlayer()
        .TweenFloatAbsolute(FloatAttribute.speed, 5, 2)
        .Wait(5f)
        .Despawn()
        .Back()
        .Wait(1f)
        .EndLoop()
        ;
        */

        /*
        .SpawnRadial(10)
        .SetFloatAttribute(FloatAttributes.size, 0.5f)
        .SetStackIdentifer("one")

        .PickByIndex((int ind) => { return ind % 2 == 0; })
        .SetFloatAttribute(FloatAttributes.speed, 1)
        .Wait(2f)
        .SetFloatAttribute(FloatAttributes.speed, 0)
        .WaitRandom(0, 0.75f)
        .FaceTowardsPlayer()
        .SetFloatAttribute(FloatAttributes.speed, 5)
        .Wait(3f)
        .Despawn()

        .GotoStackMeta("one")
        .Loop(20)
        .SetFloatAttribute(FloatAttributes.speed, 5)
        .TweenFloatAbsolute(FloatAttributes.speed, 0, 0.5f)
        .Wait(0.5f)
        .EndLoop()
        .Despawn()
        ;
        */


        /*
         * debug - prints the whole stack
        int s = 0;
        foreach (List<BehaviourCommand> stack in levelParent.stacks)
        {
            print($"stack {s}:");

            foreach (BehaviourCommand bc in stack)
            {
                print(bc.command);
            }
            s++;
        }
        */

        /*
activeEntityManager.SetVisible(false)
    .SpawnOne()
    .SetColor(Color.green)
    .CreateNewSpawn(EntityType.Bean, "test-wiggle-1", 1, 0)
        //.SetRadialSymmetry(3)
        //.SetMirrorMode(MirrorMode.yAxis)
        //.SetMirrorSpawnMode(MirrorSpawnMode.All)
        .DoneSpawnDescription()
        .SetRotationMode(EntityRotationMode.MovementDirection)
        .SetSize(1)
        .SetSpeed(2)
        .AddOverlayBinding(EntityFloatAttribute.movementDirection,
            new FloatBinding(FunctionLibrary.Sin(-20, 20, 600), BindingCombine.Add))
        .Wait(1f)
        .AddOverlayBinding(EntityFloatAttribute.movementDirection,
            new FloatBinding((float t) =>
            {
                // facing direction is rotating at a linear pace
                return t;
            }, BindingCombine.Add).ScaleOutput(70))
        .Back()
    .SpawnCount(1)

    .Wait(3f)
    .CreateNewSpawn(EntityType.Bean, "test-wiggle-2", 1, 0)
        //.SetRadialSymmetry(3)
        //.SetMirrorMode(MirrorMode.yAxis)
        //.SetMirrorSpawnMode(MirrorSpawnMode.All)
        .DoneSpawnDescription()
        .SetSize(1)
        .SetSpeed(2)
        //.SetFaceMovementDirection(true)
        .SetRotationMode(EntityRotationMode.ActualMovement)
        .AddOverlayBinding(EntityFloatAttribute.movementDirection,
                new FloatBinding((float t) =>
                {
                    // facing direction is rotating at a linear pace
                    return t;
                }, BindingCombine.Add).ScaleOutput(70))
        .AddOverlayPositionBinding(new Vec2Binding(FunctionLibrary.SinPosition(true, -1, 1, 300), BindingCombine.Add, VecBindingRotationMode.Relative))
        .Wait(15)
        .Despawn()
        .Back()
    .SpawnCount(1)
    .Wait(3f)
    .CreateNewSpawn(EntityType.Bean, "test-wiggle-3", 1, 0)
        //.SetRadialSymmetry(3)
        //.SetMirrorMode(MirrorMode.yAxis)
        //.SetMirrorSpawnMode(MirrorSpawnMode.All)
        .DoneSpawnDescription()
        .SetRotationMode(EntityRotationMode.FacingDirection)
        .SetSize(1)
        .SetSpeed(2)
        .AddOverlayBinding(EntityFloatAttribute.movementDirection,
            new FloatBinding(FunctionLibrary.Sin(-20, 20, 600), BindingCombine.Add))
        .Wait(1f)
        .AddOverlayBinding(EntityFloatAttribute.movementDirection,
            new FloatBinding((float t) =>
            {
                // facing direction is rotating at a linear pace
                return t;
            }, BindingCombine.Add).ScaleOutput(70))
        .AddOverlayBinding(EntityFloatAttribute.facingDirection,
         new FloatBinding((float t) =>
         {
             // facing direction is rotating at a linear pace
             return t;
         }, BindingCombine.Add).ScaleOutput(360 * 2))
        .Back()
    .SpawnCount(1)

    ;

*/

        /*
        levelParent.SetVisible(true)
            .SetAnim("Test")
            ;
        */

        //Level1();
        // bind spawn position test

        /*
        activeEntityManager.SetVisible(false)
        .SpawnOne()
        .SetColor(Color.green)
            .CreateNewSpawn(EntityType.Bean, "corkscrew1", 50, 0)
                .Stagger(0.02f, 0f, 0.02f)
                .BindSpawnPositionToFunction((float t) =>
                {
                    return new Vector2(0.1f * t * Mathf.Cos(t / 2), 0.1f * t * Mathf.Sin(t / 2));
                    //return new Vector2(3, 1);
                }, FuncTimeType.SpawnIndex)
                .DoneSpawnDescription()
            .Fade(true, 0.2f)
            //.GrowIn(0.8f, 0.2f)
            .FaceAwayFromParent(0)
            .SetFloatAttribute(EntityFloatAttribute.speed, 0.0f)
            .Wait(1f)
            .WaitRandom(0, 0.5f)
            .TweenFloatAbsolute(EntityFloatAttribute.speed, 2, 1f)
            .Wait(15)
            .Despawn()
            .Back()
        .SpawnRatio(1f)
        .GotoStackMeta(0) // return to base entity stack
        .Wait(5)
        .DespawnAllBullets() // despawn everything except base entity (+ later, named characters)
        .Wait(1f)
        ;
        */

    }
}
