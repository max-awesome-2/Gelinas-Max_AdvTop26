using System.Collections;
using System.Collections.Generic;
using System.Reflection;
using UnityEngine;

#if UNITY_EDITOR
using UnityEditor;
#endif

public class HCEntityInstance : Poolable, IUpdateable
{
    #region Static Variables
    public static float ZERO_ANGLE_OFFSET = -90; // makes it so an angle of 0 is facing down

    // default attribute values
    private static float DEFAULT_ENTITY_SIZE = 1;
    private static int DEFAULT_ENTITY_SORTING_ORDER = 10;

    public static string DESPAWN_STACK_IDENTIFIER = "%DESPAWN%";

    public static string BOSS_DEATH_STACK_IDENTIFIER = "%BOSS_DEATH%";

    public static string DESPAWN_SWEEP_STACK_IDENTIFIER = "%DESPAWN_SWEEP%", DESPAWN_BOMB_IDENTIFIER = "%DESPAWN_BOMB%";

    public static string PLAYER_PROJECTILE_TAG = "PlayerProjectile", DEFAULT_TAG = "Hostile";

    /// <summary>
    /// If a shot tries to spawn from an EntitySpawn and it's within this range of the player, its spawn is cancelled.
    /// </summary>
    public static float SHOT_SPAWN_SAFE_DISTANCE = 1f;
    #endregion

    public class StackTraversal
    {
        public int stackIndex;
        public int nextCommandIndex = 0;

        public float t;

        public float nextCommandTimer;

        /// <summary>
        /// Determines whether the current timer can be skipped with player input.
        /// </summary>
        public bool playerCanInterruptWait = false;

        public Stack<LoopTraversal> loopTraversals = new Stack<LoopTraversal>();

        // debug
        public bool printStuff;

        private Stack<int> previousStackIndices = new Stack<int>();
        private Stack<int> previousStackCommandIndices = new Stack<int>();

        public bool cancelled = false;

        /// <summary>
        /// Indicates whether this traversal is still active. If false, it has hit a dead end (or been removed from the traversals list, but in the case that there is no traversals list, this can be used to tell whether this traversal has hit a dead end).
        /// </summary>
        public bool executing = true;

        public string branchId;

        /// <summary>
        /// If this is not null, then this traversal is currently on an AwaitSignal node.
        /// When it receives the specified signal, it will continue.
        /// </summary>
        private SignalTrap activeSignalTrap;

        /// <summary>
        /// If these are not null, then this traversal is currently on an AwaitCondition node.
        /// When the specified trapCondition evaluates to true, it will continue.
        /// </summary>
        private ConditionTrap activeConditionTrap;

        public StackTraversal(int stackIndex, int nextCommandIndex = 0, string branchId = "", bool printStuff = false)
        {
            this.stackIndex = stackIndex;
            this.nextCommandIndex = nextCommandIndex;
            this.branchId = branchId;
            this.printStuff = printStuff;
        }

        public void GoToNewSublist(int targetStackIndex, bool isExternalCommand = false)
        {
            executing = true; // if this traversal is done executing, wake it back up
            previousStackIndices.Push(stackIndex);
            previousStackCommandIndices.Push(nextCommandIndex);

            stackIndex = targetStackIndex;

            SetNextCommandTimer(-1, false);

            // usually we start at -1 because, if this was called in executeuntilwait, index will be incremented immediately after this command is executed
            // we want to start at zero when sending a new stack traversal directly to a stack from an external command (NOT executeuntilwait)
            ResetNextCommandIndex(isExternalCommand);
        }

        public void ResetNextCommandIndex(bool isExternalCommand)
        {
            nextCommandIndex = isExternalCommand ? 0 : -1;
        }

        public void GoToPreviousStack()
        {
            if (previousStackIndices.Count > 0)
            {
                int prevIndex = previousStackIndices.Pop();
                int prevCommandIndex = previousStackCommandIndices.Pop();

                stackIndex = prevIndex;
                nextCommandIndex = prevCommandIndex;
            }
            else
            {
                Debug.LogError("Tried to call GoToPreviousStack on an entity with no previous stacks!");
            }
        }

        public void SetNextCommandTimer(float wait, bool interruptable = false)
        {
            nextCommandTimer = t + wait;
            playerCanInterruptWait = interruptable;
        }

        public void PrintInfo()
        {
            print("(Current traversal)");
            print("Stack index: " + stackIndex);
            print("Next command index: " + nextCommandIndex);
        }

        public void TraverseNext()
        {
            if (printStuff) print("Traversing next");
            nextCommandIndex++;
        }

        public void GetPreviousStackInfo(out int stackIndex, out int nextCommandIndex)
        {
            stackIndex = previousStackIndices.Peek();
            nextCommandIndex = previousStackCommandIndices.Peek();
        }

        public void PopPreviousStackInfo()
        {
            previousStackIndices.Pop();
            previousStackCommandIndices.Pop();
        }

        private class SignalTrap
        {
            public string awaitedSignal;
            public AwaitSignalNode originalNode;
        }

        private class ConditionTrap
        {
            public DynamicParam<bool> trapCondition;
            public float lastCheckTime;
            public float checkInterval;
        }

        public void OnAwaitSignal(string signal, AwaitSignalNode originalNode)
        {
            nextCommandTimer = Mathf.Infinity;
            activeSignalTrap = new SignalTrap() { awaitedSignal = signal, originalNode = originalNode };
        }

        public void OnAwaitCondition(DynamicParam<bool> condition, float checkInterval)
        {
            if (!condition.GetParamValue())
            {
                nextCommandTimer = Mathf.Infinity;

                activeConditionTrap = new ConditionTrap() { trapCondition = condition, lastCheckTime = t, checkInterval = checkInterval };
            }

        }

        public void OnReceiveSignal(string signal, object signalData)
        {
            if (activeSignalTrap != null && activeSignalTrap.awaitedSignal == signal)
            {
                // pass signaldata to original node
                activeSignalTrap.originalNode.signalData = signalData;
                activeSignalTrap.originalNode.outputPorts.PushDatas();

                // clear signal trap and set next command timer to zero
                activeSignalTrap = null;
                nextCommandTimer = 0;
            }
        }

        public bool CheckConditionTrap()
        {
            if (activeConditionTrap == null) return true;

            if (t > activeConditionTrap.lastCheckTime + activeConditionTrap.checkInterval)
            {
                activeConditionTrap.lastCheckTime = t;

                bool condition = activeConditionTrap.trapCondition.GetParamValue();

                if (condition)
                {
                    activeConditionTrap = null;
                    nextCommandTimer = t;
                }

                return condition;
            }

            return false;
        }
    }

    public class LoopTraversal
    {
        /// <summary>
        /// This loop's iterator / counter.
        /// </summary>
        public int i;

        /// <summary>
        /// The maximum that this loop is counting up to.
        /// </summary>
        public int max;

        public bool isPhase;

        // The stack & command index at which the loop began
        // this is necessary to keep in case a loop (somehow) spans across multiple 
        public int startStackIndex;
        public int startCommandIndex;

        public int loopStackIndex;

        public LoopTraversal(int max, int startStackIndex, int startCommandIndex, int loopStackIndex, bool phase = false)
        {
            this.max = max;
            isPhase = phase;

            this.startStackIndex = startStackIndex;
            this.startCommandIndex = startCommandIndex;
            this.loopStackIndex = loopStackIndex;
        }

        /// <summary>
        /// Called when an EndLoop marker is encountered. 
        /// </summary>
        /// <returns>True if this loop should be terminated, false otherwise.</returns>
        public bool OnLoopEnd()
        {
            i++;

            return max > 0 && i >= max;
        }

    }

    public class ExitCondition
    {
        public string exitTo;
        public float timer;

        public ExitCondition(string exitTo, float timer)
        {
            this.exitTo = exitTo;
            this.timer = timer;
        }
    }

    public class HCEntitySpawnInstance
    {
        public HCEntitySpawn spawn;
        public int spawnIndex = 0;

        public float currentStaggerTime;

        private HCEntityInstance spawner;

        // compounds on top of the entityspawn radius
        public float additionalRadialOffset = 0;

        private bool reversed = false;

        public HCEntitySpawnInstance(HCEntitySpawn spawn, HCEntityInstance spawner)
        {
            this.spawn = spawn;
            this.spawner = spawner;
            currentStaggerTime = spawn.baseStaggerTime;

            if (spawn.loopMode == SpawnLoopMode.Reverse)
            {
                spawnIndex = spawn.count;
            }
        }

        public void SpawnOne(int spawnIndex)
        {
            if (spawn.playShootSound) AudioManager.PlaySound("enemy_shoot");
            spawn.SpawnOne(spawnIndex, spawner, additionalRadialOffset);
        }

        public void Reset()
        {
            spawnIndex = 0;
            currentStaggerTime = spawn.baseStaggerTime;
        }

        public void IncStaggerTime()
        {
            currentStaggerTime += spawn.staggerTimeAccel;

            currentStaggerTime = Mathf.Clamp(currentStaggerTime, spawn.minStaggerTime, spawn.maxStaggerTime);
        }

        public void IncSpawnIndex()
        {
            if (spawn.loopMode == SpawnLoopMode.Reverse)
            {
                spawnIndex--;

                if (spawnIndex <= 0)
                {
                    spawnIndex = spawn.count;
                }
            }
            else if (spawn.loopMode == SpawnLoopMode.Repeat)
            {
                spawnIndex++;

                if (spawnIndex >= spawn.count)
                {
                    spawnIndex %= spawn.count;
                }
            }
            else if (spawn.loopMode == SpawnLoopMode.PingPong)
            {
                spawnIndex += reversed ? -1 : 1;

                if ((reversed && spawnIndex <= 0) || (!reversed && spawnIndex >= spawn.count))
                {
                    reversed = !reversed;
                }
            }
        }
    }

    #region Component References
    public SpriteRenderer spriteRen;
    public Collider2D col;
    #endregion

    #region Behaviour Variables
    /*
     * Variables that have to do with reading / executing behaviour commands from our EntityParent.
     */

    /// <summary>
    /// Is true while this entity exists in the scene, false while it is in the pool.
    /// </summary>
    private bool spawned = false;

    /// <summary>
    /// List of current active stack traversals.
    /// Multiple stack traversals that are active at once run in parallel.
    /// </summary>
    public List<StackTraversal> stackTraversals = new List<StackTraversal>();

    /// <summary>
    /// The parent EntityManager from whose hyperchain this instance spawned.
    /// </summary>
    public HCCommandHost commandHost;

    /// <summary>
    /// The player object (retrieved from commandHost.hcManager).
    /// </summary>
    public HCPlayer player;

    /// <summary>
    /// The traversal that is currently being executed.
    /// This is stored so that behaviour commands can reference the current traversal without each of them having to take it as a parameter.
    /// </summary>
    public StackTraversal currentSublistTraversal;

    public StackTraversal baseStackTraversal
    {
        get
        {
            return stackTraversals == null ? null : stackTraversals[0];
        }
    }

    public int spawnIndex;

    public int radialSymmetryIndex = 0;

    /// <summary>
    /// Dictionary of all active BASE bindings to any float variables. Each float attribute can only have one active BASE binding.
    /// A base binding overwrites the base value of the attribute.
    /// </summary>
    public Dictionary<EntityFloatAttribute, FloatBindingInstance> baseFloatBindings = new Dictionary<EntityFloatAttribute, FloatBindingInstance>();

    /// <summary>
    /// Dictionary of all active overlay bindings. The values of these are combined sequentially.
    /// </summary>
    public Dictionary<EntityFloatAttribute, List<FloatBindingInstance>> overlayFloatBindings = new Dictionary<EntityFloatAttribute, List<FloatBindingInstance>>();

    public class FloatBindingInstance : BindingInstance
    {
        public DynamicParam<float> binding;

        public FloatBindingInstance(DynamicParam<float> binding, float startTime, BindingCombine combineType) : base(startTime, combineType)
        {
            this.binding = binding;
            this.startTime = startTime; // this line might not be necessary, idk if the base() above is actually a call that happens or not
            this.combineType = combineType;
        }
    }

    public class Vec2BindingInstance : BindingInstance
    {
        public DynamicParam<Vector2> binding;

        public VecBindingRotationMode rotationMode;

        public Vec2BindingInstance(DynamicParam<Vector2> binding, float startTime, BindingCombine combineType, VecBindingRotationMode rotationMode) : base(startTime, combineType)
        {
            this.binding = binding;
            this.startTime = startTime;
            this.combineType = combineType;
            this.rotationMode = rotationMode;
        }
    }

    public class BindingInstance
    {
        public float startTime;
        public BindingCombine combineType;

        public BindingInstance(float startTime, BindingCombine combineType)
        {
            this.startTime = startTime;
            this.combineType = combineType;
        }
    }

    /// <summary>
    /// The base position binding. Note that, if this is set, it OVERRIDES movement by speed + facingdirection.
    /// </summary>
    public Vec2BindingInstance basePositionBinding;

    public List<Vec2BindingInstance> overlayPositionBindings;


    /// <summary>
    /// Time since this bullet was spawned.
    /// </summary>
    public float timeSinceSpawn = 0;

    /// <summary>
    /// Dictionary of the active spawn instances, accessed by string id.
    /// </summary>
    public Dictionary<string, HCEntitySpawnInstance> spawnInstances = new Dictionary<string, HCEntitySpawnInstance>();

    /// <summary>
    /// The spawnInstance that is currently loaded.
    /// </summary>
    public HCEntitySpawnInstance activeSpawnInstance = null;

    /// <summary>
    /// An update function which can be set to a lambda. 
    /// </summary>
    public System.Action<HCEntityInstance> updateFunc;

    // animation stuff
    public MicroAnim activeAnim;
    public int animFrameIndex;
    public string playOnEnd = "";

    public float nextAnimFrameTimer = 0;

    // tags
    public List<string> tags = new List<string>();

    // entity that spawned this entity
    // NOTE that with the current system we can't dispose of this reference after the parent entity dies, so if we call this AFTER spawnedBy has been re-pooled and respawned, it will refer to a random bullet
    // if this really becomes an issue, just make it so each bullet keeps a list of its spawned bullets and sets their parents to null after despawning
    public HCEntityInstance spawnedBy = null;

    public List<HCEntityInstance> spawnedEntities = new List<HCEntityInstance>();

    public LTDescr currentPositionTween;

    public bool parentedToSpawner
    {
        get
        {
            return _parentedToSpawner;
        }
        set
        {
            if (_parentedToSpawner && !value)
            {
                // just actually parent it. go figure
                transform.parent = spawnedBy.transform;
            }

            _parentedToSpawner = value;
        }
    }

    private bool _parentedToSpawner = false;

    #endregion

    #region Attribute Variables
    /*
     * Variables representing tangible aspects of this entity's behaviour.
     */

    private bool isEditorInstance;

    private string startSpriteName;

    private float movementDirection
    {
        get
        {
            return _movementDirection - ZERO_ANGLE_OFFSET;
        }
        set
        {
            _movementDirection = value + ZERO_ANGLE_OFFSET;
            float rads = _movementDirection * Mathf.Deg2Rad;
            movementVector = new Vector2(Mathf.Cos(rads), Mathf.Sin(rads));
        }
    }
    private float _movementDirection = ZERO_ANGLE_OFFSET;

    private float baseMovementDirection = 0;

    private float facingDirection
    {
        get
        {
            return _facingDirection - ZERO_ANGLE_OFFSET;
        }
        set
        {
            _facingDirection = value + ZERO_ANGLE_OFFSET;
            float rads = _facingDirection * Mathf.Deg2Rad;
            facingVector = new Vector2(Mathf.Cos(rads), Mathf.Sin(rads));
        }
    }

    private float _facingDirection = ZERO_ANGLE_OFFSET;

    private float baseFacingDirection = 0;

    private Vector2 facingVector = new Vector2(0, -1);

    public EntityRotationMode rotationMode = EntityRotationMode.FacingDirection;

    /// <summary>
    /// Faces a given direction in local space, applying symmetry before changing the entity's rotation.
    /// </summary>
    private void FaceDirectionLocal(Vector2 direction)
    {

        if (mirrorVertically)
        {
            Vector3 perpSymmetryAxis = Quaternion.AngleAxis(90, Vector3.forward) * symmetryAxis;

            //symmetryPos.y = -symmetryPos.y;
            direction = Utilities.ReflectPoint(direction, perpSymmetryAxis);
        }
        if (mirrorHorizontally)
        {
            //direction.x = -direction.x;

            direction = Utilities.ReflectPoint(direction, symmetryAxis);
        }

        transform.localRotation = Quaternion.LookRotation(Vector3.forward, Quaternion.AngleAxis(radialOffset * (((mirrorHorizontally || mirrorVertically) && !(mirrorHorizontally && mirrorVertically)) ? -1 : 1), Vector3.forward) * direction);
    }

    /// <summary>
    /// Faces a given direction in world space, presuming symmetry is already applied.
    /// </summary>
    private void FaceDirection(Vector2 direction)
    {
        transform.rotation = Quaternion.LookRotation(Vector3.forward, direction);
    }

    private float size
    {
        get
        {
            return _size;
        }
        set
        {
            _size = value;
            transform.localScale = Vector3.one * size;
        }
    }


    private float _size = 1;

    public float baseSize = 1;


    public Vector3 movementVector = Vector3.zero;

    private float speed = 0;

    public float baseSpeed = 0;

    public Dictionary<EntityFloatAttribute, LTDescr> activeAttributeTweens = new Dictionary<EntityFloatAttribute, LTDescr>();

    /// <summary>
    ///  If true, this entity will be destroyed if it exits the screen.
    /// </summary>
    public bool destroyOnScreenExit = true;

    // base position unmodified by overlay position bindings
    public Vector3 basePosition;

    /// <summary>
    /// Permanently offsets this entity's facingDirection. Set in EntitySpawn.
    /// </summary>
    public float radialOffset
    {
        get
        {
            return _radialOffset;
        }
        set
        {
            _radialOffset = value;
            movementDirection = _movementDirection - ZERO_ANGLE_OFFSET;
        }
    }

    private float _radialOffset;

    /// <summary>
    /// Mirror around the Y axis.
    /// </summary>
    public bool mirrorHorizontally;

    /// <summary>
    /// Mirror around the X axis.
    /// </summary>
    public bool mirrorVertically;

    /// <summary>
    /// The origin around which symmetry operations will be calculated. Is set by EntitySpawn.
    /// </summary>
    public Vector3 symmetryOrigin;

    /// <summary>
    /// Axis around which mirroring takes place. Is set by EntitySpawn.
    /// </summary>
    public Vector3 symmetryAxis = Vector3.down;

    public Dictionary<System.Type, Dictionary<string, object>> varDict;

    /// <summary>
    /// If set to true, on despawn, this entity will despawn all entities that it spawned.
    /// </summary>
    public bool destroySpawnedEntitiesOnDeath = false;

    /// <summary>
    /// The damage this projectile will deal to an enemy that it hits (this is only relevant to player shots).
    /// </summary>
    public float damage = 0;

    public bool isPlayerProjectile
    {
        get
        {
            return _isPlayerProjectile;
        }
        set
        {
            _isPlayerProjectile = value;

            if (value)
            {
                gameObject.tag = PLAYER_PROJECTILE_TAG;
            }
            else
            {
                gameObject.tag = DEFAULT_TAG;
            }
        }
    }

    private bool _isPlayerProjectile = false;

    /// <summary>
    /// If true, this entity instance will automatically update all its stacktraversals every frame.
    /// </summary>
    public bool doAutomaticSTUpdate = true;

    public bool despawning = false;

    private Vector2 posLastFrame;

    /// <summary>
    /// Indicates which stack this entity should head to on its death (specifically for killable entities). Set with SetOnDeath HCF.
    /// </summary>
    public int onDeathStack = -1;

    [System.Serializable]
    public class EntityDrop
    {
        public string poolName;
        public int count;
        public EntityDrop(string poolName, int count)
        {
            this.poolName = poolName;
            this.count = count;
        }
    }

    public List<EntityDrop> drops;

    /// <summary>
    ///  If true, a bomb will not destroy this entity. 
    /// </summary>
    public bool bombImmune = false;

    #endregion

    public void InitEntity(HCCommandHost commandHost, int stackIndex, int spawnIndex, int radialSymmetryIndex, bool doAutomaticSTUpdate = true, bool isEditorInstance = false)
    {

        this.isEditorInstance = isEditorInstance;

        this.doAutomaticSTUpdate = doAutomaticSTUpdate;

        commandHost.hcManager.OnEntitySpawned(this);

        spawned = true;

        this.commandHost = commandHost;
        player = commandHost.hcManager.player;

        // get component references
        spriteRen = GetComponent<SpriteRenderer>();
        col = GetComponent<Collider2D>();

        startSpriteName = spriteRen.sprite.name;

        //spriteRen.color = Random.ColorHSV();

        // reset vars
        stackTraversals = new List<StackTraversal>();

        this.spawnIndex = spawnIndex;

        this.radialSymmetryIndex = radialSymmetryIndex;

        basePosition = transform.position;

        posLastFrame = transform.position;

        // set shader phase
        MaterialPropertyBlock mpb = new MaterialPropertyBlock();
        mpb.SetFloat("phase", Random.Range(0, 100));
        spriteRen.SetPropertyBlock(mpb);

        // create first stack traversal
        stackTraversals.Add(new StackTraversal(stackIndex, 0));

        if (doAutomaticSTUpdate)
        {
            // execute all commands up until next wait 
            ExecuteUntilWait(stackTraversals[0], this.commandHost, stackTraversals, this, out currentSublistTraversal, 0);
        }

    }


    private void Update()
    {

        if (!isEditorInstance)
        {
            // if we're in play mode, update normally.
            DoUpdateBehaviour(null);
        }

    }

    // cached time & deltaTime from the last time that Update was called
    private float deltaTime, timeSinceStart;


    /// <summary>
    /// Contains the behaviour that should be executed on update.
    /// </summary>
    public void DoUpdateBehaviour(EditorUpdateUtility timer)
    {
        if (!gameObject.activeSelf) return;

        // cache deltatime and time values for functions outside of the update function to use if they need 
        this.deltaTime = timer == null ? Time.deltaTime : timer.deltaTime;
        timeSinceStart = timer == null ? Time.time : timer.time;

        if (!spawned) return;

        if (activeAnim != null && timeSinceSpawn > nextAnimFrameTimer)
        {
            DisplayFrame(activeAnim, animFrameIndex + 1);
        }

        if (updateFunc != null)
        {
            updateFunc(this);
        }

        // increment time used as input for float func bindings
        timeSinceSpawn += deltaTime;

        if (doAutomaticSTUpdate)
        {
            UpdateTraversals();
        }

        // even though we're not traversing right now, we still need to set ourself as the active entity while updating our bindings
        commandHost.SetActiveEntityInstance(this);

        // apply base function bindings
        foreach (EntityFloatAttribute key in baseFloatBindings.Keys)
        {
            FloatBindingInstance inst = baseFloatBindings[key];

            commandHost.SetActiveBindingInstance(inst);
            float val = inst.binding.GetParamValue();
            commandHost.ClearActiveBindingInstance();

            //if (key == FloatAttribute.xPos) val += anchor.x;
            //else if (key == FloatAttribute.yPos) val += anchor.y;

            SetFloat(key, val, true);
        }

        // apply overlay bindings
        speed = ParseFinalAttributeValue(EntityFloatAttribute.speed);
        size = ParseFinalAttributeValue(EntityFloatAttribute.size);
        movementDirection = ParseFinalAttributeValue(EntityFloatAttribute.movementDirection);
        facingDirection = ParseFinalAttributeValue(EntityFloatAttribute.facingDirection);

        basePosition += movementVector * speed * deltaTime;

        ComputePosition();

        commandHost.ClearActiveEntityInstance();


        if (rotationMode == EntityRotationMode.FacingDirection)
        {
            FaceDirectionLocal(facingVector);
        }
        else if (rotationMode == EntityRotationMode.MovementDirection)
        {
            FaceDirectionLocal(movementVector);
        }
        else if (rotationMode == EntityRotationMode.ActualMovement)
        {
            Vector2 currentPos = transform.position;
            Vector2 direc = (currentPos - posLastFrame).normalized;
            if (direc.magnitude > 0) FaceDirection(direc);

            posLastFrame = transform.position;
        }
        else
        {

        }


        // if this entity goes off the screen, despawn it
        if (destroyOnScreenExit && !commandHost.hcManager.playAreaManager.PointWithinPlayArea(transform.position))
        {
            DespawnInstant();
        }


    }

    public void UpdateTraversals(bool timeOnly = false)
    {
        StackTraversal t;

        for (int i = stackTraversals.Count - 1; i >= 0; i--)
        {
            // this can happen if StopParallels is called on a parallel, and then the flow branch ends in the same frame.
            if (stackTraversals.Count == 0) return;

            t = stackTraversals[i];

            // increment timer
            t.t += deltaTime;

            // if timeOnly is true, don't execute - just increment the time variable
            if (timeOnly) continue;

            // check condition trap
            t.CheckConditionTrap();

            // once command timer is done:
            if (t.t > t.nextCommandTimer)
            {
                // execute all commands up until next wait
                ExecuteUntilWait(t, commandHost, stackTraversals, this, out currentSublistTraversal, i);
            }
            else
            {
                // if we are in an interruptible wait (e.g., dialogue) and the player presses the skip button, then skip to the next command
                if (t.playerCanInterruptWait && (Input.GetMouseButtonDown(0) || Input.GetKeyDown(KeyCode.Space)))
                {
                    t.nextCommandTimer = 0;
                    t.playerCanInterruptWait = false;
                    ExecuteUntilWait(t, commandHost, stackTraversals, this, out currentSublistTraversal, i);

                }
            }
        }
    }

    public void ComputePosition()
    {

        // if we have a base position binding, overwrite base position with it
        if (basePositionBinding != null)
        {
            commandHost.SetActiveBindingInstance(basePositionBinding);
            Vector3 bindingOutput = basePositionBinding.binding.GetParamValue();
            commandHost.ClearActiveBindingInstance();

            basePosition = bindingOutput;
        }

        // set transform.position to base position
        transform.localPosition = basePosition;

        // from now on, our base position will be treated as our 'origin' - all overlay bindings will treat it as the origin
        if (overlayPositionBindings != null)
        {
            // parse total position offset from overlay bindings

            transform.localPosition = ParseFinalPositionValue();

        }

        // do mirroring + rotation
        // rotation first

        if (radialOffset > 0 || mirrorHorizontally || mirrorVertically)
        {
            // ROTATE bindingoutput around symmetryorigin
            Vector3 symmetryPos = transform.localPosition;
            symmetryPos = (Quaternion.AngleAxis(radialOffset, Vector3.forward) * (symmetryPos - symmetryOrigin));

            // REFLECT bindingoutput around symmetryorigin
            if (mirrorVertically)
            {
                Vector3 perpSymmetryAxis = Quaternion.AngleAxis(90, Vector3.forward) * symmetryAxis;

                //symmetryPos.y = -symmetryPos.y;
                symmetryPos = Utilities.ReflectPoint(symmetryPos, perpSymmetryAxis);
            }
            if (mirrorHorizontally)
            {
                //symmetryPos.x = -symmetryPos.x;

                symmetryPos = Utilities.ReflectPoint(symmetryPos, symmetryAxis);
            }

            // add origin back
            symmetryPos += symmetryOrigin;
            transform.localPosition = symmetryPos;
        }
    }

    public Vector3 ParseFinalPositionValue()
    {
        if (overlayPositionBindings == null) return basePosition;

        Vector2 positionOverlayOutput = Vector3.zero;

        foreach (Vec2BindingInstance bindingInst in overlayPositionBindings)
        {
            commandHost.SetActiveBindingInstance(bindingInst);
            Vector2 val = bindingInst.binding.GetParamValue();
            commandHost.ClearActiveBindingInstance();

            if (bindingInst.rotationMode == VecBindingRotationMode.Relative)
            {
                //val = Quaternion.Euler(0, 0, _facingDirection) * val;
                val = Utilities.RotatePoint(val, movementDirection);
            }


            switch (bindingInst.combineType)
            {
                case BindingCombine.Add:
                    positionOverlayOutput += val;
                    break;
                case BindingCombine.Subtract:
                    positionOverlayOutput -= val;

                    break;
                case BindingCombine.Multiply:
                    positionOverlayOutput *= val;

                    break;
                case BindingCombine.Divide:
                    positionOverlayOutput /= val;

                    break;
            }

        }

        return basePosition + (Vector3)positionOverlayOutput;
    }

    /// <summary>
    /// Executes the next command immediately, and all subsequent commands up until we either hit a wait command or the end of the stack.
    /// </summary>
    public static void ExecuteUntilWait(StackTraversal t, HCCommandHost commandHost, List<StackTraversal> stackTraversals, HCEntityInstance inst, out StackTraversal currentStackTraversal, int indexInStacksList)
    {
        currentStackTraversal = t;

        // inform the manager that we're starting execution
        commandHost.SetActiveEntityInstance(inst);

        if (t.printStuff)
        {
            print($"{inst.gameObject.name}: traversal index {indexInStacksList} commencing execution");
        }

        BehaviourCommand nextComm = commandHost.GetCommand(t.nextCommandIndex, t.stackIndex);

        int attempts = 0, maxAttempts = 1000;

        while (!(t.nextCommandTimer > t.t) && nextComm != null && !t.cancelled)
        {

            if (t.printStuff)
            {

                print($"traversal index {indexInStacksList}: nextCommandIndex: {t.nextCommandIndex} (stackindex {t.stackIndex})");
            }

            currentStackTraversal = t;

            commandHost.SetActiveEntityInstance(inst);
            nextComm = commandHost.GetCommand(t.nextCommandIndex, t.stackIndex);

            if (t.printStuff && nextComm != null)
            {
                print("nextcomm: " + nextComm.command);
            }

            if (nextComm == null) break;

            attempts++;
            if (attempts >= maxAttempts)
            {
                Debug.LogError("INFINITE LOOP");
                break;
            }
            // skip markers
            if (nextComm.command.StartsWith(HCCommandHost.MARKER_INDICATOR))
            {
                string mText = nextComm.command.Substring(1);

                // todo: change this to a special marker enum?
                if (mText.Equals(HCCommandHost.LOOP_END_TAG) || mText.Equals(HCCommandHost.PHASE_END_TAG))
                {
                    if (t.printStuff) print("Hit loop end tag");
                    OnLoopEnd(t, commandHost);
                }

                t.TraverseNext();

                continue;
            }
            else
            {
                if (t.printStuff)
                {
                    print("executing command: " + nextComm.command);
                }
                ExecuteCommand(nextComm, t, inst);
            }

            // TODO: figure out a way to check whether a command will go to next, or GOTO somewhere else in the stack

            t.TraverseNext();


        }

        if (nextComm == null)
        {
            if (indexInStacksList > 0)
            {
                stackTraversals.Remove(t); // only remove from the stackTraversals list if the list exists AND this is not the base traversal
            }
            else
            {
                t.executing = false; // if there is no stackTraversals list OR this is the base traversal, just set executing to false
            }
        }

        // inform the manager that we're finishing execution
        commandHost.ClearActiveEntityInstance();
    }

    /// <summary>
    /// Executes the given BehaviourCommand.
    /// </summary>
    /// <param name="bc"></param>
    /// <returns></returns>
    public static bool ExecuteCommand(BehaviourCommand bc, StackTraversal t, HCEntityInstance inst)
    {
        //print($"{gameObject.name}: attempting to invoke: {bc.command}");

        // handle wait manually        
        if (bc.command.Equals("Wait"))
        {
            t.nextCommandTimer = t.t + ((DynamicParam<float>)bc.parameters[0]).GetParamValue();
            return false;
            //return true;
        }
        else if (bc.command.Equals("WaitRandom"))
        {
            t.nextCommandTimer = t.t + Random.Range(((DynamicParam<float>)bc.parameters[0]).GetParamValue(), ((DynamicParam<float>)bc.parameters[1]).GetParamValue());
            return false;
            //return true;
        }


        // use reflection to relocate the method on the active entity manager and call it

        // wait a second - THIS MIGHT BE A PROBLEM!!
        // TODO: come back to this later... it's probably better to pass the manager from ExecuteUntilWait and use that.
        // but for now I'm not going to touch it in case I break something.
        HCCommandHost manager = inst.commandHost.hcManager.activeCommandHost;

        if (manager != null)
        {
            MethodInfo m = typeof(HCCommandHost).GetMethod(bc.command);

            if (m == null)
            {
                Debug.LogWarning($"Function named {bc.command} does not exist.");
                return false;
            }

            object[] paramsWithInst = new object[bc.parameters.Length + 1];
            paramsWithInst[bc.parameters.Length] = inst;

            for (int i = 0; i < bc.parameters.Length; i++)
            {
                paramsWithInst[i] = bc.parameters[i];
            }

            if (m.IsGenericMethod)
            {
                m = m.MakeGenericMethod(bc.type);
            }

            m.Invoke(manager, paramsWithInst);


        }
        else
        {
            Debug.LogError("Somehow an EntityInstance is trying to call functions without an active EntityManager?");
        }


        return false;
    }


    /// <summary>
    /// Returns the final value of a given attribute, taking into account its base value, base bindings, and overlay bindings.
    /// </summary>
    public float ParseFinalAttributeValue(EntityFloatAttribute attr)
    {
        float baseValue = GetFloat(attr, true);

        if (baseFloatBindings.ContainsKey(attr))
        {
            FloatBindingInstance bindingInst = baseFloatBindings[attr];

            commandHost.SetActiveBindingInstance(bindingInst);
            baseValue = bindingInst.binding.GetParamValue();
            commandHost.ClearActiveBindingInstance();

        }

        // if any overlay bindings exist, combine them with base value
        int bindCount;
        List<FloatBindingInstance> bindings;

        float outValue = baseValue;

        if (overlayFloatBindings.ContainsKey(attr) && (bindings = overlayFloatBindings[attr]) != null && (bindCount = bindings.Count) > 0)
        {

            float[] overlayBindingOutputs = new float[bindCount];

            BindingCombine[] combineTypes = new BindingCombine[bindCount];

            for (int i = 0; i < bindCount; i++)
            {
                FloatBindingInstance b = bindings[i];

                commandHost.SetActiveBindingInstance(b);
                float funcOutput = b.binding.GetParamValue();
                commandHost.ClearActiveBindingInstance();


                if (b.combineType == BindingCombine.Add)
                {
                    outValue += funcOutput;
                }
                else if (b.combineType == BindingCombine.Subtract)
                {
                    outValue -= funcOutput;
                }
                else if (b.combineType == BindingCombine.Multiply)
                {
                    outValue *= funcOutput;
                }
                else if (b.combineType == BindingCombine.Divide)
                {
                    outValue /= funcOutput;
                }

                // these bits will be for later
                combineTypes[i] = b.combineType;
                overlayBindingOutputs[i] = funcOutput;

            }

        }



        return outValue;
    }

    public static void OnLoopContinue(StackTraversal t, HCCommandHost commandHost)
    {
        // continue is just ending the loop early
        OnLoopEnd(t, commandHost);
    }

    public static void OnLoopBreak(StackTraversal t, HCCommandHost commandHost)
    {
        OnLoopEnd(t, commandHost, true);
    }

    private static void OnLoopEnd(StackTraversal t, HCCommandHost commandHost, bool doBreak = false)
    {

        if (t.loopTraversals.Count > 0)
        {
            var topLoopTraversal = t.loopTraversals.Peek();

            if (doBreak || t.loopTraversals.Peek().OnLoopEnd())
            {
                //print("toplooptraversal commandindex: " + topLoopTraversal.startCommandIndex);

                // so, it's possible that we could have gone through even more new stacks during the loop - for example, a branch statement into a break.
                // to deal with that possibility, we have to keep going through down the branch stack until the branch index and next command index match our 
                // top loop traversal's origin branch index + command index.

                while (!(t.stackIndex == topLoopTraversal.startStackIndex && t.nextCommandIndex == topLoopTraversal.startCommandIndex))
                {

                    t.GoToPreviousStack();
                }

                // terminate loop
                t.loopTraversals.Pop();
            }
            else
            {
                //print("toplooptraversal loopstackindex: " + topLoopTraversal.loopStackIndex);
                // pop stacks until we end up back in the loop stack
                while (t.stackIndex != topLoopTraversal.loopStackIndex)
                {
                    t.GetPreviousStackInfo(out int stackind, out int commandind);
                    //print($"POPPING BACK TO STACK {stackind} COMMAND {commandind}");

                    t.GoToPreviousStack();

                }

                // go back to the top of the loop stack
                t.ResetNextCommandIndex(false);

            }
        }
        else
        {
            Debug.LogWarning("Hit an EndLoop marker, but the loopTraversals stack is empty!");
        }

    }

    public bool HasTag(string t)
    {
        return tags.Count > 0 && tags.Contains(t);
    }

    public void Despawn(DespawnMode despawnMode = DespawnMode.Standard)
    {
        // bomb immunity
        if (despawnMode == DespawnMode.Bomb && bombImmune) return;

        if (despawning) return;
        despawning = true;

        if (spawnedBy != null)
        {
            spawnedBy.spawnedEntities.Remove(this);
        }



        GotoStackInterrupt(commandHost.GetSublistIndexById(HCManager.GetDespawnStack(despawnMode)));
    }

    /// <summary>
    /// Interrupt all current stacktraversals to force the base traversal to the given stack and cal ExecuteUntilWait immediately.
    /// </summary>
    /// <param name="stackIndex"></param>
    private void GotoStackInterrupt(int stackIndex)
    {
        CleanBaseTraversal();

        // TODO: also stop all tweens on this object, but first make sure that none of those tweens are important

        // create new base traversal (necessary to start clean), send to despawn stack
        currentSublistTraversal.cancelled = true;
        currentSublistTraversal = new StackTraversal(stackIndex);
        stackTraversals = new List<StackTraversal>() { currentSublistTraversal };
        currentSublistTraversal.nextCommandIndex = 0;
        ExecuteUntilWait(currentSublistTraversal, commandHost, stackTraversals, this, out currentSublistTraversal, 0);

    }

    private void GotoStackInterrupt(string stackID)
    {
        GotoStackInterrupt(commandHost.GetSublistIndexById(stackID));
    }

    private void CleanBaseTraversal()
    {
        // clear all parallels
        commandHost.StopParallels(false, this);
        currentSublistTraversal.loopTraversals.Clear();
        currentSublistTraversal.SetNextCommandTimer(-Mathf.Infinity, false);
    }

    public void OnDeath(bool dropPickups = true)
    {

        // spawn pickups
        if (dropPickups && drops != null)
        {
            foreach (EntityDrop ed in drops)
            {
                DoDrop(ed.poolName, ed.count);
            }
        }

        // play death sound and death particles
        AudioManager.PlaySound("destroy");
        commandHost.hcManager.particleManager.DoParticles(ParticleType.EnemyDie, transform.position);


        if (onDeathStack == -1)
        {
            DespawnInstant();
        }
        else
        {
            GotoStackInterrupt(onDeathStack);
        }
    }

    public void DoDrop(string poolName, int count)
    {
        for (int i = 0; i < count; i++)
        {
            GameObject g = commandHost.hcManager.spawner.GetFromPool(poolName);

            if (g != null)
            {
                g.transform.position = transform.position;
            }
        }
    }

    public void OnDeathBoss()
    {

        GotoStackInterrupt(BOSS_DEATH_STACK_IDENTIFIER);
    }

    public void DespawnInstant()
    {

        #region On-despawn Actions

        HCEntityInstance inst;
        for (int i = spawnedEntities.Count - 1; i >= 0; i--)
        {
            inst = spawnedEntities[i];

            if (destroySpawnedEntitiesOnDeath)
            {
                inst.Despawn(DespawnMode.Sweep);
            }
            else
            {
                // notify spawned children that we have despawned so it can suck up all our variables before we break the chain
                inst.OnSpawnerDespawned();
            }
        }

        commandHost.hcManager.particleManager.DoParticles(ParticleType.EnemyShotDespawn, transform.position);

        if (spawnedBy != null)
        {
            if (spawnedBy.spawnedEntities.Contains(this))
            {
                spawnedBy.spawnedEntities.Remove(this);
            }
        }
        #endregion

        #region Resetting Variables

        spriteRen.flipX = false;
        spriteRen.flipY = false;

        drops = null;

        bombImmune = false;

        BossHealth bh = GetComponent<BossHealth>();

        if (bh != null) Destroy(bh);

        onDeathStack = -1;

        posLastFrame = Vector3.zero;

        rotationMode = EntityRotationMode.FacingDirection;

        despawning = false;

        damage = 0;

        isPlayerProjectile = false;

        spawnedEntities.Clear();

        destroySpawnedEntitiesOnDeath = false;

        SetBlur(0);

        spawned = false;

        varDict = null;

        mirrorHorizontally = false;
        mirrorVertically = false;

        symmetryOrigin = Vector3.zero;

        symmetryAxis = Vector3.down;

        radialOffset = 0;

        parentedToSpawner = false;

        transform.parent = null;

        spawnedBy = null;

        // rotation
        transform.rotation = Quaternion.identity;

        foreach (string s in tags)
        {
            commandHost.hcManager.OnTagRemoved(this, s);
        }

        tags.Clear();

        //gameObject.name = "EntityInstance(Clone)";

        pool.ReleaseObject(gameObject);

        // notify GameManager so we get removed from the active entity list
        commandHost.hcManager.OnEntityDespawned(this);

        EnemyHealth e = GetComponent<EnemyHealth>();

        if (e != null)
        {
            Destroy(e);
            Destroy(GetComponent<Rigidbody2D>());
        }

        // set values back to defaults
        SetVisible(true);
        stackTraversals.Clear();
        currentSublistTraversal = null;

        // microanims
        activeAnim = null;
        playOnEnd = "";
        animFrameIndex = 0;

        // spawn instances
        spawnInstances.Clear();
        activeSpawnInstance = null;

        timeSinceSpawn = 0;

        // bound functions
        baseFloatBindings.Clear();
        overlayFloatBindings.Clear();

        basePositionBinding = null;
        overlayPositionBindings = null;

        updateFunc = null;

        // sprite
        SetSprite(startSpriteName);

        // tweens
        foreach (LTDescr t in activeAttributeTweens.Values)
        {
            LeanTween.cancel(gameObject, t.id);
        }
        activeAttributeTweens.Clear();

        currentPositionTween = null;

        LeanTween.cancel(gameObject);

        // attributes
        speed = 0;
        baseSpeed = 0;
        SetColor(Color.white);

        SetSortingOrder(DEFAULT_ENTITY_SORTING_ORDER);
        size = DEFAULT_ENTITY_SIZE;
        baseSize = DEFAULT_ENTITY_SIZE;

        movementDirection = 0;
        baseMovementDirection = 0;

        facingDirection = 0;
        baseFacingDirection = 0;

        // components
        spriteRen.enabled = true;
        col.enabled = true;

        basePosition = Vector2.zero;

        transform.position = Vector2.zero;

        #endregion
    }

    public void SetVisible(bool vis)
    {
        spriteRen.enabled = vis;
        col.enabled = vis;
    }


    /// <summary>
    /// Gets the value of a float attribute.
    /// </summary>
    /// <param name="f">The attribute whose value to return.</param>
    /// <param name="getBaseValue">If true, returns the base (before bindings are applied) value of the attribute. Otherwise, returns the final (after bindings are applied) value of the attribute.</param>
    /// <returns></returns>
    public float GetFloat(EntityFloatAttribute f, bool getBaseValue = false)
    {
        switch (f)
        {
            case EntityFloatAttribute.speed:
                return getBaseValue ? baseSpeed : speed;

            case EntityFloatAttribute.movementDirection:
                return getBaseValue ? baseMovementDirection : movementDirection;

            case EntityFloatAttribute.facingDirection:
                return getBaseValue ? baseFacingDirection : facingDirection;

            case EntityFloatAttribute.size:
                return getBaseValue ? baseSize : size;
        }

        Debug.LogError($"Float attribute not returned: {f.ToString()}");

        return 0;
    }

    public void SetFloat(EntityFloatAttribute f, float val, bool setBaseValue = true)
    {
        switch (f)
        {
            case EntityFloatAttribute.speed:
                if (setBaseValue)
                {
                    baseSpeed = val;

                    speed = ParseFinalAttributeValue(EntityFloatAttribute.speed);
                }
                else
                {
                    speed = val;
                }
                break;

            case EntityFloatAttribute.movementDirection:
                if (setBaseValue)
                {
                    baseMovementDirection = val;

                    movementDirection = ParseFinalAttributeValue(EntityFloatAttribute.movementDirection);

                }
                else
                {
                    movementDirection = val;
                }
                break;

            case EntityFloatAttribute.facingDirection:

                if (setBaseValue)
                {
                    baseFacingDirection = val;

                    facingDirection = ParseFinalAttributeValue(EntityFloatAttribute.facingDirection);
                }
                else
                {
                    facingDirection = val;
                }

                break;

            case EntityFloatAttribute.size:
                if (setBaseValue)
                {
                    baseSize = val;

                    // apply size immediately
                    size = ParseFinalAttributeValue(EntityFloatAttribute.size);
                }
                else
                {
                    size = val;
                }
                break;
        }
    }

    public void GotoAnyMarker(string name)
    {
        List<BehaviourCommand> stack = commandHost.instructionSublists[currentSublistTraversal.stackIndex];

        for (int i = 0; i < stack.Count; i++)
        {
            if (stack[i].command.Equals(name))
            {
                currentSublistTraversal.nextCommandIndex = i;
                break;
            }
        }
    }


    /* look at this for the phase task
    public void GotoPhase(params object[] p)
    {
        string phaseName = (string)p[0];
        // search stack for marker

        GotoAnyMarker($"{EntityManager.PHASE_INDICATOR}{phaseName}");
    }
    
    public void AddExitConditionTime(params object[] p)
    {
        currentStackTraversal.exitCons.Add(new ExitCondition((string)p[0], (float)p[1]));
    }

    public void SetDefaultExitPhase(params object[] p)
    {
        currentStackTraversal.defaultExitPhase = (string)p[0];
    }
    */

    public void SetColor(Color c)
    {
        spriteRen.color = c;
    }

    public void SetSprite(string spriteName)
    {
        // get sprite from ResourceLoader
        Sprite spr = commandHost.hcManager.resourceLoader.GetSprite(spriteName);
        if (spr != null)
        {
            spriteRen.sprite = spr;
        }
    }

    public void AddTag(string tag)
    {
        tags.Add(tag);
        commandHost.hcManager.OnTagAdded(this, tag);
    }

    public void FaceTowardsPlayer()
    {
        SetFloat(EntityFloatAttribute.movementDirection, Utilities.VectorToAngle((player.transform.position - transform.position).normalized));
    }

    /// <summary>
    /// Displays a specific frame from a given MicroAnim on this instance's spriterenderer.
    /// </summary>
    /// <param name="m">The MicroAnim to display frames from.</param>
    /// <param name="index">The index of the frame to display.</param>
    private void DisplayFrame(MicroAnim m, int index)
    {
        // on going beyond the last frame, go to the loop frame
        if (index >= m.sprites.Length)
        {
            if (playOnEnd != "")
            {
                index = 0;
                activeAnim = commandHost.hcManager.resourceLoader.GetMicroAnim(playOnEnd);
                playOnEnd = "";
            }
            else
            {
                index = m.loopToIndex;
            }
        }

        if (index != animFrameIndex)
        {

            animFrameIndex = index;

            Sprite s = activeAnim.sprites[animFrameIndex];
            spriteRen.sprite = s;

        }

        nextAnimFrameTimer = timeSinceSpawn + activeAnim.oneFrameTime;

    }

    /// <summary>
    /// Spawns a given number of bullets from a given spawn instance.
    /// </summary>
    /// <param name="count">Number of bullets to spawn.</param>
    /// <param name="spawnInstance">SpawnInstance to spawn bullets from.</param>
    public void SpawnCountFromInstance(int count, HCEntitySpawnInstance spawnInstance)
    {
        if (spawnInstance.spawn.baseStaggerTime > 0 || spawnInstance.spawn.staggerTimeAccel != 0)
        {
            StartCoroutine(SpawnCountCoroutine(count, spawnInstance));
            return;
        }

        HCEntitySpawn sp = spawnInstance.spawn;

        for (int i = 0; i < count; i++)
        {
            SpawnOne(spawnInstance);
        }
    }

    /// <summary>
    /// Spawns bullets over time. Used when we want to spawn from a spawnInstance that has a non-zero stagger time.
    /// </summary>
    /// <param name="count">The number of bullets to spawn from the instance.</param>
    /// <param name="spawnInstance">The spawn instance to spawn bullets from.</param>
    /// <returns></returns>
    private IEnumerator SpawnCountCoroutine(int count, HCEntitySpawnInstance spawnInstance)
    {
        for (int i = 0; i < count; i++)
        {
            SpawnOne(spawnInstance);

            spawnInstance.currentStaggerTime = spawnInstance.spawn.GetUpdatedStaggerTime(spawnInstance.spawnIndex);


            if (spawnInstance.currentStaggerTime > 0) yield return new WaitForSeconds(spawnInstance.currentStaggerTime);
            //spawnInstance.IncStaggerTime();
        }

        yield return null;
    }

    private void SpawnOne(HCEntitySpawnInstance spawnInstance)
    {
        spawnInstance.SpawnOne(spawnInstance.spawnIndex);
        spawnInstance.IncSpawnIndex();
    }

    public void SetSortingOrder(int sortingOrder)
    {
        spriteRen.sortingOrder = sortingOrder;
    }


    private void OnDrawGizmos()
    {

        if (spawned)
        {


            Gizmos.color = Color.red;
            Gizmos.DrawLine(transform.position, transform.position + transform.up * 1);



            Gizmos.color = Color.green;
            Gizmos.DrawLine(transform.position, transform.position + Quaternion.AngleAxis(radialOffset, Vector3.forward) * (Vector3)movementVector * 1);

            Gizmos.color = Color.cyan;
            Gizmos.DrawLine(transform.position, transform.position + symmetryAxis * 1);

            Gizmos.color = Color.orange;
            Gizmos.DrawLine(transform.position, transform.position + (Vector3)movementVector);

#if UNITY_EDITOR
            GUIStyle style = new GUIStyle();
            style.normal.textColor = Color.red;
            /*
            Handles.Label(transform.position + new Vector3(0.25f, 0.4f), $"radialOffset = {radialOffset}", style);
            Handles.Label(transform.position + new Vector3(0.25f, 0.2f), $"movedir: = {movementVector}", style);
            */
            //Handles.Label(transform.position + new Vector3(0.5f, 0.5f), debugFuncOutput.ToString(), style);


#endif
        }

    }

    public int GetCurrentLoopIteration()
    {
        if (currentSublistTraversal != null && currentSublistTraversal.loopTraversals.Count > 0)
        {
            return currentSublistTraversal.loopTraversals.Peek().i;
        }
        else
        {
            return 0;
        }
    }

    public float TryGetHP()
    {
        EnemyHealth hp;
        if ((hp = GetComponent<EnemyHealth>()) != null)
        {
            return hp.currentHP;
        }
        return 0;
    }

    public float TryGetHPRatio()
    {
        EnemyHealth hp;
        if ((hp = GetComponent<EnemyHealth>()) != null)
        {
            return hp.currentHP / hp.maxHP;
        }
        return 0;
    }

    public void SetVariable<T>(string variableName, T value)
    {
        if (varDict == null)
        {
            varDict = new Dictionary<System.Type, Dictionary<string, object>>();
        }

        System.Type varType = typeof(T);

        if (varDict.ContainsKey(varType))
        {
            varDict[varType][variableName] = value;
        }
        else
        {
            varDict[varType] = new Dictionary<string, object>() { { variableName, value } };
        }
    }

    public T GetVariable<T>(string variableName)
    {
        T outVal = SeekVariable<T>(variableName, out bool success);

        if (!success)
        {
            Debug.LogError($"GetVariable<{typeof(T).ToString()}>(name={variableName}) called on entity, but no variable with that name and type is visible in this scope!");
        }

        return outVal;
    }

    public T SeekVariable<T>(string variableName, out bool success)
    {

        if (varDict == null)
        {
            success = false;
        }
        else if (!varDict.ContainsKey(typeof(T)))
        {
            success = false;
        }
        else
        {
            Dictionary<string, object> typeDict = varDict[typeof(T)];

            if (typeDict.ContainsKey(variableName))
            {
                success = true;
                return (T)varDict[typeof(T)][variableName];
            }
            else
            {
                success = false;
            }
        }

        // success has to be false here
        if (spawnedBy == null)
        {
            return default(T);
        }
        else
        {
            return spawnedBy.SeekVariable<T>(variableName, out success);
        }
    }

    public void SetBlur(float blur)
    {
        MaterialPropertyBlock mpb = new MaterialPropertyBlock();
        spriteRen.GetPropertyBlock(mpb);
        mpb.SetFloat("_Blur", blur);
        spriteRen.SetPropertyBlock(mpb);
    }

    /// <summary>
    /// Called when the entity that spawned this entity is despawned. 
    /// </summary>
    public void OnSpawnerDespawned()
    {

        if (parentedToSpawner)
        {
            commandHost.SetParentedToSpawner(false, this);
        }

        // because our link to any parents-of-parents is getting cut off, we need to save ALL the variables in our spawn lineage
        SaveVariablesRecursive(spawnedBy);

        spawnedBy = null;
    }

    private void SaveVariablesRecursive(HCEntityInstance parent, int iterations = 0)
    {
        // go top down so more recent variables with the same name override ones defined higher up
        if (parent.spawnedBy != null)
        {
            if (parent == parent.spawnedBy)
            {
                Debug.LogError($"EntityInstance {parent.name} was spawned by itself! This is likely the result of the player root shot being destroyed by accident.");
                return;
            }
            SaveVariablesRecursive(parent.spawnedBy, iterations + 1);
        }

        Dictionary<System.Type, Dictionary<string, object>> varDictToCopy = parent.varDict;

        // var dict is left as null until the first variable is defined so make sure to check for that possibility
        if (parent.varDict == null)
        {
            return;
        }

        if (varDict == null)
        {
            varDict = new Dictionary<System.Type, Dictionary<string, object>>();
        }

        // save all their variables
        foreach (System.Type definedType in varDictToCopy.Keys)
        {
            Dictionary<string, object> dict = varDictToCopy[definedType];

            // if we don't have a dict for this variable in our vardict, create one
            if (!varDict.ContainsKey(definedType))
            {
                varDict[definedType] = new Dictionary<string, object>();
            }

            // copy values
            foreach (string varName in dict.Keys)
            {
                varDict[definedType][varName] = dict[varName];
            }
        }

        return;
    }

    public void SetRotationMode(EntityRotationMode mode)
    {
        rotationMode = mode;

        if (mode == EntityRotationMode.ActualMovement)
        {
            posLastFrame = transform.position;
        }
    }

    /// <summary>
    /// Used for setting static rotation.
    /// </summary>
    /// <param name="rotationDirection">Rotation direction, in degrees.</param>
    /// <param name="space">If world, rotation will be set to direction. If local, symmetry will be applied before setting rotation.</param>

    public void SetRotation(float rotationDirection, Space space)
    {
        Vector2 direction = Utilities.AngleToVector(rotationDirection);

        if (space == Space.World) FaceDirection(direction);
        else FaceDirectionLocal(direction);
    }

    public void AddDrop(string poolName, int count)
    {
        if (drops == null) drops = new List<EntityDrop>();

        drops.Add(new EntityDrop(poolName, count));
    }

    /// <summary>
    /// Exits out of the current phase.
    /// </summary>
    public void BreakCurrentPhase()
    {
        // stop parallels, clear loop traversals, and skip to phase end marker
        commandHost.StopParallels(false);

        currentSublistTraversal.loopTraversals.Clear();

        currentSublistTraversal.SetNextCommandTimer(-Mathf.Infinity, false);

        // pop loop traversals up until + including the first one that is a phase loop
        bool foundPhaseLoop = false;
        while (!foundPhaseLoop && currentSublistTraversal.loopTraversals.Count > 0)
        {
            LoopTraversal lt = currentSublistTraversal.loopTraversals.Pop();

            foundPhaseLoop = lt.isPhase;
        }

        bool phaseFound = false;

        List<BehaviourCommand> stack = commandHost.instructionSublists[currentSublistTraversal.stackIndex];
        for (int i = currentSublistTraversal.nextCommandIndex; i < stack.Count; i++)
        {
            if (stack[i].command.Equals(HCCommandHost.MARKER_INDICATOR + HCCommandHost.PHASE_END_TAG))
            {
                phaseFound = true;
                currentSublistTraversal.nextCommandIndex = i + 1;
                break;
            }
        }

        if (!phaseFound)
        {
            Debug.LogWarning($"Tried to break out of current phase, but no exit phase markers were found!");
            //t.nextCommandIndex++;
        }

    }

    /// <summary>
    /// Externally force the current stack traversal to wait for the specified period of time.
    /// </summary>
    public void ApplyWait(float time)
    {
        currentSublistTraversal.nextCommandTimer = currentSublistTraversal.t + time;
    }

    /// <summary>
    /// Returns true if ANY of this entity's stack traversals are still currently executing.
    /// </summary>
    public bool AnyTraversalsExecuting()
    {
        foreach (StackTraversal t in stackTraversals)
        {
            if (t.executing) return true;
        }

        return false;
    }

    public void PrintStackInfo()
    {
        currentSublistTraversal.PrintInfo();

        print("manager: " + commandHost);
        var c = commandHost.GetCommand(currentSublistTraversal.nextCommandIndex, currentSublistTraversal.stackIndex);
        print("command: " + c);
        print("command text: " + c.command);
    }

    public void RemoveTraversalById(string traversalId)
    {
        for (int i = stackTraversals.Count - 1; i >= 0; i--)
        {
            if (stackTraversals[i].branchId == traversalId)
            {
                stackTraversals.RemoveAt(i);
            }
        }
    }

    public void ReceiveSignal(HCCommandHost.SignalEmissionMode emissionMode, string signal, object signalData)
    {
        EmitSignal(emissionMode, signal, signalData);

        foreach (StackTraversal s in stackTraversals)
        {
            s.OnReceiveSignal(signal, signalData);
        }
    }

    public void EmitSignal(HCCommandHost.SignalEmissionMode emissionMode, string signal, object signalData)
    {
        if (emissionMode == HCCommandHost.SignalEmissionMode.Children)
        {
            foreach (HCEntityInstance child in spawnedEntities)
            {
                child.ReceiveSignal(emissionMode, signal, signalData);
            }
        }
        else if (emissionMode == HCCommandHost.SignalEmissionMode.Parents)
        {
            if (spawnedBy != null)
            {
                spawnedBy.ReceiveSignal(emissionMode, signal, signalData);
            }
        }


    }

    public void SetBasePosition(Vector3 newPos)
    {
        basePosition = newPos;

        ComputePosition();

    }
}

public enum DespawnMode
{
    /// <summary>
    /// Default option  despawns instantly.
    /// </summary>
    Standard,
    /// <summary>
    /// Entities further from the player despawn first.
    /// </summary>
    Sweep,

    /// <summary>
    /// Entities closer to the player despawn first.
    /// </summary>
    Bomb
}