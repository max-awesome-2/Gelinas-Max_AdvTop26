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


    private Vector3 spawnPosOffset;

    private bool spawnAtSpawner = true;
    private Vector3 spawnPosAbsolute;

    // mirroring and symmetry
    private MirrorMode mirrorMode = MirrorMode.None;
    private MirrorSource mirrorSource = MirrorSource.FacingDirection; 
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
    [HCNodeDescription("Sets stagger variables of the target entity spawn.")]
    [HCPortTooltip("staggerTime", "The base time delay between each shot.")]
    [HCPortTooltip("staggerAccel", "The amount by which the stagger delay will increase each shot.")]
    [HCPortTooltip("minTime", "The minimum lower bound for the stagger time (staggerAccel will not bring it below this amount).")]
    [HCPortTooltip("maxTime", "The maximum upper bound for the stagger time (staggerAccel will not bring it above this amount).")]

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
    [HCPortTooltip("playShootSound", "If true, the shoot sound will be played whenever an entity is spawned from the target entity spawn.")]
    public HCEntitySpawn SetPlayShootSound(bool playShootSound)
    {
        this.playShootSound = playShootSound;

        return this;
    }

    [HcConstruction(HCNodeType.SpawnModifier)]
    [HCNodeDescription("Sets the spawn position offset.")]
    [HCPortTooltip("offset", "Entities spawned by the target entity spawn will be spawned this many units away from the spawning entity.")]
    public HCEntitySpawn SetSpawnPositionOffset(Vector3 offset)
    {
        spawnPosOffset = offset;

        return this;
    }

    [HcConstruction(HCNodeType.SpawnModifier)]
    [HCPortTooltip("position", "Entities spawned from the target entity spawn will be spawned at this position.")]
    public HCEntitySpawn SetSpawnPositionAbsolute(Vector3 position)
    {
        spawnPosAbsolute = position;

        spawnAtSpawner = false;

        return this;
    }

    #endregion

    /// <summary>
    /// Returns the Vector3 offset that this bullet should be spawned at from its parent given its spawn index and the spawn position binding (if one is assigned).
    /// </summary>
    /// <param name="spawnIndex">The index of the bullet that's being spawned. This is used as input for the spawn position binding.</param>
    /// <returns></returns>
    public Vector3 GetSpawnPositionOffset(int spawnIndex)
    {
        return spawnPosOffset;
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
    [HCNodeDescription("Sets the mirror mode of the target entity spawn.")]
    [HCPortTooltip("mirrorMode", "None: Default. No copies are spawned." +
        "\nxAxis: The spawn is mirrored on the X axis (i.e. vertically mirrored)." +
        "\nyAxis: The spawn is mirrored on the Y axis (i.e. horizontally mirrored)." +
        "\nBothAxes: The spawn is mirrored on both axes.")]
    public HCEntitySpawn SetMirrorMode(MirrorMode mirrorMode)
    {
        this.mirrorMode = mirrorMode;
        return this;
    }

    [HcConstruction(HCNodeType.SpawnModifier)]
    [HCNodeDescription("Sets the mirror source of the target entity spawn.")]
    [HCPortTooltip("mirrorSource", "World: The global down vector is used as the base mirror axis." +
        "\nFacingDirection: The spawner's facing direction is used as the base mirror axis.")]
    public HCEntitySpawn SetMirrorSource(MirrorSource mirrorSource)
    {
        this.mirrorSource = mirrorSource;
        return this;
    }

    [HcConstruction(HCNodeType.SpawnModifier)]
    [HCNodeDescription("Sets the mirror spawn mode of the target entity spawn. Only relevant if the mirror mode is set to Both Axes.")]
    [HCPortTooltip("mirrorSpawnMode","All: Default. All four copies are spawned." +
        "\nOppositeOnly: Only the original and the opposite copy are spawned." +
        "\nAllButOpposite: Only the original and the two adjacent copies are spawned.")]
    public HCEntitySpawn SetMirrorSpawnMode(MirrorSpawnMode mirrorSpawnMode)
    {
        this.mirrorSpawnMode = mirrorSpawnMode;
        return this;
    }

    
    [HcConstruction(HCNodeType.SpawnModifier)]
    [HCNodeDescription("Sets radial symmetry variables on the target entity spawn.")]
    [HCPortTooltip("copies", "The number of radial symmetry axes, i.e. the number of copies that will be made, evenly distributed across the provided radius.")]
    [HCPortTooltip("radius", "Copies will be distributed evenly along this radius.")]
    public HCEntitySpawn SetRadialSymmetry(int copies = 1, float radius = 360)
    {
        radialSymmetryCopyCount = copies;

        radialSymmetryRadius = radius;

        return this;
    }


    public HCEntitySpawn SetRadialOffset(float offset)
    {
        this.radialOffset = offset;
        return this;
    }

    public HCEntitySpawn IncrementRadialOffset(float offset)
    {
        this.radialOffset += offset;
        return this;
    }

    [HcConstruction(HCNodeType.SpawnModifier)]
    [HCPortTooltip("playerSafeguard", "If true, entities spawned from the target entity spawn will not register collisions with the player.")]
    public HCEntitySpawn SetPlayerSafeguard(bool playerSafeguard)
    {
        this.playerSafeguard = playerSafeguard;
        return this;
    }

    [HcConstruction(HCNodeType.SpawnModifier)]
    [HCNodeDescription("Sets the LoopMode of the target entity spawn, which handles the way spawnIndex increments as entities are spawned.")]
    [HCPortTooltip("loopMode", "Repeat: Default. Every time an entity is spawned, spawnIndex increases. Once it reaches the maximum, it loops back around to zero." +
        "\nReverse: Every time an entity is spawned, spawnIndex decreases. When it reaches zero, it loops back around to the maximum." +
        "\nPingPong: Starts in Repeat mode. Once spawnIndex reaches the maximum, switches to Reverse mode. Swaps back to Repeat mode once spawnIndex hits zero.")]
    public HCEntitySpawn SetLoopMode(SpawnLoopMode loopMode)
    {
        this.loopMode = loopMode;
        return this;
    }

}

public enum MirrorMode {
    None, yAxis, xAxis, bothAxes
}

public enum MirrorSource
{
    World, FacingDirection
}

public enum MirrorSpawnMode
{
    All, OppositeOnly, AllButOpposite
}

public enum SpawnLoopMode
{
    Repeat, Reverse, PingPong
}