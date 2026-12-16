using System.Collections.Generic;
using System.Reflection;
using Unity.VisualScripting;
using UnityEngine;
using static HCEntityInstance;

public class HCCommandHost : MonoBehaviour
{
    // reference to this scene's hcManager object
    public HCManager hcManager;

    #region Static Variables

    public static string MARKER_INDICATOR = "$";
    public static string LOOP_INDICATOR = "#";
    public static string PHASE_INDICATOR = "%";
    public static string LOOP_END_TAG = "EndLoop";
    public static string PHASE_END_TAG = "EndPhase";

    public static string FUNCTION_NAME_TAG = "*FUNCTION* ";

    #endregion

    #region Persistent Variables
    /*
     * Variables that will need to be referenced at runtime.
     */


    public List<List<BehaviourCommand>> instructionSublists = new List<List<BehaviourCommand>>();

    #endregion

    #region Runtime Variables
    // these are variables that will need to be referenced at runtime for certain calculations

    /// <summary>
    /// The entity instance who is currently executing a command
    /// OR updating its bindings.
    /// It's necessary to keep a reference to this guy so we can calculate binding time.
    /// </summary>
    public HCEntityInstance activeEntityInstance;

    /// <summary>
    /// The root instance. This is used as a reference for the game time.
    /// </summary>
    public HCEntityInstance rootInstance;

    /// <summary>
    /// A reference to this guy is also necessary for calculating binding time.
    /// </summary>
    public HCEntityInstance.BindingInstance activeBindingInstance;

    /// <summary>
    /// A reference to the actively executing command host.
    /// </summary>
    public static HCCommandHost activeCommandHost;


    /// <summary>
    /// 
    /// </summary>
    #endregion

    #region Construction Variables

    /*
     * Variables that will only be used during construction.
     */

    // index of the current stack that behaviours are being added to
    public int currentSublistIndex = 0;

    // index in the current stack of the insert marker
    private int insertMarker = 0;

    public Dictionary<string, int> sublistIds = new Dictionary<string, int>();

    /// <summary>
    /// Holds a reference to the index of the stack we were just previously editing
    /// </summary>
    private Stack<int> prevSublistIndexStack = new Stack<int>();

    public Dictionary<string, HCEntitySpawn> spawns = new Dictionary<string, HCEntitySpawn>();

    #endregion

    public HCCommandHost()
    {
        // add first stack
        instructionSublists.Add(new List<BehaviourCommand>());
        prevSublistIndexStack.Push(0);
    }

    /// <summary>
    /// Adds a command to the stack with the given name and parameters.
    /// </summary>
    /// <param name="commandName"></param>
    /// <param name="parameters"></param>
    public HCCommandHost AddCommandToSublist(string commandName, params object[] parameters)
    {
        //print($"ADDING COMMAND {commandName} TO STACK {currentStackIndex} at index {stacks[currentStackIndex].Count}");
        instructionSublists[currentSublistIndex].Add(new BehaviourCommand(commandName, parameters));

        return this;
    }

    public HCCommandHost AddGenericCommandToSublist(string commandName, System.Type genericType, params object[] parameters)
    {
        instructionSublists[currentSublistIndex].Add(new BehaviourCommand(commandName, parameters).SetGenericType(genericType));

        return this;
    }

    public void InsertCommandIntoSublist(string commandName, params object[] parameters)
    {
        instructionSublists[currentSublistIndex].Insert(insertMarker, new BehaviourCommand(commandName, parameters));
    }

    /// <summary>
    /// Returns the command at the specified index in our behaviour command stack.
    /// </summary>
    /// <param name="index">Index of the command.</param>
    /// <returns>Null if the index is out of bounds of the stack; otherwise returns the command at the given index in the stack.</returns>
    public BehaviourCommand GetCommand(int commandIndex, int sublistIndex)
    {
        #region Error Warnings
        if (instructionSublists == null)
        {
            Debug.LogWarning("Stacks does not exist.");
            return null;
        }
        else if (instructionSublists.Count <= sublistIndex)
        {
            Debug.LogWarning("stackIndex is out of bounds.");
            return null;
        }
        #endregion

        List<BehaviourCommand> sublist = instructionSublists[sublistIndex];

        /*
        print("stackindex: " + stackIndex);
        print("commandindex: " + commandIndex);
        print("stack count: " + stacks.Count);
        print("count in target stack: " + stacks[stackIndex].Count);
        */

        return commandIndex >= sublist.Count ? null : sublist[commandIndex];
    }

    #region Debugging

    /// <summary>
    /// Prints out the current stack index, and ID if it is assigned one.
    /// </summary>
    public void PrintCurrentStackInfo()
    {
        print("current stack index: " + currentSublistIndex);
        print("current stack ID: " + GetSublistIdByIndex(currentSublistIndex));
    }

    #endregion

    #region Behaviour Construction

    /*
     * In order to make behaviour construction simple & intuitive, 
     * it is done using a chain of function calls, chained chronologically
     * in order of how the shots will behave at runtime. For example, 
     * we create an EntityParent parent, then:
     * 
     * parent.SpawnRadial(10) // spawn 10 radial shots
     *  .SetFloat(FloatAttributes.Speed, 5) // initial speed of 5
     *  .Wait(1f) // wait 1 second
     *  .SetFloat(FloatAttributes.Deceleration, 1) // set deceleration / friction
     *  .WaitUntilStopped() // wait until bullet comes to stop
     *  .Wait(5) // wait 5 seconds
     *  .Destroy() // destroy bullets
     *  
     */

    #region Construction Commands
    /*
     * Meta commands that are only used for behaviour stack construction.
     */


    /// <summary>
    /// Adds a new stack and returns its index.
    /// </summary>
    private int AddNewSublist()
    {
        List<BehaviourCommand> newSublist = new List<BehaviourCommand>();
        int newSublistIndex = instructionSublists.Count;
        instructionSublists.Add(newSublist);
        return newSublistIndex;
    }

    public HCCommandHost CreateNewSublist()
    {
        int newSublistIndex = AddNewSublist();

        GotoSublistMeta(newSublistIndex);

        return this;
    }

    public int GetSublistIndexById(string id)
    {
        int sublistId = sublistIds.ContainsKey(id) ? sublistIds[id] : -1;

        if (sublistId == -1)
        {
            Debug.LogError("No sublist found with ID: " + id);
        }

        return sublistId;
    }

    public string GetSublistIdByIndex(int index)
    {

        string id = "NO ID ASSIGNED";

        foreach (string key in sublistIds.Keys)
        {
            if (sublistIds[key] == index)
            {
                id = key;
                break;
            }
        }

        return id;
    }

    public HCCommandHost SetSublistIdentifier(string id, int index = -1)
    {
        sublistIds[id] = index == -1 ? currentSublistIndex : index;
        return this;
    }

    public HCCommandHost GotoSublistMeta(int index)
    {
        currentSublistIndex = index;
        prevSublistIndexStack.Push(index);

        return this;
    }

    public HCCommandHost GotoSublistMeta(string id)
    {
        currentSublistIndex = sublistIds[id];
        prevSublistIndexStack.Push(sublistIds[id]);

        return this;
    }

    public HCCommandHost GotoNextSublistMeta()
    {
        if (currentSublistIndex < instructionSublists.Count - 1)
        {
            currentSublistIndex++;
        }
        else
        {
            Debug.LogWarning("Tried to go to next stack when currentStackIndex was at end of stacks list.");
        }

        return this;
    }

    public HCCommandHost AddMarker(string markerName)
    {

        return AddMarker(markerName, MARKER_INDICATOR);
    }

    private HCCommandHost AddMarker(string markerName, string symbol)
    {
        return AddCommandToSublist($"{symbol}{markerName}");
    }

    public HCCommandHost BackMeta()
    {
        if (prevSublistIndexStack.Count > 1)
        {
            prevSublistIndexStack.Pop();
            currentSublistIndex = prevSublistIndexStack.Peek();
        }
        else
        {
            Debug.LogError("Tried to call Back() with no previous stacks!");
        }

        return this;
    }

    /// <summary>
    /// This version of CreateNewSpawn will wait until the command is reached at runtime in order to create the new spawn.
    /// </summary>

    public HCCommandHost CreateNewSpawn(DynamicParam<EntityType> entityType, System.Action<HCEntitySpawn> modificationAction, DynamicParam<string> id, DynamicParam<int> count, DynamicParam<float> directionOffset, HCEntityInstance inst = null)
    {
        if (inst == null)
        {
            // TODO: check if node is realtime... somehow... if not, then do the old code (creating the spawn here, saving it, then adding a loadspawn command)

            // create a new stack for the spawn and go to it
            int newSublistIndex = AddNewSublist();

            AddCommandToSublist(MethodBase.GetCurrentMethod().Name + "_RUNTIME", entityType, modificationAction, id, count, directionOffset, newSublistIndex);

            GotoSublistMeta(newSublistIndex);
            SetSublistIdentifier(id.GetParamValue());


        }

        return this;
    }

    /// <summary>
    /// This version of CreateNewSpawn will create the spawn at parsetime. It assumes that there are no realtime value arguments.
    /// </summary>
    public HCCommandHost CreateNewSpawnAdvance(DynamicParam<EntityType> entityType, System.Action<HCEntitySpawn> modificationAction, DynamicParam<string> id, DynamicParam<int> count, DynamicParam<float> directionOffset, HCEntityInstance inst = null)
    {
        if (inst == null)
        {

            int newSublistIndex = AddNewSublist();

            CreateEntitySpawn(entityType.GetParamValue(), count.GetParamValue(), directionOffset.GetParamValue(), newSublistIndex, modificationAction, id.GetParamValue());

            AddCommandToSublist(nameof(LoadSpawn_RUNTIME), id, false);

            GotoSublistMeta(newSublistIndex);
            SetSublistIdentifier(id.GetParamValue());


        }

        return this;
    }

    public HCCommandHost CreateNewSpawn_RUNTIME(DynamicParam<EntityType> entityType, System.Action<HCEntitySpawn> modificationAction, DynamicParam<string> id, DynamicParam<int> count, DynamicParam<float> directionOffset, int newStackIndex, HCEntityInstance inst = null)
    {
        if (inst != null)
        {
            int countVal = count.GetParamValue();
            float directionOffsetVal = directionOffset.GetParamValue();
            string idVal = id.GetParamValue();

            if (countVal == 0)
            {
                Debug.LogError("Define Entity Spawn: Count is set to 0. This is not allowed. Ensure that count is set to a number greater than zero.");
            }

            // TODO: get this command to somehow REPLACE itself
            //AddCommandToStack("LoadSpawn", id); -> this works if none of the input values are realtime!!!!!!

            CreateEntitySpawn(entityType.GetParamValue(), countVal, directionOffsetVal, newStackIndex, modificationAction, idVal);

            LoadSpawn_RUNTIME(idVal, true, inst);
        }

        return this;
    }

    public HCCommandHost ModifyLoadedSpawn(System.Action<HCEntitySpawn> modificationAction, HCEntityInstance inst = null)
    {
        if (inst == null)
        {
            AddCommandToSublist(MethodBase.GetCurrentMethod().Name + "_RUNTIME", modificationAction);
        }

        return this;
    }

    public HCCommandHost ModifyLoadedSpawn_RUNTIME(System.Action<HCEntitySpawn> modificationAction, HCEntityInstance inst = null)
    {
        if (inst != null)
        {
            if (inst.activeSpawnInstance != null)
            {
                modificationAction(inst.activeSpawnInstance.spawn);
            } else
            {
                Debug.LogError("ModifyLoadedSpawn called with no loaded spawn!");
            }
        }

        return this;
    }

    private void CreateEntitySpawn(EntityType eType, int countVal, float directionOffsetVal, int newStackIndex, System.Action<HCEntitySpawn> modificationAction, string idVal)
    {
        HCEntitySpawn e = new HCEntitySpawn(eType, this, countVal, directionOffsetVal, newStackIndex);

        // perform the modification lambda on our entity spawn
        // this action will contain all the spawnmodifier calls
        if (modificationAction != null)
        {
            modificationAction(e);
        }

        if (idVal != "")
        {
            if (spawns.ContainsKey(idVal))
            {
                //Debug.LogWarning($"another spawn already exists with the name {idVal} so we're just not gonna put it in the master list.");
                // overwrite it lol
                spawns[idVal] = e;
            }
            else
            {
                spawns.Add(idVal, e);
            }
        }
    }

    /*
    public HCEntitySpawn CreateNewSpawnArc_DOUBLE_INDENT(DynamicParam<EntityType> entityType, DynamicParam<string> id, int count, float directionOffset, float arcSizeDegs, float spawnDistance)
    {
        AddCommandToStack("LoadSpawn", id);

        // create a new stack for the spawn and go to it
        // SET ITS ID TO MATCH THE SPAWN'S ID
        int newStackIndex = AddNewStack();
        GoToStackMeta(newStackIndex);
        SetStackIdentifer(id.GetParamValue());

        HCEntitySpawn e = new EntitySpawnArc(entityType.GetParamValue(), this, newStackIndex, count, directionOffset, arcSizeDegs, spawnDistance);

        string idVal = id.GetParamValue();
        if (idVal != "")
        {
            if (spawns.ContainsKey(idVal))
            {
                Debug.LogWarning($"another spawn already exists with the name {idVal} so we're just not gonna put it in the master list.");
            }
            else
            {
                spawns.Add(idVal, e);
            }
        }

        //EntitySpawnGroup g = new EntitySpawnGroup();
        //g.AddSpawn(e);


        return e;
    }
    */

    #endregion

    #region Stack Runtime Instructions
    /*
     * Commands that will need to be saved in the stack and replicated at runtime.
     */

    /// <summary>
    /// Wait the specified amount of time before continuing down the stack.
    /// </summary>
    /// <param name="time"></param>
    /// <returns></returns>
    [HcConstruction]
    [HCNodeDescription("Pauses for the given amount of time before moving on to the next instruction.")]
    [HCPortTooltip("time", "The number of seconds to pause for.")]
    public HCCommandHost Wait(DynamicParam<float> time)
    {
        return AddCommandToSublist(MethodBase.GetCurrentMethod().Name, time);
    }

    [HcConstruction]
    [HCNodeDescription("Waits a random amount of time between the two specified values before continuing to the next instruction.")]
    [HCPortTooltip("min", "Minimum amount of time to wait (seconds).")]
    [HCPortTooltip("max", "Maximum amount of time to wait (seconds).")]
    public HCCommandHost WaitRandom(DynamicParam<float> min, DynamicParam<float> max)
    {
        return AddCommandToSublist(MethodBase.GetCurrentMethod().Name, min, max);
    }


    /// <summary>
    /// Spawn a single entity. This is mostly a shorthand command - if you're spawning more than one bullet, you should use CreateNewSpawn. 
    /// </summary>
    [HcConstruction(HCNodeType.FlowSplit)]
    [HCNodeDescription("Spawns a single entity at the position of the current active entity. The spawned entity will be assigned to the New Flow Branch.")]
    [HCPortTooltip("entityType", "The type of entity to spawn. These are loaded from the active Spawner's pool configuration.")]
    public HCCommandHost SpawnEntity(EntityType entityType = EntityType.Circle, HCEntityInstance inst = null)
    {
        // construction
        if (inst == null)
        {
            // create a new stack for the newly spawned guys
            int newStackIndex = AddNewSublist();

            // pass the new stack index along with other params
            AddCommandToSublist(nameof(SpawnEntity_RUNTIME), entityType, newStackIndex);

            GotoSublistMeta(newStackIndex);

            return this;
        }

        return null;
    }

    /// <summary>
    /// DO NOT use this to write HC code! This should only be evoked at runtime.
    /// </summary>
    /// <param name="eType"></param>
    /// <param name="in_newStackIndex"></param>
    /// <param name="inst"></param>
    /// <returns></returns>
    public HCCommandHost SpawnEntity_RUNTIME(EntityType eType = EntityType.Circle, int in_newStackIndex = 0, HCEntityInstance inst = null)
    {
        if (inst != null)
        {
            // testing - just spawn 1 guy
            HCEntityInstance i = hcManager.SpawnEntity(eType);

            i.transform.position = inst.transform.position;
            i.InitEntity(hcManager.activeCommandHost, in_newStackIndex, 0, 0);

            return null;
        }

        return null;
    }

    #region OLD SPAWNS

    /*
    public EntityManager SpawnRadial(int count, float phaseOffset = 0, float phaseOffsetRatio = 0, float distance = 0)
    {
        // create a new stack for the newly spawned guys
        int newStackIndex = AddNewStack();

        // pass the new stack index along with other params
        AddCommandToStack(MethodBase.GetCurrentMethod().Name, newStackIndex, count, phaseOffset, phaseOffsetRatio, distance);

        GoToStackMeta(newStackIndex);

        return this;
    }

    public EntityManager SpawnArc(int count, float arcDirection, float arcRadius, float distance, bool spawnRandom)
    {
        // create a new stack for the newly spawned guys
        int newStackIndex = AddNewStack();

        // pass the new stack index along with other params
        AddCommandToStack(MethodBase.GetCurrentMethod().Name, newStackIndex, count, arcDirection, arcRadius, distance, spawnRandom);

        GoToStackMeta(newStackIndex);
        return this;
    }

    public EntityManager SpawnArcAtPlayer(float arcRadius, float distance, int count, bool spawnRandom)
    {
        // create a new stack for the newly spawned guys
        int newStackIndex = AddNewStack();

        // pass the new stack index along with other params
        AddCommandToStack(MethodBase.GetCurrentMethod().Name, newStackIndex, count, arcRadius, distance, spawnRandom);

        GoToStackMeta(newStackIndex);
        return this;
    }
    */

    #endregion

    /// <summary>
    /// Despawns this entity (NOTE - this fades the entity out over a fraction of a second and plays particle effects. If you need to INSTANTLY delete an entity, use DespawnInstant).
    /// </summary>
    [HcConstruction(HCNodeType.FlowTermination)]
    [HCNodeDescription("Despawns this entity.")]
    public HCCommandHost Despawn(HCEntityInstance inst = null)
    {

        // construction 
        if (inst == null)
        {
            return AddCommandToSublist(MethodBase.GetCurrentMethod().Name);
        }

        // runtime
        else
        {
            inst.Despawn();
            return null;
        }
    }

    /// <summary>
    /// Instantly despawns this entity (no particles / animation).
    /// </summary>
    /// <param name="inst"></param>
    /// <returns></returns>
    public HCCommandHost DespawnInstant(HCEntityInstance inst = null)
    {

        // construction 
        if (inst == null)
        {
            return AddCommandToSublist(MethodBase.GetCurrentMethod().Name);
        }

        // runtime
        else
        {
            inst.DespawnInstant();
            return null;
        }
    }

    /// <summary>
    /// Sets the given float attribute to the given value. Note that there are shorthands (SetSize, SetSpeed) for pretty much all the attributes that matter.
    /// </summary>
    public HCCommandHost SetFloatAttribute(EntityFloatAttribute attr, DynamicParam<float> newVal, HCEntityInstance inst = null)
    {
        // construction
        if (inst == null)
        {
            return AddCommandToSublist(MethodBase.GetCurrentMethod().Name, attr, newVal);
        }

        // runtime
        else
        {
            inst.SetFloat(attr, newVal.GetParamValue());

            return null;
        }
    }

    /// <summary>
    /// Sets the position of the entity.
    /// </summary>
    [HcConstruction]
    [HCNodeDescription("Same as SetPosition, but takes a Vector2 instead of the individual x and y components.")]
    public HCCommandHost SetPositionVector(DynamicParam<Vector2> pos, HCEntityInstance inst = null)
    {
        // construction
        if (inst == null)
        {
            return AddCommandToSublist(MethodBase.GetCurrentMethod().Name, pos);
        }

        // runtime
        else
        {
            inst.SetBasePosition(pos.GetParamValue());
            return null;
        }
    }

    [HcConstruction]
    [HCNodeDescription("Sets the X axis position of the active entity.")]
    public HCCommandHost SetX(DynamicParam<float> x, HCEntityInstance inst = null)
    {
        // construction
        if (inst == null)
        {
            return AddCommandToSublist(MethodBase.GetCurrentMethod().Name, x);
        }

        // runtime
        else
        {
            inst.SetBasePosition(new Vector2(x.GetParamValue(), inst.basePosition.y));
            return null;
        }
    }

    [HcConstruction]
    [HCNodeDescription("Sets the Y axis position of the active entity.")]
    public HCCommandHost SetY(DynamicParam<float> y, HCEntityInstance inst = null)
    {
        // construction
        if (inst == null)
        {
            return AddCommandToSublist(MethodBase.GetCurrentMethod().Name, y);
        }

        // runtime
        else
        {
            inst.SetBasePosition(new Vector2(inst.basePosition.x, y.GetParamValue()));
            return null;
        }
    }

    // shorthand for above
    [HcConstruction]
    [HCNodeDescription("Sets the position of the active entity.")]
    public HCCommandHost SetPosition(DynamicParam<float> x, DynamicParam<float> y, HCEntityInstance inst = null)
    {
        // construction
        if (inst == null)
        {
            return AddCommandToSublist(MethodBase.GetCurrentMethod().Name, x, y);
        }

        // runtime
        else
        {
            inst.SetBasePosition(new Vector2(x.GetParamValue(), y.GetParamValue()));

            return null;
        }
    }

    [HcConstruction]
    [HCNodeDescription("Offsets the position of the active entity by the given value.")]
    public HCCommandHost OffsetPosition(DynamicParam<Vector2> offset, HCEntityInstance inst = null)
    {
        // construction
        if (inst == null)
        {
            return AddCommandToSublist(MethodBase.GetCurrentMethod().Name, offset);
        }

        // runtime
        else
        {
            inst.SetBasePosition(inst.basePosition + (Vector3)offset.GetParamValue());
            return null;
        }
    }

    [HcConstruction]
    [HCDefaultParamValue("visible", true)]
    [HCNodeDescription("This node sets the visibility of this entity's SpriteRenderer.")]
    [HCPortTooltip("visible", "Visibility of the SpriteRenderer.")]
    public HCCommandHost SetVisible(DynamicParam<bool> visible, HCEntityInstance inst = null)
    {

        // construction
        if (inst == null)
        {
            return AddCommandToSublist(MethodBase.GetCurrentMethod().Name, visible);

        }

        // runtime
        else
        {
            inst.SetVisible(visible.GetParamValue());
            return null;
        }
    }

    /// <summary>
    /// Binds the base value of an attribute to the given function.
    /// </summary>
    [HcConstruction]
    [HCNodeDescription("Binds the base value of an attribute on the active entity to the given float.")]
    [HCPortTooltip("attribute", "The attribute to bind.")]
    [HCPortTooltip("binding", "The binding to apply. This could be a constant value or a dynamic value that changes over time.")]
    public HCCommandHost SetBaseBinding(EntityFloatAttribute attribute, DynamicParam<float> binding, HCEntityInstance inst = null)
    {

        // construction
        if (inst == null)
        {
            return AddCommandToSublist(MethodBase.GetCurrentMethod().Name, attribute, binding);

        }

        // runtime
        else
        {

            inst.baseFloatBindings[attribute] = new HCEntityInstance.FloatBindingInstance(binding, inst.timeSinceSpawn, BindingCombine.Add);

            return null;
        }
    }

    /// <summary>
    /// Overlays the output of the given function onto the given attribute.
    /// </summary>
    [HcConstruction]
    [HCNodeDescription("Overlays the given float onto the specified attribute of the active entity.")]
    [HCPortTooltip("attribute", "The attribute to modify.")]
    [HCPortTooltip("binding", "The binding to apply. This could be a constant value or a dynamic value that changes over time.")]
    public HCCommandHost AddOverlayBinding(EntityFloatAttribute attribute, DynamicParam<float> binding, BindingCombine combineType, HCEntityInstance inst = null)
    {

        // construction
        if (inst == null)
        {
            return AddCommandToSublist(MethodBase.GetCurrentMethod().Name, attribute, binding, combineType);
        }

        // runtime
        else
        {

            if (inst.overlayFloatBindings.ContainsKey(attribute))
            {
                inst.overlayFloatBindings[attribute].Add(new HCEntityInstance.FloatBindingInstance(binding, inst.timeSinceSpawn, combineType));
            }
            else
            {
                inst.overlayFloatBindings[attribute] = new List<FloatBindingInstance>() { new HCEntityInstance.FloatBindingInstance(binding, inst.timeSinceSpawn, combineType) };
            }
            return null;
        }
    }

    /// <summary>
    /// Binds this entity's base position to the given function.
    /// </summary>
    [HcConstruction]
    [HCNodeDescription("Binds the active entity's base position to the given value.")]
    [HCPortTooltip("binding", "The binding to apply. This could be a constant value or a dynamic value that changes over time.")]
    [HCPortTooltip("rotationMode", "If set to Relative, the output of the binding will be aligned with the active entity's movement direction.")]
    public HCCommandHost SetBasePositionBinding(DynamicParam<Vector2> binding, DynamicParam<VecBindingRotationMode> rotationMode, HCEntityInstance inst = null)
    {

        // construction
        if (inst == null)
        {
            return AddCommandToSublist(MethodBase.GetCurrentMethod().Name, binding, rotationMode);
        }

        // runtime
        else
        {
            inst.basePositionBinding = new HCEntityInstance.Vec2BindingInstance(binding, inst.timeSinceSpawn, BindingCombine.Add, rotationMode.GetParamValue());
            return null;
        }
    }

    /// <summary>
    /// Overlays the output of the given function onto the entity's base position.
    /// </summary>
    [HcConstruction]
    [HCNodeDescription("Overlays the given binding over the active entity's base position.")]
    [HCPortTooltip("binding", "The binding to apply. This could be a constant value or a dynamic value that changes over time.")]
    [HCPortTooltip("rotationMode", "If set to Relative, the output of the binding will be aligned with the active entity's movement direction.")]
    public HCCommandHost AddOverlayPositionBinding(DynamicParam<Vector2> binding, VecBindingRotationMode rotationMode, BindingCombine combineType, HCEntityInstance inst = null)
    {

        // construction
        if (inst == null)
        {
            return AddCommandToSublist(MethodBase.GetCurrentMethod().Name, binding, rotationMode, combineType);
        }

        // runtime
        else
        {

            if (inst.overlayPositionBindings != null)
            {
                inst.overlayPositionBindings.Add(new HCEntityInstance.Vec2BindingInstance(binding, inst.timeSinceSpawn, combineType, rotationMode));
            }
            else
            {
                inst.overlayPositionBindings = new List<Vec2BindingInstance>() { new HCEntityInstance.Vec2BindingInstance(binding, inst.timeSinceSpawn, combineType, rotationMode) };
            }
            return null;
        }

    }

    /// <summary>
    /// Clears the base binding of a given attribute.
    /// </summary>
    [HcConstruction]
    [HCNodeDescription("Clears the base binding from the given attribute on the active entity.")]
    public HCCommandHost ClearBaseBinding(EntityFloatAttribute attribute, HCEntityInstance inst = null)
    {

        // construction
        if (inst == null)
        {
            return AddCommandToSublist(MethodBase.GetCurrentMethod().Name, attribute);
        }

        // runtime
        else
        {
            // apply to base is always true here, since the base binding was consistently setting the base attribute value.

            if (inst.baseFloatBindings.ContainsKey(attribute))
            {
                inst.baseFloatBindings.Remove(attribute);
            }

            return null;
        }

    }

    /// <summary>
    /// Clears all overlay bindings on the given attribute.
    /// </summary>
    [HcConstruction]
    [HCNodeDescription("Clears all overlay bindings from the specified attribute on the active entity.")]
    public HCCommandHost ClearOverlayBindings(EntityFloatAttribute attribute, HCEntityInstance inst = null)
    {

        // construction
        if (inst == null)
        {
            return AddCommandToSublist(MethodBase.GetCurrentMethod().Name, attribute);
        }

        // runtime
        else
        {

            // save the parsed value to the base value (test later to see if this clashes with
            inst.SetFloat(attribute, inst.ParseFinalAttributeValue(attribute));

            if (inst.overlayFloatBindings.ContainsKey(attribute))
            {
                inst.overlayFloatBindings[attribute].Clear();
            }

            return null;
        }

    }

    /// <summary>
    /// Clears this entity's base position binding.
    /// </summary>
    [HcConstruction]
    [HCNodeDescription("Clears the base position binding on the active entity.")]
    public HCCommandHost ClearBasePositionBinding(HCEntityInstance inst = null)
    {

        // construction
        if (inst == null)
        {
            return AddCommandToSublist(MethodBase.GetCurrentMethod().Name);
        }

        // runtime
        else
        {
            // no need to have 'applytobase' here
            inst.basePositionBinding = null;

            return null;
        }

    }

    /// <summary>
    /// Clear all overlay position bindings on this entity.
    /// </summary>
    [HcConstruction]
    [HCNodeDescription("Clears all overlay position bindings on the active entity.")]
    public HCCommandHost ClearOverlayPositionBindings(bool applyToBase = true, HCEntityInstance inst = null)
    {

        // construction
        if (inst == null)
        {
            return AddCommandToSublist(MethodBase.GetCurrentMethod().Name, applyToBase);
        }

        // runtime
        else
        {

            if (applyToBase)
            {
                // it's probably fine to jus do it like this - parsefinalpositionvalue uses the base position binding in its calculation, but
                // if we have a base position binding, it'll return something messed up, but it'll also immediately reset basePosition in the next update loop
                // TODO: make sure that the baseposition binding is updated AFTER executeuntilwait() occurs, that way we don't have any single-frame
                // blinking
                inst.SetBasePosition(inst.ParseFinalPositionValue());
            }

            inst.overlayPositionBindings = null;

            return null;
        }

    }

    /// <summary>
    /// Tween the given attribute from its current value to the given <paramref name="targetValue"/> over <paramref name="time"/>. The specified <paramref name="easeType"/> is applied to the tween.
    /// </summary>
    [HcConstruction]
    [HCNodeDescription("Tweens the given attribute from its current value to the given target value over the specified amount of time.")]
    [HCPortTooltip("attribute", "The attribute to tween. Any pre-existing tweens that are currently acting on this attribute will be cancelled.")]
    [HCPortTooltip("targetValue", "The value to tween the target attribute to.")]
    [HCPortTooltip("time", "The amount of time (seconds) over which the tween will be performed.")]
    [HCPortTooltip("relative", "If true, targetValue will be treated as an offset instead of an absolute target. For example, tweening to a target value of 2 will instead tween the attribute to whatever its initial value was + 2.")]
    [HCPortTooltip("awaitCompletion", "If true, the active entity will wait until the tween is complete to move onto the next instruction. If false, it will move onto the next instruction immediately.")]
    [HCPortTooltip("easeType", "The easing to be applied to the tween. If left as Not Used, the tween will be linear.")]
    [HCDefaultParamValue("awaitCompletion", true)]
    public HCCommandHost TweenFloat(EntityFloatAttribute attribute, DynamicParam<float> targetValue, DynamicParam<float> time, DynamicParam<bool> relative, DynamicParam<bool> awaitCompletion, LeanTweenType easeType = LeanTweenType.notUsed, HCEntityInstance inst = null)
    {

        // construction
        if (inst == null)
        {
            return AddCommandToSublist(MethodBase.GetCurrentMethod().Name, attribute, targetValue, time, relative, awaitCompletion, easeType);
        }

        // runtime
        else
        {
            // if the selected attribute already has a tween going, cancel it
            if (inst.activeAttributeTweens.ContainsKey(attribute))
            {
                LeanTween.cancel(inst.gameObject, inst.activeAttributeTweens[attribute].id);
            }

            float timeValue = time.GetParamValue();

            float origin = inst.GetFloat(attribute, true);
            float target = targetValue.GetParamValue();
            if (relative.GetParamValue()) target += origin;

            // create the tween
            inst.activeAttributeTweens[attribute] = LeanTween.value(inst.gameObject, origin, target, timeValue).setOnUpdate((float val) =>
            {
                inst.SetFloat(attribute, val);
            }).setOnComplete(() =>
            {
                // remove the tween on complete
                inst.activeAttributeTweens.Remove(attribute);
            }).setEase(easeType); // apply ease

            // if await completion is set to true, set next command timer
            if (awaitCompletion.GetParamValue())
            {
                inst.currentSublistTraversal.SetNextCommandTimer(timeValue);
            }

            return null;
        }
    }

    /// <summary>
    /// Shorthand for TweenFloatAbsolute with speed.
    /// </summary>
    [HcConstruction]
    [HCNodeDescription("Tweens the active entity's speed from its current value to the given target value over the specified amount of time.")]
    [HCPortTooltip("targetValue", "The value to tween the target attribute to.")]
    [HCPortTooltip("time", "The amount of time (seconds) over which the tween will be performed.")]
    [HCPortTooltip("relative", "If true, targetValue will be treated as an offset instead of an absolute target. For example, tweening to a target value of 2 will instead tween the attribute to whatever its initial value was + 2.")]
    [HCPortTooltip("awaitCompletion", "If true, the active entity will wait until the tween is complete to move onto the next instruction. If false, it will move onto the next instruction immediately.")]
    [HCPortTooltip("easeType", "The easing to be applied to the tween.")]
    [HCDefaultParamValue("awaitCompletion", true)]
    public HCCommandHost TweenSpeed(DynamicParam<float> targetValue, DynamicParam<float> time, DynamicParam<bool> relative, DynamicParam<bool> awaitCompletion, LeanTweenType easeType = LeanTweenType.easeInOutQuad, HCEntityInstance inst = null)
    {

        // construction
        if (inst == null)
        {
            return AddCommandToSublist(MethodBase.GetCurrentMethod().Name, targetValue, time, relative, awaitCompletion, easeType);
        }

        // runtime
        else
        {
            TweenFloat(EntityFloatAttribute.speed, targetValue, time, relative, awaitCompletion, easeType, inst);

            return null;
        }
    }

    [HcConstruction(HCNodeType.FlowSplit)]
    [HCNodeDescription("This node creates a new parallel flow branch for this entity. The parallel branch is executed CONCURRENTLY with the root flow (like a coroutine). There is no limit to the number of parallel branches that a single entity can run at once.")]
    [HCPortTooltip("branchId", "The unique Id that will be assigned to the new branch. This can be used with StopParallel to stop a specific parallel flow branch. If you don't need to use StopParallel, then you can leave this blank.")]
    public HCCommandHost Parallel(DynamicParam<string> branchId)
    {

        // construction

        int nextStackIndex = AddNewSublist();


        // this is definitely bad practice, but not really any other way to make construction + runtime versions with different signatures
        AddCommandToSublist("Parallel_RUNTIME", nextStackIndex, branchId);

        GotoSublistMeta(nextStackIndex);
        

        return this;
    }

    /// <summary>
    /// This function is for INTERNAL use, DO NOT use it while writing hyperchain manually!
    /// </summary>
    public void Parallel_RUNTIME(int nextStackIndex, DynamicParam<string> branchId, HCEntityInstance inst)
    {
        if (inst != null)
        {
            StackTraversal st = new StackTraversal(nextStackIndex, 0, branchId.GetParamValue());
            inst.stackTraversals.Add(st);
            HCEntityInstance.ExecuteUntilWait(st, inst.commandHost, inst.stackTraversals, inst, out inst.currentSublistTraversal, inst.stackTraversals.Count - 1);

        }
        else
        {
            Debug.LogError("Parellel_RUNTIME called with a null EntityInstance?");
        }
    }

    [HcConstruction]
    [HCNodeDescription("If an active parallel flow branch with the given branchId exists on this entity, it will be stopped instantly.")]
    public HCCommandHost StopParallel(DynamicParam<string> branchId, HCEntityInstance inst = null)
    {

        // construction
        if (inst == null)
        {
            return AddCommandToSublist(MethodBase.GetCurrentMethod().Name, branchId);
        }

        // runtime
        else
        {
            string branchIdVal = branchId.GetParamValue();

            if (branchIdVal != "")
            {
                inst.RemoveTraversalById(branchIdVal);
            }
        }

        return this;
    }

    /// <summary>
    /// Stops all active parallel behaviours on this entity.
    /// </summary>
    /// <param name="inst"></param>
    /// <returns></returns>
    [HcConstruction]
    [HCNodeDescription("This node stops all active parallel flow branches on this entity (created with the Parallel node). ")]
    [HCPortTooltip("takeOverAsMainFlow", "By default, all parallel branches are stopped, but the root flow remains. If this is set to true," +
        " whichever flow this node is in (even if it is a parallel flow branch) will take over as the root flow, and the old root flow branch" +
        " will be discarded along with other parallel branches.")]
    public HCCommandHost StopParallels(DynamicParam<bool> takeOverAsMainFlow, HCEntityInstance inst = null)
    {

        // construction
        if (inst == null)
        {
            return AddCommandToSublist(MethodBase.GetCurrentMethod().Name, takeOverAsMainFlow);
        }

        // runtime
        else
        {
            if (takeOverAsMainFlow.GetParamValue())
            {
                // get rid of all traversals except the currently active one
                for (int i = inst.stackTraversals.Count - 1; i >= 0; i--)
                {
                    var traversal = inst.stackTraversals[i];
                    if (traversal != inst.currentSublistTraversal)
                    {
                        inst.stackTraversals.RemoveAt(i);
                    }
                }

            } else
            {
                // just get rid of all stack traversals except the first one
                for (int i = inst.stackTraversals.Count - 1; i > 0; i--)
                {
                    inst.stackTraversals.RemoveAt(i);
                }

            }

            return null;
        }
    }

    /*
    bad practice I think
    /// <summary>
    /// Forces this entity's active stack traversal to go to the location of the marker specified by the given <paramref name="markerName"/>. If the marker cannot be located, nothing happens.
    /// </summary>
    [HcConstruction]
    public HCCommandHost GotoMarker(string markerName, HCEntityInstance inst = null)
    {

        // construction
        if (inst == null)
        {
            return AddCommandToStack(MethodBase.GetCurrentMethod().Name, markerName);
        }

        // runtime
        else
        {
            // search stack for marker
            inst.GotoAnyMarker($"{HCCommandHost.MARKER_INDICATOR}{markerName}");
            return null;
        }
    }
    */

    /// <summary>
    /// Forces this entity's active stack traversal to go to index 0 of the specified stack.
    /// </summary>
    [HcConstruction]
    [HCNodeDescription("Forces the active entity's instruction traversal to go the first instruction in the instruction sublist at the specified index of the master instruction list.")]
    public HCCommandHost GotoList(int index, HCEntityInstance inst = null)
    {

        // construction
        if (inst == null)
        {
            return AddCommandToSublist(MethodBase.GetCurrentMethod().Name, index);
        }

        // runtime
        else
        {
            // no need to do a null check here since there's always an active traversal
            inst.currentSublistTraversal.GoToNewSublist(index);

            return null;
        }
    }

    [HcConstruction]
    [HCNodeDescription("Forces the active entity's instruction traversal to return the first instruction in the previous instruction sublist in its traversal stack.")]
    public HCCommandHost GotoPrevList(HCEntityInstance inst = null)
    {

        // construction
        if (inst == null)
        {
            return AddCommandToSublist(MethodBase.GetCurrentMethod().Name);
        }

        // runtime
        else
        {
            // no need to do a null check here since there's always an active traversal
            inst.currentSublistTraversal.GoToPreviousStack();

            return null;
        }
    }

    [HcConstruction]
    [HCNodeDescription("Forces the active entity's instruction traversal to go the first instruction in the instruction sublist with the specified ID.")]

    public HCCommandHost GotoStackByID(DynamicParam<string> id, HCEntityInstance inst = null)
    {
        if (inst == null)
        {
            return AddCommandToSublist(MethodBase.GetCurrentMethod().Name, id);
        }
        else
        {
            GotoList(inst.commandHost.GetSublistIndexById(id.GetParamValue()), inst);
            return null;
        }
    }

    public HCCommandHost Loop(DynamicParam<int> loopTo)
    {
        int newStackIndex = AddNewSublist();

        AddCommandToSublist(nameof(Loop_RUNTIME), loopTo, newStackIndex);

        GotoSublistMeta(newStackIndex);

        return this;
    }

    /// <summary>
    /// This function is for INTERNAL use, DO NOT use it while writing hyperchain manually!
    /// </summary>
    public void Loop_RUNTIME(DynamicParam<int> loopTo, int newStackIndex, HCEntityInstance inst)
    {
        if (inst != null)
        {

            var traversal = inst.currentSublistTraversal;
            traversal.loopTraversals.Push(new LoopTraversal(loopTo.GetParamValue(), traversal.stackIndex, traversal.nextCommandIndex, newStackIndex));
            traversal.GoToNewSublist(newStackIndex);


        }
    }

    public HCCommandHost EndLoop(HCEntityInstance inst = null)
    {
        return AddMarker(LOOP_END_TAG, MARKER_INDICATOR);
    }


    [HcConstruction(HCNodeType.FlowTermination)]
    [HCNodeDescription("Breaks out of the innermost active loop.")]
    public HCCommandHost Break(HCEntityInstance inst = null)
    {
        // construction
        if (inst == null)
        {
            AddCommandToSublist(MethodBase.GetCurrentMethod().Name);
        }

        // runtime
        else
        {
            HCEntityInstance.OnLoopBreak(inst.currentSublistTraversal, this);
        }

        return this;
    }

    [HcConstruction(HCNodeType.FlowTermination)]
    [HCNodeDescription("Continues to the next iteration of the innermost active loop.")]
    public HCCommandHost Continue(HCEntityInstance inst = null)
    {
        // construction
        if (inst == null)
        {
            AddCommandToSublist(MethodBase.GetCurrentMethod().Name);
        }

        // runtime
        else
        {
            HCEntityInstance.OnLoopContinue(inst.currentSublistTraversal, this);
        }

        return this;
    }


    /*
    public EntityManager EndPhase(EntityInstance inst = null)
    {

        return AddMarker(PHASE_END_TAG, MARKER_INDICATOR);

        // construction
        if (inst == null)
        {

        }

        // runtime
        else
        {

            return null;
        }
    }

    public EntityManager AddExitConditionTime(string exitTo, float time, EntityInstance inst = null)
    {
        return AddCommandToStack(MethodBase.GetCurrentMethod().Name, exitTo, time);

        // construction
        if (inst == null)
        {

        }

        // runtime
        else
        {

            return null;
        }
    }

    public EntityManager SetDefaultExit(string exitTo, EntityInstance inst = null)
    {
        return AddCommandToStack(MethodBase.GetCurrentMethod().Name, exitTo);

        // construction
        if (inst == null)
        {

        }

        // runtime
        else
        {

            return null;
        }
    }
    */

    // PROBLEM FUNCTION!!!
    /*
    public HCCommandHost PickByIndex(System.Func<int, bool> pickFunction, string targetStackID = "", int newStackIndex = -1, HCEntityInstance inst = null)
    {

        // construction
        if (inst == null)
        {


            if (targetStackID != "")
            {
                //SetStackIdentifer(targetStackID, newStackIndex);
                newStackIndex = GetStackIndexById(targetStackID);

                if (newStackIndex == -1)
                {
                    Debug.LogError("PickByIndex: No stack found with ID '" + targetStackID + "'"); ;
                }
            }
            else
            {
                // create new stack
                newStackIndex = AddNewStack();
            }

            AddCommandToStack(MethodBase.GetCurrentMethod().Name, pickFunction, targetStackID, newStackIndex);

            GoToStackMeta(newStackIndex);

            return this;
        }

        // runtime
        else
        {
            // compare our spawnIndex with the pickfunction

            if (pickFunction(inst.spawnIndex))
            {
                // if this entity is picked by the function, send our current stack traversal to the new stack
                int newStack = newStackIndex;

                inst.currentStackTraversal.GoToNewStack(newStack);
            }

            // it's that simple.
            // to go back and edit the previous stack, just add an ID to it beforehand and go back to it after the pick command stuff is done
            return null;
        }
    }
    */

    [HcConstruction]
    [HCNodeDescription("Sets the active entity's movement direction to face towards the player object.")]
    public HCCommandHost FaceTowardsPlayer(HCEntityInstance inst = null)
    {

        // construction
        if (inst == null)
        {
            return AddCommandToSublist(MethodBase.GetCurrentMethod().Name);
        }

        // runtime
        else
        {
            inst.FaceTowardsPlayer();

            return null;
        }
    }

    [HcConstruction]
    [HCNodeDescription("Sets the active entity's movement direction to face towards the specified location.")]
    public HCCommandHost FaceTowardsLocation(DynamicParam<Vector2> location, HCEntityInstance inst = null)
    {

        // construction
        if (inst == null)
        {
            return AddCommandToSublist(MethodBase.GetCurrentMethod().Name, location);
        }

        // runtime
        else
        {
            inst.SetFloat(EntityFloatAttribute.movementDirection, Utilities.VectorToAngle((location.GetParamValue() - (Vector2)inst.transform.position).normalized) - inst.radialOffset);

            return null;
        }
    }


    [HcConstruction]
    [HCNodeDescription("Sets the color of the active entity. This will be applied directly to the entity's attached SpriteRenderer.")]
    public HCCommandHost SetColor(DynamicParam<Color> color, HCEntityInstance inst = null)
    {

        // construction
        if (inst == null)
        {
            return AddCommandToSublist(MethodBase.GetCurrentMethod().Name, color);
        }

        // runtime
        else
        {
            print("color: " + color.GetParamValue());
            inst.SetColor(color.GetParamValue());
            return null;
        }
    }

    [HcConstruction]
    [HCNodeDescription("Sets the active entity's sprite. This will be applied directly to the entity's attached SpriteRenderer.")]
    public HCCommandHost SetSprite(DynamicParam<string> spriteName, HCEntityInstance inst = null)
    {

        // construction
        if (inst == null)
        {
            return AddCommandToSublist(MethodBase.GetCurrentMethod().Name, spriteName);
        }

        // runtime
        else
        {
            inst.SetSprite(spriteName.GetParamValue());
            return null;
        }
    }

    [HcConstruction]
    [HCNodeDescription("Turns the active entity into a killable entity by giving them an EnemyHealth component. It will take damage when colliding with other entity instances tagged with the PlayerProjectile tag.")]
    [HCPortTooltip("maxHealth", "The health that the enemy will start off with. Once it reaches zero health, it dies.")]
    public HCCommandHost MakeKillable(DynamicParam<float> maxHealth, HCEntityInstance inst = null)
    {

        // construction
        if (inst == null)
        {
            return AddCommandToSublist(MethodBase.GetCurrentMethod().Name, maxHealth);
        }

        // runtime
        else
        {
            if (inst.GetComponent<EnemyHealth>() != null)
            {
                //Debug.LogWarning("MakeKillable was called on an Entity that is already killable.");
                EnemyHealth eh = inst.gameObject.AddComponent<EnemyHealth>();
                eh.SetHealth(maxHealth.GetParamValue());
            }
            else
            {
                // add a rigidbody first so the entity can register collisions with the player's bullets
                Rigidbody2D rb = inst.gameObject.AddComponent<Rigidbody2D>();
                rb.bodyType = RigidbodyType2D.Kinematic;

                EnemyHealth eh = inst.gameObject.AddComponent<EnemyHealth>();
                eh.Init();
                eh.SetHealth(maxHealth.GetParamValue());
            }
            return null;
        }
    }

    [HcConstruction]
    [HCNodeDescription("If a MakeKillable node was previously executed by the active entity, this node will turn it back into a regular non-killable entity.")]
    public HCCommandHost RemoveKillable(HCEntityInstance inst = null)
    {

        // construction
        if (inst == null)
        {
            return AddCommandToSublist(MethodBase.GetCurrentMethod().Name);
        }

        // runtime
        else
        {
            if (inst.GetComponent<Rigidbody2D>() == null)
            {
                //Debug.LogWarning("RemoveKillable was called on an Entity that is not killable.");
            }
            else
            {
                Destroy(inst.GetComponent<Rigidbody2D>());
                Destroy(inst.GetComponent<EnemyHealth>());
            }
            return null;
        }
    }

    [HcConstruction]
    [HCNodeDescription("Loads the defined entity spawn with the provided Id. For this to work, an entity spawn with the provided Id must already be defined with a CreateEntitySpawn node.")]
    public HCCommandHost LoadSpawn(DynamicParam<string> id, HCEntityInstance inst = null)
    {

        // construction
        if (inst == null)
        {
            return AddCommandToSublist(MethodBase.GetCurrentMethod().Name + "_RUNTIME", id, false);
        }

        return this;
    }

    public HCCommandHost LoadSpawn_RUNTIME(DynamicParam<string> id, bool forceNewUpdate = false, HCEntityInstance inst = null)
    {

        if (inst != null)
        {
            string idValue = id.GetParamValue();
            if (!forceNewUpdate && inst.spawnInstances.ContainsKey(idValue))
            {
                inst.activeSpawnInstance = inst.spawnInstances[idValue];
            }
            else
            {
                //Debug.LogError($"No spawnInstance with ID {id} found.");

                // if we don't have a spawn instance with ID, try to load it from parent

                if (!inst.commandHost.spawns.ContainsKey(idValue))
                {
                    Debug.LogError($"No spawn found for id {idValue}");
                    return null;
                }

                // grab spawn group from parent.spawngroups
                var sp = new HCEntitySpawnInstance(inst.commandHost.spawns[idValue], inst);
                inst.spawnInstances[idValue] = sp;
                inst.activeSpawnInstance = sp;
            }
            return null;
        }

        return this;
    }

    [HcConstruction]
    /// <summary>
    /// Resets the currently loaded spawn.
    /// </summary>
    [HCNodeDescription("Resets the next spawn index to 0 on the currently loaded spawn.")]
    public HCCommandHost ResetSpawn(HCEntityInstance inst = null)
    {

        // construction
        if (inst == null)
        {
            return AddCommandToSublist(MethodBase.GetCurrentMethod().Name);
        }

        // runtime
        else
        {
            if (inst.activeSpawnInstance != null)
            {
                inst.activeSpawnInstance.Reset();
            }
            else
            {
                Debug.LogError("ResetSpawn was called with no active spawnInstance!");
            }
            return null;
        }
    }

    [HcConstruction]
    [HCDefaultParamValue("count", 1)]
    [HCNodeDescription("Spawns a number of entities from the loaded spawn instance.")]
    [HCPortTooltip("count", "The number of entities to spawn.")]
    public HCCommandHost SpawnCount(DynamicParam<int> count, HCEntityInstance inst = null)
    {

        // construction
        if (inst == null)
        {
            return AddCommandToSublist(MethodBase.GetCurrentMethod().Name, count);
        }

        // runtime
        else
        {
            if (inst.activeSpawnInstance == null)
            {
                Debug.LogError("SpawnCount called with no active spawnInstance loaded!");
                return null;
            }

            inst.SpawnCountFromInstance(count.GetParamValue(), inst.activeSpawnInstance);
            return null;
        }
    }

    [HcConstruction]
    [HCNodeDescription("Spawns a number of entities from the loaded spawn instance.")]
    [HCPortTooltip("ratio", "This value is used along with the loaded spawn's count to calculate the actual number of entities spawned. If ratio is 1, then [count] entities will be spawned. If ratio is 0.5, 0.5 * [count] entities will be spawned.")]
    public HCCommandHost SpawnRatio(DynamicParam<float> ratio, HCEntityInstance inst = null)
    {
        // construction
        if (inst == null)
        {
            return AddCommandToSublist(MethodBase.GetCurrentMethod().Name, ratio);
        }

        // runtime
        else
        {
            if (inst.activeSpawnInstance == null)
            {
                Debug.LogError("SpawnRatio called with no active spawnInstance loaded!");
                return null;
            }

            int c = inst.activeSpawnInstance.spawn.count;
            int toSpawn = Mathf.FloorToInt(c * ratio.GetParamValue());

            inst.SpawnCountFromInstance(toSpawn, inst.activeSpawnInstance);
            return null;
        }
    }

    //[HcConstruction]
    public HCCommandHost SetUpdateFunc(System.Action<HCEntityInstance> func, HCEntityInstance inst = null)
    {

        // construction
        if (inst == null)
        {
            return AddCommandToSublist(MethodBase.GetCurrentMethod().Name, func);
        }

        // runtime
        else
        {
            inst.updateFunc = func;

            return null;
        }
    }

    [HcConstruction]
    [HCNodeDescription("Searches the resources folder for a MicroAnim with the given name.")]
    [HCPortTooltip("playOnEnd", "If this is not empty, the MicroAnim with this name will automatically be played after the animation specified by animName is complete.")]
    public HCCommandHost SetAnim(DynamicParam<string> animName, DynamicParam<string> playOnEnd, HCEntityInstance inst = null)
    {

        // construction
        if (inst == null)
        {
            return AddCommandToSublist(MethodBase.GetCurrentMethod().Name, animName, playOnEnd);
        }

        // runtime
        else
        {

            inst.playOnEnd = playOnEnd.GetParamValue();

            // grab the anim from the resource loader
            MicroAnim m = hcManager.resourceLoader.GetMicroAnim(animName.GetParamValue());

            if (m != null)
            {
                inst.animFrameIndex = 0;
                inst.activeAnim = m;
            }
            return null;
        }
    }

    [HcConstruction]
    [HCNodeDescription("Adds the given tag to the active entity.")]
    public HCCommandHost AddTag(DynamicParam<string> tag, HCEntityInstance inst = null)
    {

        // construction
        if (inst == null)
        {
            return AddCommandToSublist(MethodBase.GetCurrentMethod().Name, tag);
        }

        // runtime
        else
        {
            inst.AddTag(tag.GetParamValue());
            return null;
        }
    }

    [HcConstruction]
    [HCNodeDescription("Removes the given tag from the active entity.")]
    public HCCommandHost RemoveTag(DynamicParam<string> tag, HCEntityInstance inst = null)
    {

        // construction
        if (inst == null)
        {
            return AddCommandToSublist(MethodBase.GetCurrentMethod().Name, tag);
        }

        // runtime
        else
        {
            inst.tags.Remove(tag.GetParamValue());
            hcManager.OnTagRemoved(inst, tag.GetParamValue());
            return null;
        }
    }

    [HcConstruction]
    [HCNodeDescription("Sets the active entity's DestroyOnScreenExit property.")]
    [HCPortTooltip("destroyOnScreenExit", "If true, the active entity will automatically be despawned upon exiting the boundaries of the play area.")]
    public HCCommandHost SetDestroyOnScreenExit(DynamicParam<bool> destroyOnScreenExit, HCEntityInstance inst = null)
    {

        // construction
        if (inst == null)
        {
            return AddCommandToSublist(MethodBase.GetCurrentMethod().Name, destroyOnScreenExit);
        }

        // runtime
        else
        {
            inst.destroyOnScreenExit = destroyOnScreenExit.GetParamValue();
            return null;
        }
    }

    [HcConstruction]
    [HCNodeDescription("Sets the sorting order on the active entity's SpriteRenderer.")]
    public HCCommandHost SetSortingOrder(DynamicParam<int> sortingOrder, HCEntityInstance inst = null)
    {

        // construction
        if (inst == null)
        {
            return AddCommandToSublist(MethodBase.GetCurrentMethod().Name, sortingOrder);
        }

        // runtime
        else
        {
            inst.SetSortingOrder(sortingOrder.GetParamValue());
            return null;
        }
    }

    [HcConstruction]
    [HCNodeDescription("Sets the active entity's movement direction to face away from the entity that spawned it.")]
    public HCCommandHost FaceAwayFromSpawner(DynamicParam<float> offset, HCEntityInstance inst = null)
    {

        // construction
        if (inst == null)
        {
            return AddCommandToSublist(MethodBase.GetCurrentMethod().Name, offset);
        }

        // runtime
        else
        {

            if (inst.spawnedBy != null)
            {
                inst.SetFloat(EntityFloatAttribute.movementDirection, Utilities.VectorToAngle((inst.transform.position - inst.spawnedBy.transform.position).normalized) + offset.GetParamValue());
            }
            else
            {
                Debug.LogError("FaceAwayFromParent called with no parent assigned!");
            }
            return null;
        }
    }

    [HcConstruction]
    [HCNodeDescription("Begins a dialogue.")]
    public HCCommandHost DoDialogue(DynamicParam<string> dialogue, DynamicParam<bool> left, DynamicParam<bool> doPortrait, HCEntityInstance inst = null)
    {

        // construction
        if (inst == null)
        {
            return AddCommandToSublist(MethodBase.GetCurrentMethod().Name, dialogue, left, doPortrait);
        }

        // runtime
        else
        {
            DialogueManager.instance.DoDialogue(dialogue.GetParamValue(), left.GetParamValue(), doPortrait.GetParamValue());

            inst.currentSublistTraversal.SetNextCommandTimer(DialogueManager.DIALOGUE_MAX_WAIT_TIME, true);
            return null;
        }
    }

    [HcConstruction]
    [HCNodeDescription("Sets the name, description and sprite of a dialogue portrait.")]
    public HCCommandHost SetPortraitInfo(DynamicParam<bool> left, DynamicParam<string> charName, DynamicParam<string> charDescription, DynamicParam<string> spriteName, HCEntityInstance inst = null)
    {

        // construction
        if (inst == null)
        {
            return AddCommandToSublist(MethodBase.GetCurrentMethod().Name, left, charName, charDescription, spriteName);
        }

        // runtime
        else
        {
            DialogueManager.instance.SetPortraitInfo(left.GetParamValue(), charName.GetParamValue(), charDescription.GetParamValue(), spriteName.GetParamValue());

            return null;
        }
    }

    [HcConstruction]
    [HCNodeDescription("Despawns all entities on the screen.")]
    public HCCommandHost DespawnAllEntities(bool bomb = false, HCEntityInstance inst = null)
    {

        // construction
        if (inst == null)
        {
            return AddCommandToSublist(MethodBase.GetCurrentMethod().Name, bomb);
        }

        // runtime
        else
        {
            hcManager.DespawnAllBullets(bomb);

            return null;
        }
    }

    [HcConstruction]
    [HCNodeDescription("Ends the active dialogue.")]
    public HCCommandHost EndDialogue(HCEntityInstance inst = null)
    {
        // construction
        if (inst == null)
        {
            return AddCommandToSublist(MethodBase.GetCurrentMethod().Name);
        }

        // runtime
        else
        {
            DialogueManager.instance.CloseDialogueBox();
            return null;
        }
    }

    [HcConstruction]
    [HCNodeDescription("Fades the active entity's sprite in or out over the given time.")]
    public HCCommandHost Fade(DynamicParam<bool> fadeIn, DynamicParam<float> time, LeanTweenType easeType = LeanTweenType.easeInSine, HCEntityInstance inst = null)
    {

        // construction
        if (inst == null)
        {
            return AddCommandToSublist(MethodBase.GetCurrentMethod().Name, fadeIn, time, easeType);
        }

        // runtime
        else
        {
            // disable collider until the bullet has materialized fully
            inst.col.enabled = false;

            bool inOrOut = fadeIn.GetParamValue();

            LeanTween.value(inst.gameObject, inOrOut ? 0 : 1, inOrOut ? 1 : 0, time.GetParamValue()).setOnUpdate((float val) =>
            {
                Color c = inst.spriteRen.color;
                c.a = val;
                inst.SetBlur(1 - val);
                inst.spriteRen.color = c;
            }).setEase(easeType).setOnComplete(() =>
            {
                inst.col.enabled = true;
            });

            return null;
        }

    }

    [HcConstruction]
    [HCNodeDescription("Tweens the active entity's size from 0 to the specified size over the specified time.")]
    public HCCommandHost GrowIn(DynamicParam<float> size, DynamicParam<float> time, HCEntityInstance inst = null)
    {

        // construction
        if (inst == null)
        {
            return AddCommandToSublist(MethodBase.GetCurrentMethod().Name, size, time);
        }

        // runtime
        else
        {
            LeanTween.value(inst.gameObject, 0, size.GetParamValue(), time.GetParamValue()).setOnUpdate((float val) =>
            {
                inst.SetFloat(EntityFloatAttribute.size, val);
            });

            return null;
        }

    }

    //[HcConstruction]
    public HCCommandHost Do(System.Action<HCEntityInstance> command, HCEntityInstance inst = null)
    {

        // construction
        if (inst == null)
        {
            return AddCommandToSublist(MethodBase.GetCurrentMethod().Name, command);
        }

        // runtime
        else
        {
            // call the command on this instance
            command(inst);
            return null;
        }
    }

    [HcConstruction]
    [HCNodeDescription("Tweens the active entity's position to the specified target position over the specified amount of time.")]
    public HCCommandHost DriftTo(DynamicParam<Vector2> targetPos, DynamicParam<float> time, LeanTweenType easeType = LeanTweenType.easeInOutQuad, HCEntityInstance inst = null)
    {
        if (inst == null)
        {
            return AddCommandToSublist(MethodBase.GetCurrentMethod().Name, targetPos, time, easeType);

        }
        else
        {
            DoDrift(inst, targetPos.GetParamValue(), time.GetParamValue(), easeType);
            return null;
        }
    }

    [HcConstruction]
    [HCNodeDescription("Tweens the active entity's position to a position offset from its current position by the target amount over the specified amount of time.")]
    public HCCommandHost DriftRelative(DynamicParam<Vector2> offset, DynamicParam<float> time, LeanTweenType easeType = LeanTweenType.easeInOutQuad, HCEntityInstance inst = null)
    {
        if (inst == null)
        {
            return AddCommandToSublist(MethodBase.GetCurrentMethod().Name, offset, time, easeType);

        }
        else
        {
            DoDrift(inst, inst.basePosition + (Vector3)offset.GetParamValue(), time.GetParamValue(), easeType);
            return null;
        }
    }

    private void DoDrift(HCEntityInstance inst, Vector2 target, float time, LeanTweenType easeType)
    {

        if (inst.currentPositionTween != null)
        {
            LeanTween.cancel(inst.gameObject, inst.currentPositionTween.id);
        }


        Vector2 start = inst.transform.position;

        LTDescr t = LeanTween.value(inst.gameObject, 0, 1, time).setOnUpdate((float val) =>
        {
            inst.basePosition = Vector2.Lerp(start, target, val);
        }).setEase(easeType).setOnComplete(() =>
        {
            inst.currentPositionTween = null;
        });

        inst.currentPositionTween = t;
    }

    [HcConstruction]
    /// <summary>
    /// NOTE: This doesn't take into account whether the spawner actually still exists.
    /// TODO: consider making it so when an entity despawns, it destroys all parented entities
    /// </summary>
    /// <param name="parented"></param>
    /// <param name="inst"></param>
    /// <returns></returns>
    [HCNodeDescription("Parents the active entity to the entity that spawns it. A child entity follows the position and rotation of its parent.")]
    public HCCommandHost SetParentedToSpawner(DynamicParam<bool> parented, HCEntityInstance inst = null)
    {

        // construction
        if (inst == null)
        {
            return AddCommandToSublist(MethodBase.GetCurrentMethod().Name, parented);
        }

        // runtime
        else
        {
            bool p = parented.GetParamValue();
            if (p && inst.spawnedBy != null)
            {
                inst.parentedToSpawner = true;
            }
            else if (!p)
            {
                // TODO: add an applyToBase bool so de-parenting doesn't immediately blow everything up
                inst.parentedToSpawner = false;
            }

            return null;
        }

    }

    [HcConstruction]
    public HCCommandHost IncrementSpawnRadialOffset(DynamicParam<float> offset, HCEntityInstance inst = null)
    {
        // construction
        if (inst == null)
        {
            return AddCommandToSublist(MethodBase.GetCurrentMethod().Name, offset);

        }

        // runtime
        else
        {
            if (inst.activeSpawnInstance != null)
            {
                inst.activeSpawnInstance.additionalRadialOffset += offset.GetParamValue();
            }

            return null;
        }
    }

    [HcConstruction]
    [HCNodeDescription("Sets the value of the specified float variable. If no variable exists yet with that name, one is created.")]
    public HCCommandHost SetFloatVariable(DynamicParam<string> variableName, DynamicParam<float> value, HCEntityInstance inst = null)
    {
        // construction
        if (inst == null)
        {
            return AddCommandToSublist(MethodBase.GetCurrentMethod().Name, variableName, value);

        }

        // runtime
        else
        {
            inst.SetVariable(variableName.GetParamValue(), value.GetParamValue());

            return null;
        }
    }

    [HcConstruction]
    [HCNodeDescription("Sets the value of the specified int variable. If no variable exists yet with that name, one is created.")]
    public HCCommandHost SetIntVariable(DynamicParam<string> variableName, DynamicParam<int> value, HCEntityInstance inst = null)
    {
        // construction
        if (inst == null)
        {
            return AddCommandToSublist(MethodBase.GetCurrentMethod().Name, variableName, value);

        }

        // runtime
        else
        {
            inst.SetVariable(variableName.GetParamValue(), value.GetParamValue());

            return null;
        }
    }

    [HcConstruction]
    [HCNodeDescription("Sets the value of the specified string variable. If no variable exists yet with that name, one is created.")]
    public HCCommandHost SetStringVariable(DynamicParam<string> variableName, DynamicParam<string> value, HCEntityInstance inst = null)
    {
        // construction
        if (inst == null)
        {
            return AddCommandToSublist(MethodBase.GetCurrentMethod().Name, variableName, value);

        }

        // runtime
        else
        {
            inst.SetVariable(variableName.GetParamValue(), value.GetParamValue());

            return null;
        }
    }

    [HcConstruction]
    [HCNodeDescription("Sets the value of the specified bool variable. If no variable exists yet with that name, one is created.")]
    public HCCommandHost SetBoolVariable(DynamicParam<string> variableName, DynamicParam<bool> value, HCEntityInstance inst = null)
    {
        // construction
        if (inst == null)
        {
            return AddCommandToSublist(MethodBase.GetCurrentMethod().Name, variableName, value);

        }

        // runtime
        else
        {
            inst.SetVariable(variableName.GetParamValue(), value.GetParamValue());

            return null;
        }
    }


    [HcConstruction]
    [HCNodeDescription("Enables or disables the active entity's collider.")]
    public HCCommandHost SetCollideable(DynamicParam<bool> collideable, HCEntityInstance inst = null)
    {
        // construction
        if (inst == null)
        {
            return AddCommandToSublist(MethodBase.GetCurrentMethod().Name, collideable);

        }

        // runtime
        else
        {
            inst.col.enabled = collideable.GetParamValue();

            return null;
        }
    }

    [HcConstruction]
    [HCNodeDescription("This node prints / logs the given value to the Unity editor console.")]
    [HCPortTooltip("value", "The value to be printed to the console.")]
    public HCCommandHost Print(DynamicParam<object> value, HCEntityInstance inst = null)
    {
        // construction
        if (inst == null)
        {
            return AddCommandToSublist(MethodBase.GetCurrentMethod().Name, value);

        }

        // runtime
        else
        {
            if (value == null) return null;

            print(inst.name + ": " + value.GetParamValue().ToString());

            return null;
        }
    }

    [HcConstruction]
    [HCNodeDescription("Removes all symmetry from the active entity.")]
    public HCCommandHost ClearSymmetry(HCEntityInstance inst = null)
    {
        // construction
        if (inst == null)
        {
            return AddCommandToSublist(MethodBase.GetCurrentMethod().Name);

        }

        // runtime
        else
        {
            Vector3 pos = inst.transform.localPosition;

            ClearBaseBinding(EntityFloatAttribute.movementDirection, inst);
            ClearBasePositionBinding(inst);
            ClearOverlayBindings(EntityFloatAttribute.movementDirection, inst); // this used to have applyToBase set to false.
            ClearOverlayPositionBindings(false, inst);


            // reset all variables related to symmetry

            inst.mirrorHorizontally = false;
            inst.mirrorVertically = false;

            //float newFacingDirec = inst.GetFloat(FloatAttribute.facingDirection, true) + inst.radialOffset;
            inst.radialOffset = 0;
            //inst.SetFloat(FloatAttribute.facingDirection, newFacingDirec);

            inst.transform.localPosition = pos;
            inst.SetBasePosition(pos);

            return null;
        }
    }

    [HcConstruction]
    [HCNodeDescription("Sets the speed of the active entity to the given value.")]
    public HCCommandHost SetSpeed(DynamicParam<float> value, HCEntityInstance inst = null)
    {
        return SetFloatAttribute(EntityFloatAttribute.speed, value, inst);
    }

    [HcConstruction]
    [HCNodeDescription("Sets the size of the active entity to the given value.")]
    public HCCommandHost SetSize(DynamicParam<float> value, HCEntityInstance inst = null)
    {
        return SetFloatAttribute(EntityFloatAttribute.size, value, inst);
    }

    [HcConstruction]
    [HCNodeDescription("Sets the movement direction of the active entity to the given value.")]
    public HCCommandHost SetMovementDirection(DynamicParam<float> value, HCEntityInstance inst = null)
    {
        return SetFloatAttribute(EntityFloatAttribute.movementDirection, value, inst);
    }

    [HcConstruction]
    [HCNodeDescription("Sets the facing direction of the active entity to the given value.")]
    public HCCommandHost SetFacingDirection(DynamicParam<float> value, HCEntityInstance inst = null)
    {
        return SetFloatAttribute(EntityFloatAttribute.facingDirection, value);
    }

    [HcConstruction]
    [HCNodeDescription("Despawns all entities that were spawned by the active entity.")]
    public HCCommandHost DespawnAllSpawned(HCEntityInstance inst = null)
    {
        // construction
        if (inst == null)
        {
            return AddCommandToSublist(MethodBase.GetCurrentMethod().Name);
        }

        // runtime
        else
        {
            for (int i = inst.spawnedEntities.Count - 1; i >= 0; i--)
            {
                inst.spawnedEntities[i].Despawn();
            }

            return null;
        }
    }

    public HCCommandHost Branch(DynamicParam<bool> condition, HCEntityInstance inst = null)
    {
        int newStackIndex = AddNewSublist();

        AddCommandToSublist(MethodBase.GetCurrentMethod().Name + "_RUNTIME", condition, newStackIndex);

        GotoSublistMeta(newStackIndex);

        return this;
    }

    /// <summary>
    /// This function is for INTERNAL use, DO NOT use it while writing hyperchain manually!
    /// </summary>
    public void Branch_RUNTIME(DynamicParam<bool> condition, int newStackIndex, HCEntityInstance inst)
    {
        if (inst != null)
        {
            if (condition.GetParamValue())
            {
                GotoList(newStackIndex, inst);
            }
        }
    }

    [HcConstruction]
    [HCNodeDescription("Sets the destroySpawnedEntitiesOnDeath property of the active entity." +
        " If this property is true, then when the active entity is despawned or killed, it will also despawn all the entities that it spawned.")]
    public HCCommandHost SetDestroySpawnedEntitiesOnDeath(DynamicParam<bool> value, HCEntityInstance inst = null)
    {
        // construction
        if (inst == null)
        {
            AddCommandToSublist(MethodBase.GetCurrentMethod().Name, value);

            return this;
        }

        // runtime
        else
        {
            inst.destroySpawnedEntitiesOnDeath = value.GetParamValue();

            return null;
        }
    }

    [HcConstruction]
    [HCNodeDescription("Tags the active entity as a player projectile.")]
    public HCCommandHost SetIsPlayerProjectile(DynamicParam<bool> value, HCEntityInstance inst = null)
    {
        // construction
        if (inst == null)
        {
            AddCommandToSublist(MethodBase.GetCurrentMethod().Name, value);

            return this;
        }

        // runtime
        else
        {
            inst.isPlayerProjectile = value.GetParamValue();

            return null;
        }
    }

    [HcConstruction]
    [HCNodeDescription("Sets the damage that the active entity deals on contact with an enemy (only relevant if a SetIsPlayerProjectile node was used previously).")]

    public HCCommandHost SetDamage(DynamicParam<float> value, HCEntityInstance inst = null)
    {
        // construction
        if (inst == null)
        {
            AddCommandToSublist(MethodBase.GetCurrentMethod().Name, value);

            return this;
        }

        // runtime
        else
        {
            inst.damage = value.GetParamValue();

            return null;
        }
    }

    [HcConstruction]
    [HCNodeDescription("Sets the rotation mode of the active entity.")]
    [HCPortTooltip("rotationMode", "The target rotation mode. " +
        "\nFacingDirection: The active entity will rotate to match its FacingDirection attribute. " +
        "\nMovementDirection: The active entity will rotate to face its MovementDirection. " +
        "\nStaticRotation: The active entity will not rotate automatically; it will only change its rotation if the SetRotation node is used." +
        "\nActualMovement: The active entity will rotate to face the direction of its actual movement. This is calculated using the actual position of the entity over the last two frames.")]
    public HCCommandHost SetRotationMode(DynamicParam<EntityRotationMode> rotationMode, HCEntityInstance inst = null)
    {
        // construction
        if (inst == null)
        {
            AddCommandToSublist(MethodBase.GetCurrentMethod().Name, rotationMode);

            return this;
        }

        // runtime
        else
        {
            inst.SetRotationMode(rotationMode.GetParamValue());

            return null;
        }
    }

    [HcConstruction]
    [HCNodeDescription("Sets the rotation of the active entity. Should only be used with an entity whose rotation mode is set to StaticRotation (see the SetRotationMode node).")]
    [HCPortTooltip("rotation", "The target rotation (degrees).")]
    [HCPortTooltip("space", "Indicates whether the given rotation should be interpreted in local or world space.")]
    public HCCommandHost SetRotation(DynamicParam<float> rotation, DynamicParam<Space> space, HCEntityInstance inst = null)
    {
        // construction
        if (inst == null)
        {
            AddCommandToSublist(MethodBase.GetCurrentMethod().Name, rotation, space);

            return this;
        }

        // runtime
        else
        {
            inst.SetRotation(rotation.GetParamValue(), space.GetParamValue());

            return null;
        }
    }

    [HcConstruction]
    [HCNodeDescription("Plays the sound with the given name.")]
    public HCCommandHost PlaySound(DynamicParam<string> soundName, HCEntityInstance inst = null)
    {
        // construction
        if (inst == null)
        {
            AddCommandToSublist(MethodBase.GetCurrentMethod().Name, soundName);

            return this;
        }

        // runtime
        else
        {
            if (AudioManager.instance != null) AudioManager.PlaySound(soundName.GetParamValue());

            return null;
        }
    }

    [HcConstruction]
    [HCNodeDescription("When the active entity is killed (see MakeKillable node), send it to the instruction sublist at the specified index instead of despawning.")]
    public HCCommandHost PerformOnDeath(int onDeathSublistIndex = -1, HCEntityInstance inst = null)
    {
        // construction
        if (inst == null)
        {
            onDeathSublistIndex = AddNewSublist();

            AddCommandToSublist(MethodBase.GetCurrentMethod().Name, onDeathSublistIndex);

            GotoSublistMeta(onDeathSublistIndex);

            return this;
        }

        // runtime
        else
        {
            inst.onDeathStack = onDeathSublistIndex;

            return null;
        }
    }

    [HcConstruction]
    [HCNodeDescription("Instantly kills the active entity (see the MakeKillable node).")]
    public HCCommandHost Die(bool dropPickups = true, HCEntityInstance inst = null)
    {
        // construction
        if (inst == null)
        {
            AddCommandToSublist(MethodBase.GetCurrentMethod().Name, dropPickups);

            return this;
        }

        // runtime
        else
        {
            inst.OnDeath(dropPickups);

            return null;
        }
    }

    [HcConstruction]
    [HCNodeDescription("Makes the active entity spawn the given number of the specified object on death (see MakeKillable node).")]
    [HCPortTooltip("poolName", "The pool from which the object will be spawned (see the Spawner object).")]
    public HCCommandHost DropOnDeath(DynamicParam<string> poolName, DynamicParam<int> count, HCEntityInstance inst = null)
    {
        // construction
        if (inst == null)
        {
            AddCommandToSublist(MethodBase.GetCurrentMethod().Name, poolName, count);

            return this;
        }

        // runtime
        else
        {
            inst.AddDrop(poolName.GetParamValue(), count.GetParamValue());

            return null;
        }
    }

    [HcConstruction]
    [HCNodeDescription("Makes the active entity spawn the given number of the specified object instantly.")]
    [HCPortTooltip("poolName", "The pool from which the object will be spawned (see the Spawner object).")]
    public HCCommandHost DropInstant(DynamicParam<string> poolName, DynamicParam<int> count, HCEntityInstance inst = null)
    {
        // construction
        if (inst == null)
        {
            AddCommandToSublist(MethodBase.GetCurrentMethod().Name, poolName, count);

            return this;
        }

        // runtime
        else
        {
            inst.DoDrop(poolName.GetParamValue(), count.GetParamValue());

            return null;
        }
    }

    [HcConstruction]
    [HCNodeDescription("Performs the boss death sequence on the active entity.")]
    public HCCommandHost DieBoss(HCEntityInstance inst = null)
    {
        // construction
        if (inst == null)
        {
            AddCommandToSublist(MethodBase.GetCurrentMethod().Name);

            return this;
        }

        // runtime
        else
        {
            inst.OnDeathBoss();

            return null;
        }
    }

    [HcConstruction]
    [HCNodeDescription("Initiates a boss combat.")]
    public HCCommandHost StartBossCombat(DynamicParam<string> bossName, DynamicParam<int> healthBarCount, HCEntityInstance inst = null)
    {
        // construction
        if (inst == null)
        {
            AddCommandToSublist(MethodBase.GetCurrentMethod().Name, bossName, healthBarCount);

            return this;
        }

        // runtime
        else
        {
            if (inst.GetComponent<EnemyHealth>() != null)
            {
                Debug.Log("Tried to make regular enemy into boss, which is not supported. Call RemoveKillable first if you want to do this!");
            }
            else
            {
                BossHealth bh = inst.GetComponent<BossHealth>();

                if (bh != null)
                {
                    Debug.LogError("StartBossCombat called on entity that already has a BossHealth component!");
                }
                else
                {
                    Rigidbody2D rb = inst.AddComponent<Rigidbody2D>();
                    rb.bodyType = RigidbodyType2D.Kinematic;

                    bh = inst.AddComponent<BossHealth>();
                    bh.InitBossHealthBar(bossName.GetParamValue(), healthBarCount.GetParamValue());
                }
            }

            return null;
        }
    }

    // PROBLEM FUNCTION!!! ??
    public HCCommandHost BossPhase(DynamicParam<string> phaseName, DynamicParam<float> hp, DynamicParam<float> maxTime, HCEntityInstance inst = null)
    {
        // construction
        if (inst == null)
        {
            return AddCommandToSublist(MethodBase.GetCurrentMethod().Name, phaseName, hp, maxTime);
        }

        // runtime
        else
        {
            BossHealth bh = inst.GetComponent<BossHealth>();

            if (bh != null)
            {
                bh.OnNewPhaseStart(hp.GetParamValue(), phaseName.GetParamValue(), maxTime.GetParamValue(), out float waitTime);

                inst.ApplyWait(waitTime);
            }
            else
            {
                Debug.LogError("StartBossPhase called on Entity with no BossHealth component attached! Make sure to only call StartBossPhase on the active boss enemy!");
            }

            // phases are just infinite loops
            //Loop_RUNTIME(0); warning for when I try to fix this: this line is NOT the original implementation

            return null;
        }
    }

    //[HcConstruction]
    public HCCommandHost EndBossPhase()
    {
        // construction only
        return AddMarker(PHASE_END_TAG, MARKER_INDICATOR);
    }

    [HcConstruction]
    [HCNodeDescription("Spawns a particle effect at the location of the active entity entity.")]
    public HCCommandHost DoParticles(ParticleType particleType, HCEntityInstance inst = null)
    {
        // construction
        if (inst == null)
        {
            AddCommandToSublist(MethodBase.GetCurrentMethod().Name, particleType);

            return this;
        }

        // runtime
        else
        {
            hcManager.particleManager.DoParticles(particleType, inst.transform.position);

            return null;
        }
    }

    [HcConstruction]
    [HCNodeDescription("Sets speed to zero and clears all bindings on position & speed.")]
    public HCCommandHost FreezeMovement(HCEntityInstance inst = null)
    {
        // construction
        if (inst == null)
        {
            AddCommandToSublist(MethodBase.GetCurrentMethod().Name);

            return this;
        }

        // runtime
        else
        {
            SetSpeed(0, inst);
            ClearBaseBinding(EntityFloatAttribute.speed, inst);
            ClearOverlayBindings(EntityFloatAttribute.speed, inst);
            ClearBasePositionBinding(inst);
            ClearOverlayPositionBindings(true, inst);

            return null;
        }
    }

    [HcConstruction]
    [HCNodeDescription("Performs the screen shake effect on boss death.")]
    public HCCommandHost DoBossDeathEffects(HCEntityInstance inst = null)
    {
        // construction
        if (inst == null)
        {
            AddCommandToSublist(MethodBase.GetCurrentMethod().Name);

            return this;
        }

        // runtime
        else
        {
            EffectsManager.instance.DoBossDeathShake();
            return null;
        }
    }

    [HcConstruction]
    [HCNodeDescription("Sets the BombImmune property on the active entity. If this is true, the active entity will not be destroyed when the user uses a bomb.")]
    public HCCommandHost SetBombImmune(DynamicParam<bool> bombImmune, HCEntityInstance inst = null)
    {
        // construction
        if (inst == null)
        {
            AddCommandToSublist(MethodBase.GetCurrentMethod().Name, bombImmune);

            return this;
        }

        // runtime
        else
        {
            inst.bombImmune = bombImmune.GetParamValue();
            return null;
        }
    }

    [HcConstruction]
    [HCNodeDescription("Sets the value of a float parameter on the active entity's SpriteRenderer's material.")]
    public HCCommandHost SetMaterialFloat(DynamicParam<string> floatName, DynamicParam<float> floatValue, HCEntityInstance inst = null)
    {
        // construction
        if (inst == null)
        {
            AddCommandToSublist(MethodBase.GetCurrentMethod().Name, floatName, floatValue);

            return this;
        }

        // runtime
        else
        {
            MaterialPropertyBlock mpb = new MaterialPropertyBlock();
            mpb.SetFloat(floatName.GetParamValue(), floatValue.GetParamValue());
            inst.spriteRen.SetPropertyBlock(mpb);

            return null;
        }
    }

    public HCCommandHost ExecuteFlowFunction(DynamicParam<string> functionName, HCEntityInstance inst = null)
    {
        // construction
        if (inst == null)
        {
            AddCommandToSublist(MethodBase.GetCurrentMethod().Name, functionName);

            return this;
        }

        // runtime
        else
        {
            string functionNameVal = functionName.GetParamValue();

            int targetStackIndex = GetSublistIndexById(FUNCTION_NAME_TAG + functionNameVal);

            if (targetStackIndex == -1)
            {
                Debug.LogError($"No flow function is defined with the name '{functionNameVal}'! Are you sure there is a Define Flow Function node with this function name?" );
            } else
            {
                GotoList(targetStackIndex, inst);
            }

            return null;
        }
    }

    [HcConstruction]
    [HCNodeDescription("Sets the flipX bool on the active entity's SpriteRenderer.")]
    public HCCommandHost SetSpriteFlippedX(DynamicParam<bool> flippedX, HCEntityInstance inst = null)
    {
        // construction
        if (inst == null)
        {
            AddCommandToSublist(MethodBase.GetCurrentMethod().Name, flippedX);

            return this;
        }

        // runtime
        else
        {
            inst.spriteRen.flipX = flippedX.GetParamValue();

            return null;
        }
    }

    [HcConstruction]
    [HCNodeDescription("Sets the flipY bool on the active entity's SpriteRenderer.")]
    public HCCommandHost SetSpriteFlippedY(DynamicParam<bool> flippedY, HCEntityInstance inst = null)
    {
        // construction
        if (inst == null)
        {
            AddCommandToSublist(MethodBase.GetCurrentMethod().Name, flippedY);

            return this;
        }

        // runtime
        else
        {
            inst.spriteRen.flipY = flippedY.GetParamValue();

            return null;
        }
    }

    public HCCommandHost AwaitSignal(DynamicParam<string> signalName, AwaitSignalNode originalNode, HCEntityInstance inst = null)
    {
        // construction
        if (inst == null)
        {
            AddCommandToSublist(MethodBase.GetCurrentMethod().Name, signalName, originalNode);

            return this;
        }

        // runtime
        else
        {
            inst.currentSublistTraversal.OnAwaitSignal(signalName.GetParamValue(), originalNode);

            return null;
        }
    }

    public enum SignalEmissionMode
    {
        All, Parents, Children
    }

    [HcConstruction]
    [HCNodeDescription("Emits a signal with the given name.")]
    [HCPortTooltip("emissionMode", "Determines how the signal propagates to other nodes." +
        "\nAll: The signal will be emitted to all bullet instances spawned by this graph. " +
        "\nParents: The signal will be propagated recursively upwards through the entity that spawned this entity (if it still exists)." +
        "\nChildren: The signal will be will recursively propagated downwards through the entities spawned by this entity.")]
    public HCCommandHost EmitSignal(DynamicParam<SignalEmissionMode> emissionMode, DynamicParam<string> signalName, DynamicParam<object> signalData, HCEntityInstance inst = null)
    {
        // construction
        if (inst == null)
        {
            AddCommandToSublist(MethodBase.GetCurrentMethod().Name, emissionMode, signalName, signalData);

            return this;
        }

        // runtime
        else
        {
            var emissionModeValue = emissionMode.GetParamValue();

            if (emissionModeValue == SignalEmissionMode.All)
            {
                hcManager.EmitUniversalSignal(signalName.GetParamValue(), signalData.GetParamValue());
            } else
            {
                inst.EmitSignal(emissionModeValue, signalName.GetParamValue(), signalData.GetParamValue());
            }

            return null;
        }
    }

    [HcConstruction]
    [HCNodeDescription("This node waits until the given condition is true before proceeding.")]
    [HCDefaultParamValue("checkInterval", 0.1f)]
    [HCPortTooltip("checkInterval", "The interval (in seconds) on which the condition will be checked. A lower number will be more responsive, but harder on the processor.")]
    public HCCommandHost AwaitCondition(DynamicParam<bool> condition, DynamicParam<float> checkInterval, HCEntityInstance inst = null)
    {
        // construction
        if (inst == null)
        {
            AddCommandToSublist(MethodBase.GetCurrentMethod().Name, condition, checkInterval);

            return this;
        }

        // runtime
        else
        {
            inst.currentSublistTraversal.OnAwaitCondition(condition, checkInterval.GetParamValue());

            return null;
        }
    }

    #endregion

    #endregion

    #region Runtime Utilities

    // this region contains functions that will variously need to be used throughout runtime.

    /// <summary>
    /// Returns the current time that is relevant for the current game state.
    /// </summary>
    /// <returns></returns>
    public float GetTime()
    {
        if (activeBindingInstance != null && activeEntityInstance != null)
        {
            return activeEntityInstance.timeSinceSpawn - activeBindingInstance.startTime;
        }
        else
        {
            return rootInstance.timeSinceSpawn;
        }
    }

    /// <summary>
    /// Called when a bullet begins its ExecuteUntilWait() call.
    /// </summary>
    /// <param name="inst"></param>
    public void SetActiveEntityInstance(HCEntityInstance inst)
    {
        activeEntityInstance = inst;
        activeCommandHost = this;
    }

    /// <summary>
    /// To be called when a bullet finishes its ExecuteUntilWait() call.
    /// </summary>
    public void ClearActiveEntityInstance()
    {
        activeEntityInstance = null;
    }

    public void SetRootInstance(HCEntityInstance instance)
    {
        rootInstance = instance;
    }

    /// <summary>
    /// To be called before a bullet updates a given binding <paramref name="bindingInst"/>.
    /// </summary>
    public void SetActiveBindingInstance(BindingInstance bindingInst)
    {
        activeBindingInstance = bindingInst;
    }

    /// <summary>
    /// To be called after a bullet finishes updating its binding instance.
    /// </summary>
    public void ClearActiveBindingInstance()
    {
        activeBindingInstance = null;
    }

    #endregion
}

[System.Serializable]
public class BehaviourCommand
{
    // contains one behaviour command, including a command + params
    public string command;
    public object[] parameters;

    public System.Type type;

    public BehaviourCommand(string command, object[] parameters)
    {
        this.command = command;
        this.parameters = parameters;
    }

    public BehaviourCommand SetGenericType(System.Type t)
    {
        type = t;
        return this;
    }
}

public enum EntityFloatAttribute
{
    speed, movementDirection, facingDirection, size
}

public enum EntityRotationMode
{
    /// <summary>
    /// The entity will face its facing direction, which is an attribute that can be set independently of movement direction. Use this if you want, for example, a spinning sawblade projectile.
    /// </summary>
    FacingDirection,
    /// <summary>
    /// The entity will face its movementDirection. Be warned that, if you're using position bindings, this will not make the entity face in the exact direction of its movement.
    /// </summary>
    MovementDirection,
    /// <summary>
    /// The entity will not automatically rotate. It will keep its starting rotation unless its rotation is changed with SetRotation.
    /// </summary>
    StaticRotation,
    /// <summary>
    /// The entity will face the actual direction of its movement. This is done by tracking the entity's actual transform position between frames.
    /// </summary>
    ActualMovement
}




