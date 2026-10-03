using System.Collections.Generic;
using System.Reflection;
using Unity.VisualScripting;
using UnityEngine;
using static EntityInstance;
using static UnityEditor.PlayerSettings;

public class EntityManager : MonoBehaviour
{
    #region Static Variables

    public static string MARKER_INDICATOR = "$";
    public static string LOOP_INDICATOR = "#";
    public static string PHASE_INDICATOR = "%";
    public static string LOOP_END_TAG = "EndLoop";
    public static string PHASE_END_TAG = "EndPhase";

    #endregion

    #region Persistent Variables
    /*
     * Variables that will need to be referenced at runtime.
     */


    public List<List<BehaviourCommand>> stacks = new List<List<BehaviourCommand>>();

    #endregion

    #region Construction Variables

    /*
     * Variables that will only be used during construction.
     */

    // index of the current stack that behaviours are being added to
    public int currentStackIndex = 0;

    // index in the current stack of the insert marker
    private int insertMarker = 0;

    public Dictionary<string, int> stackIDs = new Dictionary<string, int>();

    /// <summary>
    /// Holds a reference to the index of the stack we were just previously editing
    /// </summary>
    private Stack<int> prevStackIndexStack = new Stack<int>();

    public Dictionary<string, EntitySpawn> spawns = new Dictionary<string, EntitySpawn>();

    #endregion

    public EntityManager()
    {
        // add first stack
        stacks.Add(new List<BehaviourCommand>());
        prevStackIndexStack.Push(0);
    }

    /// <summary>
    /// Adds a command to the stack with the given name and parameters.
    /// </summary>
    /// <param name="commandName"></param>
    /// <param name="parameters"></param>
    public EntityManager AddCommandToStack(string commandName, params object[] parameters)
    {
        stacks[currentStackIndex].Add(new BehaviourCommand(commandName, parameters));

        return this;
    }

    public EntityManager AddGenericCommandToStack(string commandName, System.Type genericType, params object[] parameters)
    {
        stacks[currentStackIndex].Add(new BehaviourCommand(commandName, parameters).SetGenericType(genericType));

        return this;
    }

    public void InsertCommandIntoStack(string commandName, params object[] parameters)
    {
        stacks[currentStackIndex].Insert(insertMarker, new BehaviourCommand(commandName, parameters));
    }

    /// <summary>
    /// Returns the command at the specified index in our behaviour command stack.
    /// </summary>
    /// <param name="index">Index of the command.</param>
    /// <returns>Null if the index is out of bounds of the stack; otherwise returns the command at the given index in the stack.</returns>
    public BehaviourCommand GetCommand(int commandIndex, int stackIndex)
    {
        #region Error Warnings
        if (stacks == null)
        {
            Debug.LogWarning("Stacks does not exist.");
            return null;
        }
        else if (stacks.Count <= stackIndex)
        {
            Debug.LogWarning("stackIndex is out of bounds.");
            return null;
        }
        #endregion

        List<BehaviourCommand> stack = stacks[stackIndex];
        
        /*
        print("stackindex: " + stackIndex);
        print("commandindex: " + commandIndex);
        print("stack count: " + stacks.Count);
        print("count in target stack: " + stacks[stackIndex].Count);
        */
        
        return commandIndex >= stack.Count ? null : stack[commandIndex];
    }

    #region Debugging

    /// <summary>
    /// Prints out the current stack index, and ID if it is assigned one.
    /// </summary>
    public void PrintCurrentStackInfo()
    {
        print("current stack index: " + currentStackIndex);
        print("current stack ID: " + GetStackIdByIndex(currentStackIndex));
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
    private int AddNewStack()
    {
        List<BehaviourCommand> newStack = new List<BehaviourCommand>();
        int newStackIndex = stacks.Count;
        stacks.Add(newStack);
        return newStackIndex;
    }

    public EntityManager CreateNewStack()
    {
        int newStackIndex = AddNewStack();

        GoToStackMeta(newStackIndex);

        return this;
    }

    public int GetStackIndexById(string id)
    {
        int stackId = stackIDs.ContainsKey(id) ? stackIDs[id] : -1;

        if (stackId == -1)
        {
            Debug.LogError("No stack found with ID: " + id);
        }

        return stackId;
    }

    public string GetStackIdByIndex(int index)
    {

        string id = "NO ID ASSIGNED";

        foreach (string key in stackIDs.Keys)
        {
            if (stackIDs[key] == index)
            {
                id = key;
                break;
            }
        }

        return id;
    }

    public EntityManager SetStackIdentifer(string id, int index = -1)
    {
        stackIDs[id] = index == -1 ? currentStackIndex : index;
        return this;
    }

    public EntityManager GoToStackMeta(int index)
    {
        currentStackIndex = index;
        prevStackIndexStack.Push(index);

        return this;
    }

    public EntityManager GoToStackMeta(string id)
    {
        currentStackIndex = stackIDs[id];
        prevStackIndexStack.Push(stackIDs[id]);

        return this;
    }

    public EntityManager GotoNextStackMeta()
    {
        if (currentStackIndex < stacks.Count - 1)
        {
            currentStackIndex++;
        }
        else
        {
            Debug.LogWarning("Tried to go to next stack when currentStackIndex was at end of stacks list.");
        }

        return this;
    }

    public EntityManager AddMarker(string markerName)
    {

        return AddMarker(markerName, MARKER_INDICATOR);
    }

    private EntityManager AddMarker(string markerName, string symbol)
    {
        return AddCommandToStack($"{symbol}{markerName}");
    }

    public EntityManager BackMeta_UNINDENT()
    {
        if (prevStackIndexStack.Count > 1)
        {
            prevStackIndexStack.Pop();
            currentStackIndex = prevStackIndexStack.Peek();
        }
        else
        {
            Debug.LogError("Tried to call Back() with no previous stacks!");
        }

        return this;
    }

    // spawns
    public EntitySpawn CreateNewSpawn_DOUBLE_INDENT(DynamicParam<EntityType> entityType, DynamicParam<string> id, int count, float directionOffset)
    {
        AddCommandToStack("LoadSpawn", id);

        // create a new stack for the spawn and go to it
        // SET ITS ID TO MATCH THE SPAWN'S ID
        int newStackIndex = AddNewStack();
        GoToStackMeta(newStackIndex);
        SetStackIdentifer(id.GetParamValue());

        EntitySpawn e = new EntitySpawn(entityType.GetParamValue(), this, count, directionOffset, newStackIndex);

        string idVal = id.GetParamValue();
        if (idVal != "")
        {
            if (spawns.ContainsKey(idVal))
            {
                Debug.LogWarning($"another spawn already exists with the name {idVal} so we're just not gonna put it in the master list.");
            } else
            {
                spawns.Add(idVal, e);
            }
        }

        //EntitySpawnGroup g = new EntitySpawnGroup();
        //g.AddSpawn(e);


        return e;
    }

    public EntitySpawn CreateNewSpawnArc_DOUBLE_INDENT(DynamicParam<EntityType> entityType, DynamicParam<string> id, int count, float directionOffset, float arcSizeDegs, float spawnDistance)
    {
        AddCommandToStack("LoadSpawn", id);

        // create a new stack for the spawn and go to it
        // SET ITS ID TO MATCH THE SPAWN'S ID
        int newStackIndex = AddNewStack();
        GoToStackMeta(newStackIndex);
        SetStackIdentifer(id.GetParamValue());

        EntitySpawn e = new EntitySpawnArc(entityType.GetParamValue(), this, newStackIndex, count, directionOffset, arcSizeDegs, spawnDistance);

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


    #endregion

    #region Runtime Commands
    /*
     * Commands that will need to be saved in the stack and replicated at runtime.
     */

    /// <summary>
    /// Wait the specified amount of time before continuing down the stack.
    /// </summary>
    /// <param name="time"></param>
    /// <returns></returns>
    [HcConstruction(ChainType.Entity)]
    public EntityManager Wait(DynamicParam<float> time)
    {
        return AddCommandToStack(MethodBase.GetCurrentMethod().Name, time);
    }

    /// <summary>
    ///  Wait a random amount of time between the two specified values before continuing down the stack.
    /// </summary>
    /// <returns></returns>
    [HcConstruction(ChainType.Entity)]
    public EntityManager WaitRandom(DynamicParam<float> min, DynamicParam<float> max)
    {
        return AddCommandToStack(MethodBase.GetCurrentMethod().Name, min, max);
    }


    /// <summary>
    /// Spawn a single entity. This is mostly a shorthand command - if you're spawning more than one bullet, you should use CreateNewSpawn. 
    /// </summary>
    [HcConstruction(ChainType.Entity)]
    public EntityManager SpawnOne_INDENT(EntityType eType = EntityType.Circle, int in_newStackIndex = 0, EntityInstance inst = null)
    {
        // construction
        if (inst == null)
        {
            // create a new stack for the newly spawned guys
            int newStackIndex = AddNewStack();

            // pass the new stack index along with other params
            AddCommandToStack(MethodBase.GetCurrentMethod().Name, eType, newStackIndex);

            GoToStackMeta(newStackIndex);

            return this;
        }

        // runtime
        else
        {
            // testing - just spawn 1 guy
            EntityInstance i = GameManager.instance.SpawnEntity(eType);

            // TODO:
            i.transform.position = transform.position;
            i.InitEntity(GameManager.instance.activeEntityManager, in_newStackIndex, 0, 0);

            return null;
        }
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
    [HcConstruction(ChainType.Entity)]
    public EntityManager Despawn(EntityInstance inst = null)
    {

        // construction 
        if (inst == null)
        {
            return AddCommandToStack(MethodBase.GetCurrentMethod().Name);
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
    [HcConstruction(ChainType.Entity)]
    public EntityManager DespawnInstant(EntityInstance inst = null)
    {

        // construction 
        if (inst == null)
        {
            return AddCommandToStack(MethodBase.GetCurrentMethod().Name);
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
    [HcConstruction(ChainType.Entity)]
    public EntityManager SetFloatAttribute(EntityFloatAttribute attr, DynamicParam<float> newVal, EntityInstance inst = null)
    {
        // construction
        if (inst == null)
        {
            return AddCommandToStack(MethodBase.GetCurrentMethod().Name, attr, newVal);
        }

        // runtime
        else
        {
            inst.SetFloat(attr, newVal.GetParamValue(inst));

            return null;
        }
    }

    /// <summary>
    /// Sets the position of the entity.
    /// </summary>
    [HcConstruction(ChainType.Entity)]
    public EntityManager SetPositionVector(DynamicParam<Vector2> pos, EntityInstance inst = null)
    {
        // construction
        if (inst == null)
        {
            return AddCommandToStack(MethodBase.GetCurrentMethod().Name, pos);
        }

        // runtime
        else
        {
            inst.basePosition = pos.GetParamValue(inst);
            return null;
        }
    }

    // shorthand for above
    [HcConstruction(ChainType.Entity)]
    public EntityManager SetPosition(DynamicParam<float> x, DynamicParam<float> y, EntityInstance inst = null)
    {
        // construction
        if (inst == null)
        {
            return AddCommandToStack(MethodBase.GetCurrentMethod().Name, x, y);
        }

        // runtime
        else
        {
            inst.basePosition = new Vector2(x.GetParamValue(inst), y.GetParamValue(inst));
            return null;
        }
    }

    [HcConstruction(ChainType.Entity)]
    public EntityManager SetVisible(DynamicParam<bool> visible, EntityInstance inst = null)
    {

        // construction
        if (inst == null)
        {
            return AddCommandToStack(MethodBase.GetCurrentMethod().Name, visible);

        }

        // runtime
        else
        {
            inst.SetVisible(visible.GetParamValue(inst));
            return null;
        }
    }

    /// <summary>
    /// Binds the base value of an attribute to the given function.
    /// </summary>
    [HcConstruction(ChainType.Entity)]
    public EntityManager SetBaseBinding(EntityFloatAttribute attr, AttributeBinding<float> binding, EntityInstance inst = null)
    {

        // construction
        if (inst == null)
        {
            return AddCommandToStack(MethodBase.GetCurrentMethod().Name, attr, binding);

        }

        // runtime
        else
        {

            inst.baseFloatBindings[attr] = new EntityInstance.FloatBindingInstance((FloatBinding)binding, inst.timeSinceSpawn);

            return null;
        }
    }

    /// <summary>
    /// Overlays the output of the given function onto the given attribute.
    /// </summary>
    [HcConstruction(ChainType.Entity)]
    public EntityManager AddOverlayBinding(EntityFloatAttribute attr, AttributeBinding<float> binding, EntityInstance inst = null)
    {

        // construction
        if (inst == null)
        {
            return AddCommandToStack(MethodBase.GetCurrentMethod().Name, attr, binding);
        }

        // runtime
        else
        {

            if (inst.overlayFloatBindings.ContainsKey(attr))
            {
                inst.overlayFloatBindings[attr].Add(new EntityInstance.FloatBindingInstance((FloatBinding)binding, inst.timeSinceSpawn));
            }
            else
            {
                inst.overlayFloatBindings[attr] = new List<FloatBindingInstance>() { new EntityInstance.FloatBindingInstance((FloatBinding)binding, inst.timeSinceSpawn) };
            }
            return null;
        }
    }

    /// <summary>
    /// Binds this entity's base position to the given function.
    /// </summary>
    [HcConstruction(ChainType.Entity)]
    public EntityManager SetBasePositionBinding(Vec2Binding binding, EntityInstance inst = null)
    {

        // construction
        if (inst == null)
        {
            return AddCommandToStack(MethodBase.GetCurrentMethod().Name, binding);
        }

        // runtime
        else
        {
            inst.basePositionBinding = new EntityInstance.Vec2BindingInstance(binding, inst.timeSinceSpawn);
            return null;
        }
    }

    /// <summary>
    /// Overlays the output of the given function onto the given attribute.
    /// </summary>
    [HcConstruction(ChainType.Entity)]
    public EntityManager AddOverlayPositionBinding(Vec2Binding binding, EntityInstance inst = null)
    {

        // construction
        if (inst == null)
        {
            return AddCommandToStack(MethodBase.GetCurrentMethod().Name, binding);
        }

        // runtime
        else
        {

            if (inst.overlayPositionBindings != null)
            {
                inst.overlayPositionBindings.Add(new EntityInstance.Vec2BindingInstance(binding, inst.timeSinceSpawn));
            }
            else
            {
                inst.overlayPositionBindings = new List<Vec2BindingInstance>() { new EntityInstance.Vec2BindingInstance(binding, inst.timeSinceSpawn) };
            }
            return null;
        }

    }

    /// <summary>
    /// Clears the base binding of a given attribute.
    /// </summary>
    [HcConstruction(ChainType.Entity)]
    public EntityManager ClearBaseBinding(EntityFloatAttribute attr, EntityInstance inst = null)
    {

        // construction
        if (inst == null)
        {
            return AddCommandToStack(MethodBase.GetCurrentMethod().Name, attr);
        }

        // runtime
        else
        {
            // apply to base is always true here, since the base binding was consistently setting the base attribute value.

            if (inst.baseFloatBindings.ContainsKey(attr))
            {
                inst.baseFloatBindings.Remove(attr);
            }
            else
            {
                //Debug.LogError($"Tried to remove base binding for attribute {attr.ToString()}, but no such base binding exists!");
            }

            return null;
        }

    }

    /// <summary>
    /// Clears all overlay bindings on the given attribute.
    /// </summary>
    [HcConstruction(ChainType.Entity)]
    public EntityManager ClearOverlayBindings(EntityFloatAttribute attr, bool applyToBase = true, EntityInstance inst = null)
    {

        // construction
        if (inst == null)
        {
            return AddCommandToStack(MethodBase.GetCurrentMethod().Name, attr, applyToBase);
        }

        // runtime
        else
        {
            if (applyToBase)
            {
                inst.SetFloat(attr, inst.ParseFinalAttributeValue(attr));
            }

            if (inst.overlayFloatBindings.ContainsKey(attr))
            {
                inst.overlayFloatBindings[attr].Clear();
            }

            return null;
        }

    }

    /// <summary>
    /// Clears this entity's base position binding.
    /// </summary>
    [HcConstruction(ChainType.Entity)]
    public EntityManager ClearBasePositionBinding(EntityInstance inst = null)
    {

        // construction
        if (inst == null)
        {
            return AddCommandToStack(MethodBase.GetCurrentMethod().Name);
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
    [HcConstruction(ChainType.Entity)]
    public EntityManager ClearOverlayPositionBindings(bool applyToBase = true, EntityInstance inst = null)
    {

        // construction
        if (inst == null)
        {
            return AddCommandToStack(MethodBase.GetCurrentMethod().Name, applyToBase);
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
                inst.basePosition = inst.ParseFinalPositionValue();
            }

            inst.overlayPositionBindings = null;

            return null;
        }

    }

    /// <summary>
    /// Tween the given attribute from its current value to the given <paramref name="targetValue"/> over <paramref name="time"/>. The specified <paramref name="easeType"/> is applied to the tween.
    /// </summary>
    [HcConstruction(ChainType.Entity)]
    public EntityManager TweenFloatAbsolute(EntityFloatAttribute attr, DynamicParam<float> targetValue, DynamicParam<float> time, LeanTweenType easeType = LeanTweenType.notUsed, EntityInstance inst = null)
    {

        // construction
        if (inst == null)
        {
            return AddCommandToStack(MethodBase.GetCurrentMethod().Name, attr, targetValue, time, easeType);
        }

        // runtime
        else
        {
            // if the selected attribute already has a tween going, cancel it
            if (inst.activeAttributeTweens.ContainsKey(attr))
            {
                LeanTween.cancel(inst.gameObject, inst.activeAttributeTweens[attr].id);
            }


            // create the tween
            inst.activeAttributeTweens[attr] = LeanTween.value(inst.gameObject, inst.GetFloat(attr, true), targetValue.GetParamValue(inst), time.GetParamValue(inst)).setOnUpdate((float val) =>
            {
                inst.SetFloat(attr, val);
            }).setOnComplete(() =>
            {
                // remove the tween on complete
                inst.activeAttributeTweens.Remove(attr);
            }).setEase(easeType); // apply ease

            return null;
        }
    }

    /// <summary>
    /// Shorthand for TweenFloatAbsolute with speed.
    /// </summary>
    [HcConstruction(ChainType.Entity)]
    public EntityManager TweenSpeed(DynamicParam<float> targetValue, DynamicParam<float> time, LeanTweenType easeType = LeanTweenType.easeInOutQuad, EntityInstance inst = null)
    {

        // construction
        if (inst == null)
        {
            return AddCommandToStack(MethodBase.GetCurrentMethod().Name, targetValue, time, easeType);
        }

        // runtime
        else
        {
            TweenFloatAbsolute(EntityFloatAttribute.speed, targetValue, time, easeType, inst);

            return null;
        }
    }

    /// <summary>
    /// Tween the given attribute from its initial value to that initial value plus the specified <paramref name="offset"/> over <paramref name="time"/>. The specified <paramref name="easeType"/> is applied to the tween.
    /// </summary>
    [HcConstruction(ChainType.Entity)]
    public EntityManager TweenFloatRelative(EntityFloatAttribute attr, DynamicParam<float> offset, DynamicParam<float> time, LeanTweenType easeType = LeanTweenType.notUsed, EntityInstance inst = null)
    {
        // construction
        if (inst == null)
        {
            return AddCommandToStack(MethodBase.GetCurrentMethod().Name, attr, offset, time, easeType);
        }

        // runtime
        else
        {
            // pretty cool how the new schema lets you do this
            return TweenFloatAbsolute(attr, inst.GetFloat(attr) + offset.GetParamValue(inst), time.GetParamValue(inst), easeType, inst);
        }
    }

    [HcConstruction(ChainType.Entity)]
    /// <summary>
    /// Indicates the beginning of a parallel behaviour.
    /// </summary>
    public EntityManager Parallel_INDENT(string stackID, bool gotoNewStackmeta = true, int firstCommandIndex = 0)
    {

        // construction

        int nextStackIndex = -1;
        if (stackIDs.ContainsKey(stackID))
        {
            nextStackIndex = stackIDs[stackID];
        }
        else
        {
            nextStackIndex = stacks.Count;

            stacks.Add(new List<BehaviourCommand>());

            stackIDs[stackID] = nextStackIndex;
        }

        // this is definitely bad practice, but not really any other way to make construction + runtime versions with different signatures
        AddCommandToStack("Parallel_RUNTIME", nextStackIndex, firstCommandIndex);

        if (gotoNewStackmeta)
        {
            GoToStackMeta(nextStackIndex);
        }

        return this;
    }

    /// <summary>
    /// This function is for INTERNAL use, DO NOT use it while writing hyperchain manually!
    /// </summary>
    public void Parallel_RUNTIME(int nextStackIndex, int firstCommandIndex, EntityInstance inst)
    {
        if (inst != null)
        {
            StackTraversal st = new StackTraversal(nextStackIndex, firstCommandIndex);
            inst.stackTraversals.Add(st);
            EntityInstance.ExecuteUntilWait(st, inst.manager, inst.stackTraversals, inst, out inst.currentStackTraversal, inst.stackTraversals.Count - 1);

        }
        else
        {
            Debug.LogError("Parellel_RUNTIME called with a null EntityInstance?");
        }
    }

    /// <summary>
    /// Stops all active parallel behaviours on this entity.
    /// </summary>
    /// <param name="inst"></param>
    /// <returns></returns>
    [HcConstruction(ChainType.Entity)]
    public EntityManager StopParallels(EntityInstance inst = null)
    {

        // construction
        if (inst == null)
        {
            return AddCommandToStack(MethodBase.GetCurrentMethod().Name);
        }

        // runtime
        else
        {
            // just get rid of all stack traversals except the first one
            for (int i = inst.stackTraversals.Count - 1; i > 0; i--)
            {
                inst.stackTraversals.RemoveAt(i);
            }

            return null;
        }
    }

    /// <summary>
    /// Forces this entity's active stack traversal to go to the location of the marker specified by the given <paramref name="markerName"/>. If the marker cannot be located, nothing happens.
    /// </summary>
    [HcConstruction(ChainType.Entity)]
    public EntityManager GotoMarker(string markerName, EntityInstance inst = null)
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
            inst.GotoAnyMarker($"{EntityManager.MARKER_INDICATOR}{markerName}");
            return null;
        }
    }

    /// <summary>
    /// Forces this entity's active stack traversal to go to index 0 of the specified stack.
    /// </summary>
    [HcConstruction(ChainType.Entity)]
    public EntityManager GotoStack(int index, EntityInstance inst = null)
    {

        // construction
        if (inst == null)
        {
            return AddCommandToStack(MethodBase.GetCurrentMethod().Name, index);
        }

        // runtime
        else
        {
            // no need to do a null check here since there's always an active traversal
            inst.currentStackTraversal.GoToNewStack(index);

            return null;
        }
    }

    [HcConstruction(ChainType.Entity)]
    public EntityManager GotoPrevStack(EntityInstance inst = null)
    {

        // construction
        if (inst == null)
        {
            return AddCommandToStack(MethodBase.GetCurrentMethod().Name);
        }

        // runtime
        else
        {
            // no need to do a null check here since there's always an active traversal
            inst.currentStackTraversal.GoToPreviousStack();

            return null;
        }
    }

    [HcConstruction(ChainType.Entity)]
    public EntityManager GotoStackByID(DynamicParam<string> id, EntityInstance inst = null)
    {
        if (inst == null)
        {
            return AddCommandToStack(MethodBase.GetCurrentMethod().Name, id);
        }
        else
        {
            GotoStack(inst.manager.GetStackIndexById(id.GetParamValue(inst)), inst);
            return null;
        }
    }

    [HcConstruction(ChainType.Entity)]
    public EntityManager Loop_INDENT(DynamicParam<int> loopTo, string loopName = "Loop")
    {
        // construction
        return AddCommandToStack($"{LOOP_INDICATOR}{loopName}", loopTo.GetParamValue());
    }

    [HcConstruction(ChainType.Entity)]
    public EntityManager EndLoop_UNINDENT(EntityInstance inst = null)
    {

        return AddMarker(LOOP_END_TAG, MARKER_INDICATOR);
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

    [HcConstruction(ChainType.Entity)]
    public EntityManager PickByIndex_INDENT(System.Func<int, bool> pickFunction, string targetStackID = "", int newStackIndex = -1, EntityInstance inst = null)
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

    [HcConstruction(ChainType.Entity)]
    public EntityManager FaceTowardsPlayer(EntityInstance inst = null)
    {

        // construction
        if (inst == null)
        {
            return AddCommandToStack(MethodBase.GetCurrentMethod().Name);
        }

        // runtime
        else
        {
            inst.FaceTowardsPlayer();

            return null;
        }
    }

    [HcConstruction(ChainType.Entity)]
    public EntityManager FaceTowardsLocation(DynamicParam<Vector2> location, EntityInstance inst = null)
    {

        // construction
        if (inst == null)
        {
            return AddCommandToStack(MethodBase.GetCurrentMethod().Name, location);
        }

        // runtime
        else
        {
            inst.SetFloat(EntityFloatAttribute.movementDirection, Utilities.VectorToAngle((location.GetParamValue(inst) - (Vector2)inst.transform.position).normalized) - inst.radialOffset);

            return null;
        }
    }

    [HcConstruction(ChainType.Entity)]
    public EntityManager RandomizeFloatIndividual(EntityFloatAttribute attr, DynamicParam<float> min, DynamicParam<float> max, EntityInstance inst = null)
    {

        // construction
        if (inst == null)
        {
            return AddCommandToStack(MethodBase.GetCurrentMethod().Name, attr, min, max);
        }

        // runtime
        else
        {
            inst.SetFloat(attr, Random.Range(min.GetParamValue(inst), max.GetParamValue(inst)));

            return null;
        }
    }

    [HcConstruction(ChainType.Entity)]
    public EntityManager VaryFloatBy(EntityFloatAttribute attr, DynamicParam<float> min, DynamicParam<float> max, EntityInstance inst = null)
    {

        // construction
        if (inst == null)
        {
            return AddCommandToStack(MethodBase.GetCurrentMethod().Name, attr, min, max);
        }

        // runtime
        else
        {
            inst.SetFloat(attr, inst.GetFloat(attr, true) + Random.Range(min.GetParamValue(inst), max.GetParamValue(inst)));

            return null;
        }
    }

    [HcConstruction(ChainType.Entity)]
    public EntityManager DistributeFloatByIndex(EntityFloatAttribute attr, DynamicParam<float> start, DynamicParam<float> incr, EntityInstance inst = null)
    {

        // construction
        if (inst == null)
        {
            return AddCommandToStack(MethodBase.GetCurrentMethod().Name, attr, start, incr);
        }

        // runtime
        else
        {
            inst.SetFloat(attr, start.GetParamValue(inst) + incr.GetParamValue(inst) * inst.spawnIndex);

            return null;
        }
    }

    [HcConstruction(ChainType.Entity)]
    public EntityManager SetColor(DynamicParam<Color> c, EntityInstance inst = null)
    {

        // construction
        if (inst == null)
        {
            return AddCommandToStack(MethodBase.GetCurrentMethod().Name, c);
        }

        // runtime
        else
        {
            inst.SetColor(c.GetParamValue(inst));
            return null;
        }
    }

    [HcConstruction(ChainType.Entity)]
    public EntityManager SetSprite(DynamicParam<string> spriteName, EntityInstance inst = null)
    {

        // construction
        if (inst == null)
        {
            return AddCommandToStack(MethodBase.GetCurrentMethod().Name, spriteName);
        }

        // runtime
        else
        {
            inst.SetSprite(spriteName.GetParamValue(inst));
            return null;
        }
    }

    [HcConstruction(ChainType.Entity)]
    public EntityManager MakeKillable(DynamicParam<float> hp, EntityInstance inst = null)
    {

        // construction
        if (inst == null)
        {
            return AddCommandToStack(MethodBase.GetCurrentMethod().Name, hp);
        }

        // runtime
        else
        {
            if (inst.GetComponent<EnemyHealth>() != null)
            {
                //Debug.LogWarning("MakeKillable was called on an Entity that is already killable.");
                EnemyHealth eh = inst.gameObject.AddComponent<EnemyHealth>();
                eh.SetHealth(hp.GetParamValue(inst));
            }
            else
            {
                // add a rigidbody first so the entity can register collisions with the player's bullets
                Rigidbody2D rb = inst.gameObject.AddComponent<Rigidbody2D>();
                rb.bodyType = RigidbodyType2D.Kinematic;

                EnemyHealth eh = inst.gameObject.AddComponent<EnemyHealth>();
                eh.Init();
                eh.SetHealth(hp.GetParamValue(inst));
            }
            return null;
        }
    }

    [HcConstruction(ChainType.Entity)]
    public EntityManager RemoveKillable(EntityInstance inst = null)
    {

        // construction
        if (inst == null)
        {
            return AddCommandToStack(MethodBase.GetCurrentMethod().Name);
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

    [HcConstruction(ChainType.Entity)]
    public EntityManager LoadSpawn(DynamicParam<string> id, EntityInstance inst = null)
    {

        // construction
        if (inst == null)
        {
            return AddCommandToStack(MethodBase.GetCurrentMethod().Name, id);
        }

        // runtime
        else
        {
            string idValue = id.GetParamValue(inst);
            if (inst.spawnInstances.ContainsKey(idValue))
            {
                inst.activeSpawnInstance = inst.spawnInstances[idValue];
            }
            else
            {
                //Debug.LogError($"No spawnInstance with ID {id} found.");

                // if we don't have a spawn instance with ID, try to load it from parent

                if (!inst.manager.spawns.ContainsKey(idValue))
                {
                    Debug.LogError($"No spawn group found for id {idValue}");
                    return null;
                }

                // grab spawn group from parent.spawngroups
                var sp = new EntitySpawnInstance(inst.manager.spawns[idValue], inst);
                inst.spawnInstances.Add(idValue, sp);
                inst.activeSpawnInstance = sp;
            }
            return null;
        }
    }

    [HcConstruction(ChainType.Entity)]
    /// <summary>
    /// Resets the currently loaded spawn.
    /// </summary>
    public EntityManager ResetSpawn(EntityInstance inst = null)
    {

        // construction
        if (inst == null)
        {
            return AddCommandToStack(MethodBase.GetCurrentMethod().Name);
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

    [HcConstruction(ChainType.Entity)]
    public EntityManager SpawnCount(DynamicParam<int> count, EntityInstance inst = null)
    {

        // construction
        if (inst == null)
        {
            return AddCommandToStack(MethodBase.GetCurrentMethod().Name, count);
        }

        // runtime
        else
        {
            if (inst.activeSpawnInstance == null)
            {
                Debug.LogError("SpawnRatio called with no active spawnInstance loaded!");
                return null;
            }

            inst.SpawnCountFromInstance(count.GetParamValue(inst), inst.activeSpawnInstance);
            return null;
        }
    }

    [HcConstruction(ChainType.Entity)]
    public EntityManager SpawnRatio(DynamicParam<float> ratio, EntityInstance inst = null)
    {
        // construction
        if (inst == null)
        {
            return AddCommandToStack(MethodBase.GetCurrentMethod().Name, ratio);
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
            int toSpawn = Mathf.FloorToInt(c * ratio.GetParamValue(inst));

            inst.SpawnCountFromInstance(toSpawn, inst.activeSpawnInstance);
            return null;
        }
    }

    [HcConstruction(ChainType.Entity)]
    public EntityManager SetUpdateFunc(System.Action<EntityInstance> func, EntityInstance inst = null)
    {

        // construction
        if (inst == null)
        {
            return AddCommandToStack(MethodBase.GetCurrentMethod().Name, func);
        }

        // runtime
        else
        {
            inst.updateFunc = func;

            return null;
        }
    }

    [HcConstruction(ChainType.Entity)]
    public EntityManager SetAnim(DynamicParam<string> animName, string goToAnim = "", EntityInstance inst = null)
    {

        // construction
        if (inst == null)
        {
            return AddCommandToStack(MethodBase.GetCurrentMethod().Name, animName, goToAnim);
        }

        // runtime
        else
        {

            inst.playOnEnd = goToAnim;

            // grab the anim from the resource loader
            MicroAnim m = ResourceLoader.instance.GetMicroAnim(animName.GetParamValue(inst));

            if (m != null)
            {
                inst.animFrameIndex = 0;
                inst.activeAnim = m;
            }
            return null;
        }
    }

    [HcConstruction(ChainType.Entity)]
    public EntityManager AddTag(DynamicParam<string> tag, EntityInstance inst = null)
    {

        // construction
        if (inst == null)
        {
            return AddCommandToStack(MethodBase.GetCurrentMethod().Name, tag);
        }

        // runtime
        else
        {
            inst.AddTag(tag.GetParamValue(inst));
            return null;
        }
    }

    [HcConstruction(ChainType.Entity)]
    public EntityManager RemoveTag(DynamicParam<string> tag, EntityInstance inst = null)
    {

        // construction
        if (inst == null)
        {
            return AddCommandToStack(MethodBase.GetCurrentMethod().Name, tag);
        }

        // runtime
        else
        {
            inst.tags.Remove(tag.GetParamValue(inst));
            GameManager.instance.OnTagRemoved(inst, tag.GetParamValue(inst));
            return null;
        }
    }

    [HcConstruction(ChainType.Entity)]
    public EntityManager PickByTag(DynamicParam<string> tag, string newStackID = "", int newStackIndex = -1, EntityInstance inst = null)
    {


        // construction
        if (inst == null)
        {
            newStackIndex = AddNewStack();

            if (newStackID != "")
            {
                SetStackIdentifer(newStackID, newStackIndex);
            }

            return AddCommandToStack(MethodBase.GetCurrentMethod().Name, tag, newStackID, newStackIndex);
        }

        // runtime
        else
        {
            if (inst.tags.Contains(tag.GetParamValue(inst)))
            {
                inst.currentStackTraversal.GoToNewStack(newStackIndex);
            }
            return null;
        }
    }

    [HcConstruction(ChainType.Entity)]
    public EntityManager SetDestroyOnScreenExit(DynamicParam<bool> destroyOnScreenExit, EntityInstance inst = null)
    {

        // construction
        if (inst == null)
        {
            return AddCommandToStack(MethodBase.GetCurrentMethod().Name, destroyOnScreenExit);
        }

        // runtime
        else
        {
            inst.destroyOnScreenExit = destroyOnScreenExit.GetParamValue(inst);
            return null;
        }
    }

    [HcConstruction(ChainType.Entity)]
    public EntityManager SetSortingOrder(DynamicParam<int> sortingOrder, EntityInstance inst = null)
    {

        // construction
        if (inst == null)
        {
            return AddCommandToStack(MethodBase.GetCurrentMethod().Name, sortingOrder);
        }

        // runtime
        else
        {
            inst.SetSortingOrder(sortingOrder.GetParamValue(inst));
            return null;
        }
    }

    [HcConstruction(ChainType.Entity)]
    public EntityManager FaceAwayFromParent(DynamicParam<float> offset, EntityInstance inst = null)
    {

        // construction
        if (inst == null)
        {
            return AddCommandToStack(MethodBase.GetCurrentMethod().Name, offset);
        }

        // runtime
        else
        {

            if (inst.spawnedBy != null)
            {
                inst.SetFloat(EntityFloatAttribute.movementDirection, Utilities.VectorToAngle((inst.transform.position - inst.spawnedBy.transform.position).normalized) + offset.GetParamValue(inst));
            }
            else
            {
                Debug.LogError("FaceAwayFromParent called with no parent assigned!");
            }
            return null;
        }
    }

    [HcConstruction(ChainType.Entity)]
    public EntityManager DoDialogue(DynamicParam<string> dialogue, DynamicParam<bool> left, DynamicParam<bool> doPortrait, EntityInstance inst = null)
    {

        // construction
        if (inst == null)
        {
            return AddCommandToStack(MethodBase.GetCurrentMethod().Name, dialogue, left, doPortrait);
        }

        // runtime
        else
        {
            DialogueManager.instance.DoDialogue(dialogue.GetParamValue(inst), left.GetParamValue(inst), doPortrait.GetParamValue(inst));

            inst.currentStackTraversal.SetNextCommandTimer(DialogueManager.DIALOGUE_MAX_WAIT_TIME, true);
            return null;
        }
    }

    [HcConstruction(ChainType.Entity)]
    public EntityManager SetPortraitInfo(DynamicParam<bool> left, DynamicParam<string> charName, DynamicParam<string> charDescription, DynamicParam<string> spriteName, EntityInstance inst = null)
    {

        // construction
        if (inst == null)
        {
            return AddCommandToStack(MethodBase.GetCurrentMethod().Name, left, charName, charDescription, spriteName);
        }

        // runtime
        else
        {
            DialogueManager.instance.SetPortraitInfo(left.GetParamValue(inst), charName.GetParamValue(inst), charDescription.GetParamValue(inst), spriteName.GetParamValue(inst));

            return null;
        }
    }

    [HcConstruction(ChainType.Entity)]
    public EntityManager DespawnAllBullets(bool bomb = false, EntityInstance inst = null)
    {

        // construction
        if (inst == null)
        {
            return AddCommandToStack(MethodBase.GetCurrentMethod().Name, bomb);
        }

        // runtime
        else
        {
            GameManager.instance.DespawnAllBullets(bomb);

            return null;
        }
    }

    [HcConstruction(ChainType.Entity)]
    public EntityManager EndDialogue(EntityInstance inst = null)
    {
        // construction
        if (inst == null)
        {
            return AddCommandToStack(MethodBase.GetCurrentMethod().Name);
        }

        // runtime
        else
        {
            DialogueManager.instance.CloseDialogueBox();
            return null;
        }
    }

    [HcConstruction(ChainType.Entity)]
    public EntityManager Fade(DynamicParam<bool> fadeIn, DynamicParam<float> time, LeanTweenType easeType = LeanTweenType.easeInSine, EntityInstance inst = null)
    {

        // construction
        if (inst == null)
        {
            return AddCommandToStack(MethodBase.GetCurrentMethod().Name, fadeIn, time, easeType);
        }

        // runtime
        else
        {
            // disable collider until the bullet has materialized fully
            inst.col.enabled = false;

            bool inOrOut = fadeIn.GetParamValue(inst);

            LeanTween.value(inst.gameObject, inOrOut ? 0 : 1, inOrOut ? 1 : 0, time.GetParamValue(inst)).setOnUpdate((float val) =>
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

    [HcConstruction(ChainType.Entity)]
    public EntityManager GrowIn(DynamicParam<float> size, DynamicParam<float> time, EntityInstance inst = null)
    {

        // construction
        if (inst == null)
        {
            return AddCommandToStack(MethodBase.GetCurrentMethod().Name, size, time);
        }

        // runtime
        else
        {
            LeanTween.value(inst.gameObject, 0, size.GetParamValue(inst), time.GetParamValue(inst)).setOnUpdate((float val) =>
            {
                inst.SetFloat(EntityFloatAttribute.size, val);
            });

            return null;
        }

    }

    [HcConstruction(ChainType.Entity)]
    public EntityManager Do(System.Action<EntityInstance> command, EntityInstance inst = null)
    {

        // construction
        if (inst == null)
        {
            return AddCommandToStack(MethodBase.GetCurrentMethod().Name, command);
        }

        // runtime
        else
        {
            // call the command on this instance
            command(inst);
            return null;
        }
    }

    [HcConstruction(ChainType.Entity)]
    public EntityManager DriftTo(DynamicParam<Vector2> targetPos, DynamicParam<float> time, LeanTweenType easeType = LeanTweenType.easeInOutQuad, EntityInstance inst = null)
    {
        if (inst == null)
        {
            return AddCommandToStack(MethodBase.GetCurrentMethod().Name, targetPos, time, easeType);

        }
        else
        {
            DoDrift(inst, targetPos.GetParamValue(inst), time.GetParamValue(inst), easeType);
            return null;
        }
    }

    [HcConstruction(ChainType.Entity)]
    public EntityManager DriftRelative(DynamicParam<Vector2> targetPos, DynamicParam<float> time, LeanTweenType easeType = LeanTweenType.easeInOutQuad, EntityInstance inst = null)
    {
        if (inst == null)
        {
            return AddCommandToStack(MethodBase.GetCurrentMethod().Name, targetPos, time, easeType);

        }
        else
        {
            DoDrift(inst, inst.basePosition + (Vector3)targetPos.GetParamValue(inst), time.GetParamValue(inst), easeType);
            return null;
        }
    }

    private void DoDrift(EntityInstance inst, Vector2 target, float time, LeanTweenType easeType)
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

    [HcConstruction(ChainType.Entity)]
    /// <summary>
    /// NOTE: This doesn't take into account whether the spawner actually still exists.
    /// TODO: consider making it so when an entity despawns, it destroys all parented entities
    /// </summary>
    /// <param name="parented"></param>
    /// <param name="inst"></param>
    /// <returns></returns>
    public EntityManager SetParentedToSpawner(DynamicParam<bool> parented, EntityInstance inst = null)
    {

        // construction
        if (inst == null)
        {
            return AddCommandToStack(MethodBase.GetCurrentMethod().Name, parented);
        }

        // runtime
        else
        {
            bool p = parented.GetParamValue(inst);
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

    [HcConstruction(ChainType.Entity)]
    public EntityManager IncrementSpawnRadialOffset(DynamicParam<float> offset, EntityInstance inst = null)
    {
        // construction
        if (inst == null)
        {
            return AddCommandToStack(MethodBase.GetCurrentMethod().Name, offset);

        }

        // runtime
        else
        {
            if (inst.activeSpawnInstance != null)
            {
                inst.activeSpawnInstance.additionalRadialOffset += offset.GetParamValue(inst);
            }

            return null;
        }
    }

    [HcConstruction(ChainType.Entity)]
    public EntityManager SetVariable<T>(string name, DynamicParam<T> value, EntityInstance inst = null)
    {
        // construction
        if (inst == null)
        {
            return AddGenericCommandToStack(MethodBase.GetCurrentMethod().Name, typeof(T), name, value);

        }

        // runtime
        else
        {
            inst.SetVariable<T>(name, value.GetParamValue(inst));

            return null;
        }
    }

    [HcConstruction(ChainType.Entity)]
    public EntityManager SetCollideable(DynamicParam<bool> colliderOn, EntityInstance inst = null)
    {
        // construction
        if (inst == null)
        {
            return AddCommandToStack(MethodBase.GetCurrentMethod().Name, colliderOn);

        }

        // runtime
        else
        {
            inst.col.enabled = colliderOn.GetParamValue(inst);

            return null;
        }
    }

    [HcConstruction(ChainType.Entity)]
    public EntityManager Print(DynamicParam<string> text, EntityInstance inst = null)
    {
        // construction
        if (inst == null)
        {
            return AddCommandToStack(MethodBase.GetCurrentMethod().Name, text);

        }

        // runtime
        else
        {
            print(inst.name + ": " + text.GetParamValue(inst));

            return null;
        }
    }

    [HcConstruction(ChainType.Entity)]
    public EntityManager ClearSymmetry(EntityInstance inst = null)
    {
        // construction
        if (inst == null)
        {
            return AddCommandToStack(MethodBase.GetCurrentMethod().Name);

        }

        // runtime
        else
        {
            Vector3 pos = inst.transform.localPosition;

            ClearBaseBinding(EntityFloatAttribute.movementDirection, inst);
            ClearBasePositionBinding(inst);
            ClearOverlayBindings(EntityFloatAttribute.movementDirection, false, inst);
            ClearOverlayPositionBindings(false, inst);


            // reset all variables related to symmetry

            inst.mirrorHorizontally = false;
            inst.mirrorVertically = false;

            //float newFacingDirec = inst.GetFloat(FloatAttribute.facingDirection, true) + inst.radialOffset;
            inst.radialOffset = 0;
            //inst.SetFloat(FloatAttribute.facingDirection, newFacingDirec);

            inst.transform.localPosition = pos;
            inst.basePosition = pos;

            return null;
        }
    }

    [HcConstruction(ChainType.Entity)]
    public EntityManager SetSpeed(DynamicParam<float> value, EntityInstance inst = null)
    {
        return SetFloatAttribute(EntityFloatAttribute.speed, value, inst);
    }

    [HcConstruction(ChainType.Entity)]
    public EntityManager SetSize(DynamicParam<float> value, EntityInstance inst = null)
    {
        return SetFloatAttribute(EntityFloatAttribute.size, value, inst);
    }

    [HcConstruction(ChainType.Entity)]
    public EntityManager SetMovementDirection(DynamicParam<float> value, EntityInstance inst = null)
    {
        return SetFloatAttribute(EntityFloatAttribute.movementDirection, value, inst);
    }

    [HcConstruction(ChainType.Entity)]
    public EntityManager SetFacingDirection(DynamicParam<float> value, EntityInstance inst = null)
    {
        return SetFloatAttribute(EntityFloatAttribute.facingDirection, value);
    }

    [HcConstruction(ChainType.Entity)]
    public EntityManager DespawnAllSpawned(EntityInstance inst = null)
    {
        // construction
        if (inst == null)
        {
            return AddCommandToStack(MethodBase.GetCurrentMethod().Name);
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

    [HcConstruction(ChainType.Entity)]
    public EntityManager Branch(DynamicParam<bool> condition, EntityInstance inst = null)
    {
        int newStackIndex = AddNewStack();

        AddCommandToStack(MethodBase.GetCurrentMethod().Name + "_RUNTIME", condition, newStackIndex);

        GoToStackMeta(newStackIndex);

        return this;
    }

    /// <summary>
    /// This function is for INTERNAL use, DO NOT use it while writing hyperchain manually!
    /// </summary>
    public void Branch_RUNTIME(DynamicParam<bool> condition, int newStackIndex, EntityInstance inst)
    {
        if (inst != null)
        {
            if (condition.GetParamValue(inst))
            {
                GotoStack(newStackIndex, inst);
            }
        }
    }

    [HcConstruction(ChainType.Entity)]
    public EntityManager EndBranch(EntityInstance inst = null)
    {
        // construction
        if (inst == null)
        {
            AddCommandToStack(MethodBase.GetCurrentMethod().Name);

            BackMeta_UNINDENT();
            return this;
        }

        // runtime
        else
        {
            inst.currentStackTraversal.GoToPreviousStack();

            return null;
        }
    }

    [HcConstruction(ChainType.Entity)]
    public EntityManager SetDestroySpawnedEntitiesOnDeath(DynamicParam<bool> value, EntityInstance inst = null)
    {
        // construction
        if (inst == null)
        {
            AddCommandToStack(MethodBase.GetCurrentMethod().Name, value);

            return this;
        }

        // runtime
        else
        {
            inst.destroySpawnedEntitiesOnDeath = value.GetParamValue(inst);

            return null;
        }
    }

    [HcConstruction(ChainType.Entity)]
    public EntityManager SetIsPlayerProjectile(DynamicParam<bool> value, EntityInstance inst = null)
    {
        // construction
        if (inst == null)
        {
            AddCommandToStack(MethodBase.GetCurrentMethod().Name, value);

            return this;
        }

        // runtime
        else
        {
            inst.isPlayerProjectile = value.GetParamValue(inst);

            return null;
        }
    }

    [HcConstruction(ChainType.Entity)]
    public EntityManager SetDamage(DynamicParam<float> value, EntityInstance inst = null)
    {
        // construction
        if (inst == null)
        {
            AddCommandToStack(MethodBase.GetCurrentMethod().Name, value);

            return this;
        }

        // runtime
        else
        {
            inst.damage = value.GetParamValue(inst);

            return null;
        }
    }

    [HcConstruction(ChainType.Entity)]
    public EntityManager SetRotationMode(DynamicParam<EntityRotationMode> value, EntityInstance inst = null)
    {
        // construction
        if (inst == null)
        {
            AddCommandToStack(MethodBase.GetCurrentMethod().Name, value);

            return this;
        }

        // runtime
        else
        {
            inst.SetRotationMode(value.GetParamValue(inst));

            return null;
        }
    }

    [HcConstruction(ChainType.Entity)]
    public EntityManager SetRotation(DynamicParam<float> value, DynamicParam<Space> space, EntityInstance inst = null)
    {
        // construction
        if (inst == null)
        {
            AddCommandToStack(MethodBase.GetCurrentMethod().Name, value, space);

            return this;
        }

        // runtime
        else
        {
            inst.SetRotation(value.GetParamValue(inst), space.GetParamValue(inst));

            return null;
        }
    }

    [HcConstruction(ChainType.Entity)]
    public EntityManager PlaySound(DynamicParam<string> soundName, EntityInstance inst = null)
    {
        // construction
        if (inst == null)
        {
            AddCommandToStack(MethodBase.GetCurrentMethod().Name, soundName);

            return this;
        }

        // runtime
        else
        {
            AudioManager.PlaySound(soundName.GetParamValue(inst));

            return null;
        }
    }

    [HcConstruction(ChainType.Entity)]
    public EntityManager PerformOnDeath( int onDeathStack = -1, EntityInstance inst = null)
    {
        // construction
        if (inst == null)
        {
            onDeathStack = AddNewStack();

            AddCommandToStack(MethodBase.GetCurrentMethod().Name, onDeathStack);

            GoToStackMeta(onDeathStack);

            return this;
        }

        // runtime
        else
        {
            inst.onDeathStack = onDeathStack;

            return null;
        }
    }

    [HcConstruction(ChainType.Entity)]
    public EntityManager Die(bool dropPickups = true, EntityInstance inst = null)
    {
        // construction
        if (inst == null)
        {
            AddCommandToStack(MethodBase.GetCurrentMethod().Name, dropPickups);

            return this;
        }

        // runtime
        else
        {
            inst.OnDeath(dropPickups);

            return null;
        }
    }

    [HcConstruction(ChainType.Entity)]
    public EntityManager DropOnDeath(DynamicParam<string> poolName, DynamicParam<int> count, EntityInstance inst = null)
    {
        // construction
        if (inst == null)
        {
            AddCommandToStack(MethodBase.GetCurrentMethod().Name, poolName, count);

            return this;
        }

        // runtime
        else
        {
            inst.AddDrop(poolName.GetParamValue(inst), count.GetParamValue(inst));

            return null;
        }
    }

    [HcConstruction(ChainType.Entity)]
    public EntityManager DropInstant(DynamicParam<string> poolName, DynamicParam<int> count, EntityInstance inst = null)
    {
        // construction
        if (inst == null)
        {
            AddCommandToStack(MethodBase.GetCurrentMethod().Name, poolName, count);

            return this;
        }

        // runtime
        else
        {
            inst.DoDrop(poolName.GetParamValue(inst), count.GetParamValue(inst));

            return null;
        }
    }

    [HcConstruction(ChainType.Entity)]
    public EntityManager DieBoss(EntityInstance inst = null)
    {
        // construction
        if (inst == null)
        {
            AddCommandToStack(MethodBase.GetCurrentMethod().Name);

            return this;
        }

        // runtime
        else
        {
            inst.OnDeathBoss();

            return null;
        }
    }

    [HcConstruction(ChainType.Entity)]
    public EntityManager StartBossCombat(DynamicParam<string> bossName, DynamicParam<int> healthBarCount, EntityInstance inst = null)
    {
        // construction
        if (inst == null)
        {
            AddCommandToStack(MethodBase.GetCurrentMethod().Name, bossName, healthBarCount);

            return this;
        }

        // runtime
        else
        {
            if (inst.GetComponent<EnemyHealth>() != null)
            {
                Debug.Log("Tried to make regular enemy into boss, which is not supported. Call RemoveKillable first if you want to do this!");
            } else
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
                    bh.InitBossHealthBar(bossName.GetParamValue(inst), healthBarCount.GetParamValue(inst));
                }
            }

            return null;
        }
    }

    [HcConstruction(ChainType.Entity)]
    public EntityManager BossPhase_INDENT(DynamicParam<string> phaseName, DynamicParam<float> hp, DynamicParam<float> maxTime, EntityInstance inst = null)
    {
        // construction
        if (inst == null)
        {
            return AddCommandToStack(MethodBase.GetCurrentMethod().Name, phaseName, hp, maxTime);
        }

        // runtime
        else
        {
            BossHealth bh = inst.GetComponent<BossHealth>();

            if (bh != null)
            {
                bh.OnNewPhaseStart(hp.GetParamValue(inst), phaseName.GetParamValue(inst), maxTime.GetParamValue(inst), out float waitTime);

                inst.ApplyWait(waitTime);
            }
            else
            {
                Debug.LogError("StartBossPhase called on Entity with no BossHealth component attached! Make sure to only call StartBossPhase on the active boss enemy!");
            }

            // phases are just infinite loops
            inst.currentStackTraversal.loopTraversals.Push(new LoopTraversal(-1, true));

            return null;
        }
    }
    public EntityManager MarkBossPhaseEnd_UNINDENT()
    {
        // construction only
        return AddMarker(PHASE_END_TAG, MARKER_INDICATOR);
    }

    [HcConstruction(ChainType.Entity)]
    public EntityManager DoParticles(ParticleType particleType, EntityInstance inst = null)
    {
        // construction
        if (inst == null)
        {
            AddCommandToStack(MethodBase.GetCurrentMethod().Name, particleType);

            return this;
        }

        // runtime
        else
        {
            ParticleManager.instance.DoParticles(particleType, inst.transform.position);

            return null;
        }
    }

    [HcConstruction(ChainType.Entity)]
    public EntityManager FreezeMovement(EntityInstance inst = null)
    {
        // construction
        if (inst == null)
        {
            AddCommandToStack(MethodBase.GetCurrentMethod().Name);

            return this;
        }

        // runtime
        else
        {
            SetSpeed(0, inst);
            ClearBaseBinding(EntityFloatAttribute.speed, inst);
            ClearOverlayBindings(EntityFloatAttribute.speed, true, inst);
            ClearBasePositionBinding(inst);
            ClearOverlayPositionBindings(true, inst);

            return null;
        }
    }

    [HcConstruction(ChainType.Entity)]
    public EntityManager DoBossDeathEffects(EntityInstance inst = null)
    {
        // construction
        if (inst == null)
        {
            AddCommandToStack(MethodBase.GetCurrentMethod().Name);

            return this;
        }

        // runtime
        else
        {
            EffectsManager.instance.DoBossDeathShake();
            return null;
        }
    }

    [HcConstruction(ChainType.Entity)]
    public EntityManager WaitForHealthBarDelay(EntityInstance inst = null)
    {
        // construction
        if (inst == null)
        {
            AddCommandToStack(MethodBase.GetCurrentMethod().Name);

            return this;
        }

        // runtime
        else
        {
            EffectsManager.instance.DoBossDeathShake();
            return null;
        }
    }

    [HcConstruction(ChainType.Entity)]
    public EntityManager SetBombImmune(DynamicParam<bool> bombImmune, EntityInstance inst = null)
    {
        // construction
        if (inst == null)
        {
            AddCommandToStack(MethodBase.GetCurrentMethod().Name, bombImmune);

            return this;
        }

        // runtime
        else
        {
            inst.bombImmune = bombImmune.GetParamValue(inst);
            return null;
        }
    }

    [HcConstruction(ChainType.Entity)]
    public EntityManager SetMaterialFloat(DynamicParam<string> floatName, DynamicParam<float> floatValue, EntityInstance inst = null)
    {
        // construction
        if (inst == null)
        {
            AddCommandToStack(MethodBase.GetCurrentMethod().Name, floatName, floatValue);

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

    #endregion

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
    movementDirection, facingDirection, speed, size
}

public enum EntityRotationMode
{
    /// <summary>
    /// The entity will not automatically rotate. It will keep its starting rotation, or any rotate set for it with SetRotation.
    /// </summary>
    StaticRotation,
    /// <summary>
    /// The entity will face its facing direction, which is an attribute that can be set independently of movement direction. Use this if you want, for example, a spinning sawblade projectile.
    /// </summary>
    FacingDirection,
    /// <summary>
    /// The entity will face its movementDirection. Be warned that, if you're using position bindings, this will not make the entity face in the exact direction of its movement.
    /// </summary>
    MovementDirection,
    /// <summary>
    /// The entity will face the actual direction of its movement. This is done by tracking the entity's actual transform position between frames.
    /// </summary>
    ActualMovement
}




