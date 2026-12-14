using UnityEngine;
using System.Collections.Generic;
using UnityEngine.Events;

public class HCManager : MonoBehaviour
{
    #region Static Variables
    public static string SPAWNER_TAG = "spawner";

    #endregion

    public HCPlayer player;

    public Spawner spawner;

    public PlayAreaManager playAreaManager;

    [SerializeField] UnityEvent onInitialization;

    public ParticleManager particleManager;

    public ResourceLoader resourceLoader;

    [SerializeField] private GameObject entityInstancePrefab, entityParentPrefab;

    // tag management
    // for optimal performanace - keep lists of entities that are under each tag
    private Dictionary<string, List<HCEntityInstance>> tagDict = new Dictionary<string, List<HCEntityInstance>>();

    private List<HCEntityInstance> activeEntities = new List<HCEntityInstance>();

    [HideInInspector]
    public HCCommandHost activeCommandHost;

    // the base instance that is executing all the base level stuff for the entity manager
    private HCEntityInstance rootInstance;

    [SerializeField] bool enableDebugHotkeys = true;

    [SerializeField] HCGraph graphToParse;

    public void SetGraph(HCGraph newGraph)
    {
        graphToParse = newGraph;
    }

    private void Start()
    {
        ManualStart();
    }

    /// <summary>
    /// This exists separately from regular Start() so that it can be called manually in the editor for the preview window.
    /// </summary>
    public void ManualStart()
    {
        // initialize other classes
        resourceLoader.Initialize();

        playAreaManager.Initialize();

        particleManager.Initialize();

        onInitialization.Invoke();

        if (Curtain.instance != null)
        {
            Curtain.instance.DoFrontCurtain(false, 1.5f).setEaseInQuad().setOnComplete(() =>
            {
                RestartGame();
            });
        }
        else
        {
            RestartGame();
        }
    }

    public void RestartGame(bool resetPlayer = true)
    {
        LevelCleanup();
        spawner.OnGameReset();
        StartLevel(resetPlayer);
        if (PlayerResourcesManager.instance != null) PlayerResourcesManager.instance.OnGameStart();
    }

    /// <summary>
    /// Called when a level ends or when the player dies.
    /// Repools all active entitites in the scene.
    /// </summary>
    private void LevelCleanup()
    {
        if (activeCommandHost != null)
        {
            Destroy(activeCommandHost.gameObject);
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
        activeCommandHost = CreateCommandHost();

        activeCommandHost.SetVisible(false).SetCollideable(false);

        // parse the graph
        RuntimeGraphParser.ProcessGraph(graphToParse, activeCommandHost);

        // spawn a host entity for the entity manager
        rootInstance = SpawnEntity();
        activeCommandHost.SetRootInstance(rootInstance);
        rootInstance.gameObject.name = "ROOT INSTANCE";
        rootInstance.InitEntity(activeCommandHost, 0, 0, 0);
        rootInstance.AddTag(SPAWNER_TAG);

        if (resetPlayer)
        {
            player.RespawnPlayer(false);
        }

        // setup player shots
        player.PlayerSetup();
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
                if (activeCommandHost != null)
                {
                    activeCommandHost.PrintCurrentStackInfo();
                }
                else
                {
                    Debug.LogError("No active entity manager exists!");
                }

                if (rootInstance != null)
                {
                    rootInstance.PrintStackInfo();
                } else
                {
                    Debug.LogError("No parent instance exists!");
                }
            }
        }
    }

    public void OnEntitySpawned(HCEntityInstance i)
    {
        activeEntities.Add(i);
    }

    public void OnEntityDespawned(HCEntityInstance i)
    {
        // might be an unnecessary performance cost to call remove on every despawned projectile... investigate later
        activeEntities.Remove(i);
    }


    public HCEntityInstance SpawnEntity(EntityType eType = EntityType.Circle)
    {
        string s = Spawner.ENTITY_TYPE_NAME_PREFIX + eType.ToString();
        HCEntityInstance inst = spawner.GetFromPool(s).GetComponent<HCEntityInstance>();
        return inst;
    }

    public void OnTagAdded(HCEntityInstance i, string tag)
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
            tagDict[tag] = new List<HCEntityInstance>();
        }
    }

    public void OnTagRemoved(HCEntityInstance i, string tag)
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
            HCEntityInstance inst = activeEntities[i];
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
    public HCCommandHost GetNewEntityManager()
    {
        HCCommandHost host = Instantiate(entityParentPrefab, transform).GetComponent<HCCommandHost>();
        host.hcManager = this;
        return host;
    }

    /// <summary>
    /// Creates and returns the EntityManager that will handle the main game stack. Adds the despawn and despawn_sweep stacks before returning.
    /// </summary>
    /// <returns></returns>
    private HCCommandHost CreateCommandHost()
    {
        HCCommandHost e = GetNewEntityManager();

        e.CreateNewSublist()
            .SetSublistIdentifier(HCEntityInstance.DESPAWN_STACK_IDENTIFIER)
            //.SetFloatAttribute(FloatAttribute.speed, 0)
            .SetCollideable(false)
            .RemoveKillable()
            .PlaySound("despawn")
            .Fade(false, 0.15f, LeanTweenType.easeOutSine)
            .Wait(0.15f)
            .DespawnInstant()
            .BackMeta();

        // despawn sweep
        e.CreateNewSublist()
            .SetSublistIdentifier(HCEntityInstance.DESPAWN_SWEEP_STACK_IDENTIFIER)
            .Wait((System.Func<float>)(() => { /*return Utilities.Map(ct.myY, -ct.playAreaHeight / 2, ct.playAreaHeight / 2, 0.3f, 0f);*/
                return Utilities.Map(Vector2.Distance(GameContextUtilities.myPos, GameContextUtilities.playerPos), 0, Mathf.Max(playAreaManager.width, playAreaManager.height), 0.5f, 0); // take longer to despawn the closer we are to the player
            }))
            .GotoStackByID(HCEntityInstance.DESPAWN_STACK_IDENTIFIER)
            .BackMeta();

        // despawn bomb (from player outwards)
        e.CreateNewSublist()
            .SetSublistIdentifier(HCEntityInstance.DESPAWN_BOMB_IDENTIFIER)
            .Wait((System.Func< float>)(() => { /*return Utilities.Map(ct.myY, -ct.playAreaHeight / 2, ct.playAreaHeight / 2, 0.3f, 0f);*/
                return Utilities.Map(Vector2.Distance(GameContextUtilities.myPos, GameContextUtilities.playerPos), 0, Mathf.Max(playAreaManager.width, playAreaManager.height), 0, 0.5f); // take longer to despawn the further we are from the player
            }))
            .GotoStackByID(HCEntityInstance.DESPAWN_STACK_IDENTIFIER)
            .BackMeta();

        e.CreateNewSublist()
            .SetSublistIdentifier(HCEntityInstance.BOSS_DEATH_STACK_IDENTIFIER)
            .DespawnAllSpawned()
            .DoParticles(ParticleType.BossDeathBuildup)
            .SetCollideable(false)
            .RemoveKillable()
            .Loop(7)
                .PlaySound("boss_explode_buildup")
                .Wait(0.2f)
                .EndLoop()
                .BackMeta()
            .PlaySound("boss_explode")
            .DoParticles(ParticleType.BossKilled)
            .DoBossDeathEffects()
            .DespawnInstant()
            .BackMeta();

        return e;
    }

    public static string GetDespawnStack(DespawnMode despawnMode)
    {
        string targetStack = HCEntityInstance.DESPAWN_STACK_IDENTIFIER;

        switch (despawnMode) {
            case DespawnMode.Sweep:
                targetStack = HCEntityInstance.DESPAWN_SWEEP_STACK_IDENTIFIER;
                break;
            case DespawnMode.Bomb:
                targetStack = HCEntityInstance.DESPAWN_BOMB_IDENTIFIER;
            break;
        }

        return targetStack;
    }

    public void EmitUniversalSignal(string signal, object signalData)
    {
        foreach (HCEntityInstance inst in activeEntities)
        {
            inst.ReceiveSignal(HCCommandHost.SignalEmissionMode.All, signal, signalData);
        }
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
