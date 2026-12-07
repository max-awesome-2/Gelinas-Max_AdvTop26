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
    public HCCommandHost parentEntityManager;

    // stack for new bullet behaviours to point to
    private int stackIndex;

    // base variables
    public int count;
    public float directionOffset;
    public bool pointAtPlayer;

    // Stagger variables
    public float baseStaggerTime = 0;
    public float staggerTimeAccel = 0;
    public float minStaggerTime = 0f;
    public float maxStaggerTime = 1f;

    private Dictionary<string, Func<float, float>> activeFloatBindings = new Dictionary<string, Func<float, float>>();

    private Func<float, Vector2> activeSpawnPosBinding;

    private FuncTimeType spawnPosBindingTimeType = FuncTimeType.SpawnIndex;

    private Vector3 spawnPosOffset;

    private bool spawnAtSpawner = true;
    private Vector3 spawnPosAbsolute;

    // mirroring and symmetry
    private MirrorMode mirrorMode = MirrorMode.None;
    private MirrorSource mirrorSource = MirrorSource.FacingAngle; 
    private MirrorSpawnMode mirrorSpawnMode = MirrorSpawnMode.All;

    // radial symmetry uses the spawner's position as origin by default
    public int radialSymmetryCopyCount = 1;

    private float radialOffset = 0;

    private bool playerSafeguard = true;

    private EntityType eType;

    public bool playShootSound = false;

    private HCManager hcManager;

    private HCPlayer player;

    private float radialSymmetryRadius = 360;

    public SpawnLoopMode loopMode = SpawnLoopMode.Repeat;

    public HCEntitySpawn(EntityType entityType, HCCommandHost commandHost, int count, float directionOffset, int stackIndex)
    {
        this.eType = entityType;
        this.count = count;
        this.directionOffset = directionOffset;
        parentEntityManager = commandHost;

        this.stackIndex = stackIndex;

        // set hcmanager reference
        hcManager = commandHost.hcManager;
        player = hcManager.player;
    }

    public void SpawnOne(int index, HCEntityInstance spawner, float additionalRadialOffset)
    {
        // change copy count based on whether the radial symmetry is a complete circle or just an arc
        bool fullCircle = Mathf.Abs(radialSymmetryRadius - 360f) < 0.01f;
        int copyCount = fullCircle ? radialSymmetryCopyCount : radialSymmetryCopyCount - 1;
        copyCount = Mathf.Max(copyCount, 1);
        float radialOffsetIncrement = radialSymmetryRadius / copyCount;

        float arcOffset = fullCircle ? 0 : -radialSymmetryRadius / 2;
        if (radialSymmetryCopyCount == 1) arcOffset = 0;

        float playerFacingOffset = pointAtPlayer ? Utilities.VectorToAngle((player.transform.position - spawner.transform.position).normalized) : 0;

        // the 'base offset' refers the the angle which will make up the main symmetry axis for any bullets spawned from this spawn
        float baseOffset = playerFacingOffset + directionOffset + additionalRadialOffset + arcOffset; // TODO: evaluate whether additional radial offset should be included here... i think so?

        Vector3 symmetryAxis = (mirrorSource == MirrorSource.World || mirrorMode == MirrorMode.None) ? Vector3.down : Quaternion.AngleAxis(baseOffset, Vector3.forward) * Vector3.down;

        List<bool[]> mirrorPasses = new List<bool[]>() { new bool[] { false, false } };

        if (mirrorMode == MirrorMode.yAxis)
        {
            mirrorPasses.Add(new bool[] { true, false });
        }
        else if (mirrorMode == MirrorMode.xAxis)
        {
            mirrorPasses.Add(new bool[] { false, true });
        }
        else if (mirrorMode == MirrorMode.bothAxes)
        {
            if (mirrorSpawnMode == MirrorSpawnMode.OppositeOnly || mirrorSpawnMode == MirrorSpawnMode.All)
            {
                mirrorPasses.Add(new bool[] { true, true });
            }
            if (mirrorSpawnMode == MirrorSpawnMode.AllButOpposite || mirrorSpawnMode == MirrorSpawnMode.All)
            {
                mirrorPasses.Add(new bool[] { true, false });
                mirrorPasses.Add(new bool[] { false, true });
            }

        }

        foreach (bool[] mirrorVals in mirrorPasses)
        {
            for (int i = 0; i < radialSymmetryCopyCount; i++)
            {
                float totalRadialOffset = radialOffset + radialOffsetIncrement * i + baseOffset;

                SpawnOneReal(hcManager.SpawnEntity(eType), index, spawner, totalRadialOffset, mirrorVals[0], mirrorVals[1], symmetryAxis, i);
            }
        }
    }

    public virtual void SpawnOneReal(HCEntityInstance inst, int index, HCEntityInstance spawner, float radialOffset, bool mirroredHorizontal, bool mirroredVertical, Vector3 symmetryAxis, int radialSymmetryIndex)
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
            inst.transform.position = spawnPosAbsolute;
        }

        inst.symmetryOrigin = inst.transform.position;

        Vector3 totalOffset = spawnPosOffset + GetSpawnPositionOffset(index);

        // rotate totaloffset around origin before adding it
        //totalOffset = Quaternion.AngleAxis(radialOffset, Vector3.forward) * totalOffset;

        inst.transform.position += totalOffset;
        inst.basePosition = inst.transform.localPosition; // reset base position

        // set symmetry variables
        inst.radialOffset = radialOffset;
        inst.mirrorHorizontally = mirroredHorizontal;
        inst.mirrorVertically = mirroredVertical;

        inst.symmetryAxis = symmetryAxis;

        inst.InitEntity(parentEntityManager, stackIndex, index, radialSymmetryIndex);
        inst.ComputePosition();

        if (playerSafeguard && Vector2.Distance((Vector2)inst.transform.position, (Vector2)player.transform.position) <= HCEntityInstance.SHOT_SPAWN_SAFE_DISTANCE)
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
    public HCEntitySpawn SetStagger(float staggerTime, float staggerAccel = 0, float minTime = 0, float maxTime = 1)
    {
        baseStaggerTime = staggerTime;
        staggerTimeAccel = staggerAccel;
        minStaggerTime = minTime;
        maxStaggerTime = maxTime;

        return this;
    }

    [HcConstruction(HCNodeType.SpawnModifier)]
    [HCPortTooltip("facingPlayer", "If true, spawn pattern will be centered on player.")]
    public HCEntitySpawn SetFacingPlayer(bool facingPlayer = true)
    {
        pointAtPlayer = facingPlayer;

        return this;
    }

    [HcConstruction(HCNodeType.SpawnModifier)]
    public HCEntitySpawn SetPlayShootSound(bool p)
    {
        playShootSound = p;

        return this;
    }

    public HCEntitySpawn BindFloatToFunction(string attrName, Func<float, float> func, FuncTimeType timeType)
    {
        // NOTE - FuncTimeType is not implemented - for now, just use index
        activeFloatBindings[attrName] = func;

        return this;
    }

    [HcConstruction(HCNodeType.SpawnModifier)]
    public HCEntitySpawn SetSpawnPositionOffset(Vector3 offs)
    {
        spawnPosOffset = offs;

        return this;
    }

    [HcConstruction(HCNodeType.SpawnModifier)]
    public HCEntitySpawn SetSpawnPositionAbsolute(Vector3 pos)
    {
        spawnPosAbsolute = pos;

        spawnAtSpawner = false;

        return this;
    }

    #endregion


    [HcConstruction(HCNodeType.SpawnModifier)]
    public HCEntitySpawn BindSpawnPositionToFunction(Func<float, Vector2> func, FuncTimeType timeType = FuncTimeType.SpawnIndex)
    {
        activeSpawnPosBinding = func;

        spawnPosBindingTimeType = timeType;

        return this;
    }



    /// <summary>
    /// Returns the Vector3 offset that this bullet should be spawned at from its parent given its spawn index and the spawn position binding (if one is assigned).
    /// </summary>
    /// <param name="spawnIndex">The index of the bullet that's being spawned. This is used as input for the spawn position binding.</param>
    /// <returns></returns>
    public Vector3 GetSpawnPositionOffset(int spawnIndex)
    {
        if (activeSpawnPosBinding == null)
        {
            return Vector3.zero;
        } else
        {

            float spawnPosBindingInput = 0;

            if (spawnPosBindingTimeType == FuncTimeType.SpawnIndex)
            {
                spawnPosBindingInput = spawnIndex;
            }
            else if (spawnPosBindingTimeType == FuncTimeType.SpawnIndexRatioCircle)
            {
                spawnPosBindingInput = (float) spawnIndex / count;
            }
            else if (spawnPosBindingTimeType == FuncTimeType.SpawnIndexRatioArc)
            {
                spawnPosBindingInput = (float)spawnIndex / (count - 1);
            }

            return activeSpawnPosBinding(spawnPosBindingInput);
        }
    }

    public float GetUpdatedStaggerTime(int spawnIndex)
    {
        if (activeFloatBindings.ContainsKey("staggerTime"))
        {
            return activeFloatBindings["staggerTime"](spawnIndex);
        } else
        {
            return Mathf.Clamp(baseStaggerTime + spawnIndex * staggerTimeAccel, minStaggerTime, maxStaggerTime);
        }
    }

    [HcConstruction(HCNodeType.SpawnModifier)]
    public HCEntitySpawn SetMirrorMode(MirrorMode mode)
    {
        this.mirrorMode = mode;
        return this;
    }

    [HcConstruction(HCNodeType.SpawnModifier)]
    public HCEntitySpawn SetMirrorSource(MirrorSource source)
    {
        this.mirrorSource = source;
        return this;
    }

    [HcConstruction(HCNodeType.SpawnModifier)]
    public HCEntitySpawn SetMirrorSpawnMode(MirrorSpawnMode mode)
    {
        this.mirrorSpawnMode = mode;
        return this;
    }

    [HcConstruction(HCNodeType.SpawnModifier)]
    public HCEntitySpawn SetRadialSymmetry(int copies = 1, float radius = 360)
    {
        radialSymmetryCopyCount = copies;

        radialSymmetryRadius = radius;

        return this;
    }


    [HcConstruction(HCNodeType.SpawnModifier)]
    public HCEntitySpawn SetRadialOffset(float offset)
    {
        this.radialOffset = offset;
        return this;
    }

    [HcConstruction(HCNodeType.SpawnModifier)]
    public HCEntitySpawn IncrementRadialOffset(float offset)
    {
        this.radialOffset += offset;
        return this;
    }

    [HcConstruction(HCNodeType.SpawnModifier)]
    public HCEntitySpawn SetPlayerSafeguard(bool value)
    {
        playerSafeguard = value;
        return this;
    }

    [HcConstruction(HCNodeType.SpawnModifier)]
    public HCEntitySpawn SetLoopMode(SpawnLoopMode loopMode)
    {
        this.loopMode = loopMode;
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

/*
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

    public override void SpawnOneReal(HCEntityInstance inst, int index, HCEntityInstance spawner, float radialOffset, bool mirroredHorizontal, bool mirroredVertical, Vector3 symmetryAxis, int radialSymmetryAxis)
    {
        base.SpawnOneReal(inst, index, spawner, radialOffset, mirroredHorizontal, mirroredVertical, symmetryAxis, radialSymmetryAxis);

        float directionOffset = arcSegment * index;

        inst.SetFloat(EntityFloatAttribute.movementDirection, inst.GetFloat(EntityFloatAttribute.movementDirection) + directionOffset - arcSize / 2f);

        inst.transform.position += (Vector3)Utilities.AngleToVector(inst.GetFloat(EntityFloatAttribute.movementDirection)) * spawnDistance;
    }

}
*/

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

public enum SpawnLoopMode
{
    Repeat, Reverse, PingPong
}