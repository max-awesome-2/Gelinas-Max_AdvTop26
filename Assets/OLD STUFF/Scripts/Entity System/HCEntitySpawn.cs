using Unity.VisualScripting;
using UnityEngine;
using System;
using System.Collections.Generic;
using static UnityEngine.RuleTile.TilingRuleOutput;

public class HCEntitySpawn
{
    /// <summary>
    /// Parent EntityParent.
    /// </summary>
    public HCCommandHost parentCommandHost;

    // stack for new bullet behaviours to point to
    private int stackIndex;

    // base variables
    public DynamicParam<int> count;
    public DynamicParam<float> directionOffset;
    public DynamicParam<bool> pointAtPlayer;

    // Stagger variables
    public DynamicParam<float> baseStaggerTime = 0;
    public DynamicParam<float> staggerTimeAccel = 0;
    public DynamicParam<float> minStaggerTime = 0f;
    public DynamicParam<float> maxStaggerTime = 1f;

    private Dictionary<string, Func<float, float>> activeFloatBindings = new Dictionary<string, Func<float, float>>();

    private DynamicParam<Vector2> activeSpawnPosBinding;

    private DynamicParam<Vector2> spawnPosOffset;

    private bool spawnAtSpawner = true;
    private DynamicParam<Vector2> spawnPosAbsolute;

    // mirroring and symmetry
    private DynamicParam<MirrorMode> mirrorMode = MirrorMode.None;
    private DynamicParam<MirrorSource> mirrorSource = MirrorSource.FacingAngle; 
    private DynamicParam<MirrorSpawnMode> mirrorSpawnMode = MirrorSpawnMode.All;

    // radial symmetry uses the spawner's position as origin by default
    private DynamicParam<int> radialSymmetryCopyCount = 1;

    private DynamicParam<float> radialOffset = 0;

    private DynamicParam<bool> playerSafeguard = true;

    private DynamicParam<EntityType> eType;

    public DynamicParam<bool> playShootSound = false;

    public HCEntitySpawn(DynamicParam<EntityType> entityType, HCCommandHost p, DynamicParam<int> count, DynamicParam<float> directionOffset, int stackIndex)
    {
        this.eType = entityType;
        this.count = count;
        this.directionOffset = directionOffset;
        parentCommandHost = p;

        this.stackIndex = stackIndex;
    }

    public void SpawnOne(int totalCount, int index, HCEntityInstance spawner, float additionalRadialOffset)
    {
        float radialOffsetIncrement = 360f / radialSymmetryCopyCount.GetParamValue();

        float playerFacingOffset = pointAtPlayer.GetParamValue() ? Utilities.VectorToAngle((PlayerController.instance.transform.position - spawner.transform.position).normalized) : 0;

        // the 'base offset' refers the the angle which will make up the main symmetry axis for any bullets spawned from this spawn
        float baseOffset = playerFacingOffset + directionOffset.GetParamValue() + additionalRadialOffset; // TODO: evaluate whether additional radial offset should be included here... i think so?

        Vector3 symmetryAxis = (mirrorSource.GetParamValue() == MirrorSource.World || mirrorMode.GetParamValue() == MirrorMode.None) ? Vector3.down : Quaternion.AngleAxis(baseOffset, Vector3.forward) * Vector3.down;

        List<bool[]> mirrorPasses = new List<bool[]>() { new bool[] { false, false } };

        MirrorMode realMirrorMode = mirrorMode.GetParamValue();
        MirrorSpawnMode realMirrorSpawnMode = mirrorSpawnMode.GetParamValue();

        if (realMirrorMode == MirrorMode.yAxis)
        {
            mirrorPasses.Add(new bool[] { true, false });
        }
        else if (realMirrorMode == MirrorMode.xAxis)
        {
            mirrorPasses.Add(new bool[] { false, true });
        }
        else if (realMirrorMode == MirrorMode.bothAxes)
        {
            if (realMirrorSpawnMode == MirrorSpawnMode.OppositeOnly || realMirrorSpawnMode == MirrorSpawnMode.All)
            {
                mirrorPasses.Add(new bool[] { true, true });
            }
            if (realMirrorSpawnMode == MirrorSpawnMode.AllButOpposite || realMirrorSpawnMode == MirrorSpawnMode.All)
            {
                mirrorPasses.Add(new bool[] { true, false });
                mirrorPasses.Add(new bool[] { false, true });
            }

        }

        foreach (bool[] mirrorVals in mirrorPasses)
        {
            for (int i = 0; i < radialSymmetryCopyCount.GetParamValue(); i++)
            {
                float totalRadialOffset = radialOffset.GetParamValue() + radialOffsetIncrement * i + baseOffset;

                SpawnOneReal(GameManager.instance.SpawnEntity(eType.GetParamValue()), totalCount, index, spawner, totalRadialOffset, mirrorVals[0], mirrorVals[1], symmetryAxis, i);
            }
        }
    }

    public virtual void SpawnOneReal(HCEntityInstance inst, int totalCount, int index, HCEntityInstance spawner, float radialOffset, bool mirroredHorizontal, bool mirroredVertical, Vector3 symmetryAxis, int radialSymmetryIndex)
    {
        if (radialOffset <= 0) radialOffset += 360;

        /*
        if (pointAtPlayer)
        {
            inst.FaceTowardsPlayer();
        }
        */

        inst.spawnedBy = spawner;

        spawner.spawnedEntities.Add(inst);

        if (spawnAtSpawner)
        {
            inst.transform.position = spawner.transform.position;
        } else
        {
            inst.transform.position = spawnPosAbsolute.GetParamValue();
        }

        inst.symmetryOrigin = inst.transform.position;

        Vector3 totalOffset = spawnPosOffset.GetParamValue() + GetSpawnPositionOffset(index);

        // rotate totaloffset around origin before adding it
        //totalOffset = Quaternion.AngleAxis(radialOffset, Vector3.forward) * totalOffset;

        inst.transform.position += totalOffset;
        inst.basePosition = inst.transform.localPosition; // reset base position

        // set symmetry variables
        inst.radialOffset = radialOffset;
        inst.mirrorHorizontally = mirroredHorizontal;
        inst.mirrorVertically = mirroredVertical;

        inst.symmetryAxis = symmetryAxis;

        inst.InitEntity(parentCommandHost, stackIndex, index, totalCount, radialSymmetryIndex);
        inst.ComputePosition();

        if (playerSafeguard.GetParamValue() && Vector2.Distance((Vector2)inst.transform.position, (Vector2)PlayerController.instance.transform.position) <= HCEntityInstance.SHOT_SPAWN_SAFE_DISTANCE)
        {
            // player safeguard - never spawn bullets ON TOP of the player
            inst.DespawnInstant();
        } 
    }

    #region Construction Commands

    [HcConstruction(HCNodeType.SpawnModifier)]
    /// <summary>
    /// Sets stagger variables.
    /// </summary>
    /// <param name="staggerTime"></param>
    /// <param name="staggerAccel"></param>
    /// <param name="minTime"></param>
    /// <param name="maxTime"></param>
    /// <returns></returns>
    public HCEntitySpawn Stagger(DynamicParam<float> staggerTime, DynamicParam<float> staggerAccel, DynamicParam<float> minTime, DynamicParam<float> maxTime)
    {
        baseStaggerTime = staggerTime;
        staggerTimeAccel = staggerAccel;
        minStaggerTime = minTime;
        maxStaggerTime = maxTime;

        return this;
    }

    [HcConstruction(HCNodeType.SpawnModifier)]
    public HCEntitySpawn PointAtPlayer(DynamicParam<bool> p)
    {
        pointAtPlayer = p;

        return this;
    }

    [HcConstruction(HCNodeType.SpawnModifier)]
    public HCEntitySpawn SetPlayShootSound(DynamicParam<bool> p)
    {
        playShootSound = p;

        return this;
    }

    /// <summary>
    /// Called when we're done working on this entity spawn - returns parent, which has already gone to this spawn's behavour stack.
    /// </summary>
    /// <returns></returns>
    public HCCommandHost DoneSpawnDescription()
    {
        // TODO: remove this function if and when we phase out hard coding hyperchain
        return parentCommandHost;
    }

    /*
    public EntitySpawn BindFloatToFunction(string attrName, Func<float, float> func, FuncTimeType timeType)
    {
        // NOTE - FuncTimeType is not implemented - for now, just use index
        activeFloatBindings[attrName] = func;

        return this;
    }
    */

    [HcConstruction(HCNodeType.SpawnModifier)]
    public HCEntitySpawn SetSpawnPositionOffset(DynamicParam<Vector2> offs)
    {
        spawnPosOffset = offs;

        return this;
    }

    [HcConstruction(HCNodeType.SpawnModifier)]
    public HCEntitySpawn SetSpawnPositionAbsolute(DynamicParam<Vector2> pos)
    {
        spawnPosAbsolute = pos;

        spawnAtSpawner = false;

        return this;
    }

    #endregion


    [HcConstruction(HCNodeType.SpawnModifier)]
    public HCEntitySpawn BindSpawnPositionToFunction(DynamicParam<Vector2> func)
    {
        activeSpawnPosBinding = func;

        return this;
    }



    /// <summary>
    /// Returns the Vector3 offset that this bullet should be spawned at from its parent given its spawn index and the spawn position binding (if one is assigned).
    /// </summary>
    /// <param name="spawnIndex">The index of the bullet that's being spawned. This is used as input for the spawn position binding.</param>
    /// <returns></returns>
    public Vector2 GetSpawnPositionOffset(int spawnIndex)
    {
        if (activeSpawnPosBinding == null)
        {
            return Vector3.zero;
        } else
        {

            return activeSpawnPosBinding.GetParamValue();
        }
    }

    public float GetUpdatedStaggerTime(int spawnIndex)
    {
        if (activeFloatBindings.ContainsKey("staggerTime"))
        {
            return activeFloatBindings["staggerTime"](spawnIndex);
        } else
        {
            return Mathf.Clamp(baseStaggerTime.GetParamValue() + spawnIndex * staggerTimeAccel.GetParamValue(), minStaggerTime.GetParamValue(), maxStaggerTime.GetParamValue());
        }
    }

    [HcConstruction(HCNodeType.SpawnModifier)]
    public HCEntitySpawn SetMirrorMode(DynamicParam<MirrorMode> mode)
    {
        this.mirrorMode = mode;
        return this;
    }

    [HcConstruction(HCNodeType.SpawnModifier)]
    public HCEntitySpawn SetMirrorSource(DynamicParam<MirrorSource> source)
    {
        this.mirrorSource = source;
        return this;
    }

    [HcConstruction(HCNodeType.SpawnModifier)]
    public HCEntitySpawn SetMirrorSpawnMode(DynamicParam<MirrorSpawnMode> mode)
    {
        this.mirrorSpawnMode = mode;
        return this;
    }

    [HcConstruction(HCNodeType.SpawnModifier)]
    public HCEntitySpawn SetRadialSymmetry(DynamicParam<int> copies)
    {
        this.radialSymmetryCopyCount = copies;
        return this;
    }


    [HcConstruction(HCNodeType.SpawnModifier)]
    public HCEntitySpawn SetRadialOffset(DynamicParam<float> offset)
    {
        this.radialOffset = offset;
        return this;
    }

    /*
    [HcConstruction(HCNodeType.SpawnModifier)]
    public EntitySpawn IncrementRadialOffset(float offset)
    {
        this.radialOffset += offset;
        return this;
    }
    */

    [HcConstruction(HCNodeType.SpawnModifier)]
    public HCEntitySpawn SetPlayerSafeguard(DynamicParam<bool> value)
    {
        playerSafeguard = value;
        return this;
    }
}

public enum FuncTimeType
{
    /// <summary>
    /// Passes the bullet's spawn index directly.
    /// The function will be given an int value from 0 to {count}.
    /// This should be used when you want the bounds of the pattern to scale based on the number of bullets. For example, a line that extends based on how large {count} is.
    /// You would use the Ratio types if you wanted, say, all your bullets to be squeezed into a line of a given size, no matter the size of {count}.
    /// </summary>
    SpawnIndex, 
    /// <summary>
    /// Passes the bullet's spawn index divided by {total number of bullets in the spawn}. 
    /// The function will be given a decimal value from 0 to {count / (count - 1)}.
    /// This should be used when the pattern forms a complete loop, where you want the final bullet not to overlap with the first one (think of a circle - if the first bullet was passed with 0, and the last bullet passed with 1, then they would overlap)
    /// </summary>
    SpawnIndexRatioCircle,
    /// <summary>
    /// Passes the bullet's spawn index divided by {total number of bullets in the spawn MINUS ONE}. 
    /// The function will be given a decimal value from 0 to 1.
    /// This should be used when the pattern does not form a loop.
    /// </summary>
    SpawnIndexRatioArc
}


public class EntitySpawnArc : HCEntitySpawn
{

    // Arc spawn variables
    public float arcSize;
    public float spawnDistance;

    private float arcSegment;

    public EntitySpawnArc(EntityType entityType, HCCommandHost p, int stackIndex, int count, float directionOffset, float arcSize, float spawnDistance) : base(entityType, p, count, directionOffset, stackIndex)
    {
        this.arcSize = arcSize;
        this.spawnDistance = spawnDistance;

        arcSegment = arcSize == 360 ? (arcSize / count) : arcSize / (count - 1);
    }

    public override void SpawnOneReal(HCEntityInstance inst, int totalCount, int index, HCEntityInstance spawner, float radialOffset, bool mirroredHorizontal, bool mirroredVertical, Vector3 symmetryAxis, int radialSymmetryAxis)
    {
        base.SpawnOneReal(inst, totalCount, index, spawner, radialOffset, mirroredHorizontal, mirroredVertical, symmetryAxis, radialSymmetryAxis);

        float directionOffset = arcSegment * index;

        inst.SetFloat(EntityFloatAttribute.movementDirection, inst.GetFloat(EntityFloatAttribute.movementDirection) + directionOffset - arcSize / 2f);

        inst.transform.position += (Vector3)Utilities.AngleToVector(inst.GetFloat(EntityFloatAttribute.movementDirection)) * spawnDistance;
    }

}

public enum MirrorMode {
    None, yAxis, xAxis, bothAxes
}

public enum MirrorSource
{
    World, FacingAngle
}

public enum MirrorSpawnMode
{
    All, OppositeOnly, AllButOpposite
}