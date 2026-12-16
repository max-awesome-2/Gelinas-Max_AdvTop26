using GraphProcessor;

// This file is auto-generated using the Danmaker -> Regenerate Hyperchain Node Classes menu item.
// It contains a single generated node class definition for each function in the project tagged with
// the [HcConstruction] attribute. See HCNodeClassGeneration.cs for more info.

[System.Serializable, NodeMenuItem("Hyperchain/EndDialogue")]
[HCNodeDescriptionAttribute("Ends the active dialogue.")]
public class EndDialogueNode : HCFlowNode
{
	public override string commandName => "EndDialogue";

	public override string name => "EndDialogue";

}

[System.Serializable, NodeMenuItem("Hyperchain/SetPosition")]
[HCNodeDescriptionAttribute("Sets the position of the active entity.")]
public class SetPositionNode : HCFlowNode
{
	public override string commandName => "SetPosition";

	public override string name => "SetPosition";

	[Input(name = "y", showAsDrawer = true)]
	public System.Single y;

	[Input(name = "x", showAsDrawer = true)]
	public System.Single x;

}

[System.Serializable, NodeMenuItem("Hyperchain/SetBaseBinding")]
[HCNodeDescriptionAttribute("Binds the base value of an attribute on the active entity to the given float.")]
[HCPortTooltip("attribute", "The attribute to bind.")]
[HCPortTooltip("binding", "The binding to apply. This could be a constant value or a dynamic value that changes over time.")]
public class SetBaseBindingNode : HCFlowNode
{
	public override string commandName => "SetBaseBinding";

	public override string name => "SetBaseBinding";

	[Input(name = "binding", showAsDrawer = true)]
	public System.Single binding;

	[Input(name = "attribute", showAsDrawer = true)]
	public EntityFloatAttribute attribute;

}

[System.Serializable, NodeMenuItem("Hyperchain/FaceTowardsPlayer")]
[HCNodeDescriptionAttribute("Sets the active entity's movement direction to face towards the player object.")]
public class FaceTowardsPlayerNode : HCFlowNode
{
	public override string commandName => "FaceTowardsPlayer";

	public override string name => "FaceTowardsPlayer";

}

[System.Serializable, NodeMenuItem("Hyperchain/SpawnModifiers/SetSpawnPositionOffset")]
[HCNodeDescriptionAttribute("Sets the spawn position offset.")]
[HCPortTooltip("offset", "Entities spawned by the target entity spawn will be spawned this many units away from the spawning entity.")]
public class SetSpawnPositionOffsetNode : HCSpawnModifierNode
{
	public override string commandName => "SetSpawnPositionOffset";

	public override string name => "SetSpawnPositionOffset";

	[Input(name = "offset", showAsDrawer = true)]
	public UnityEngine.Vector3 offset;

}

[System.Serializable, NodeMenuItem("Hyperchain/Break")]
[HCNodeDescriptionAttribute("Breaks out of the innermost active loop.")]
public class BreakNode : HCFlowTerminationNode
{
	public override string commandName => "Break";

	public override string name => "Break";

}

[System.Serializable, NodeMenuItem("Hyperchain/Print")]
[HCNodeDescriptionAttribute("This node prints / logs the given value to the Unity editor console.")]
[HCPortTooltip("value", "The value to be printed to the console.")]
public class PrintNode : HCFlowNode
{
	public override string commandName => "Print";

	public override string name => "Print";

	[Input(name = "value", showAsDrawer = true)]
	public System.Object value;

}

[System.Serializable, NodeMenuItem("Hyperchain/SpawnModifiers/SetMirrorSpawnMode")]
[HCNodeDescriptionAttribute("Sets the mirror spawn mode of the target entity spawn. Only relevant if the mirror mode is set to Both Axes.")]
[HCPortTooltip("mirrorSpawnMode", "All: Default. All four copies are spawned.\nOppositeOnly: Only the original and the opposite copy are spawned.\nAllButOpposite: Only the original and the two adjacent copies are spawned.")]
public class SetMirrorSpawnModeNode : HCSpawnModifierNode
{
	public override string commandName => "SetMirrorSpawnMode";

	public override string name => "SetMirrorSpawnMode";

	[Input(name = "mirrorSpawnMode", showAsDrawer = true)]
	public MirrorSpawnMode mirrorSpawnMode;

}

[System.Serializable, NodeMenuItem("Hyperchain/SpawnEntity")]
[HCNodeDescriptionAttribute("Spawns a single entity at the position of the current active entity. The spawned entity will be assigned to the New Flow Branch.")]
[HCPortTooltip("entityType", "The type of entity to spawn. These are loaded from the active Spawner's pool configuration.")]
public class SpawnEntityNode : HCFlowSplitNode
{
	public override string commandName => "SpawnEntity";

	public override string name => "SpawnEntity";

	[Input(name = "entityType", showAsDrawer = true)]
	public EntityType entityType = EntityType.Circle;

}

[System.Serializable, NodeMenuItem("Hyperchain/SetFacingDirection")]
[HCNodeDescriptionAttribute("Sets the facing direction of the active entity to the given value.")]
public class SetFacingDirectionNode : HCFlowNode
{
	public override string commandName => "SetFacingDirection";

	public override string name => "SetFacingDirection";

	[Input(name = "value", showAsDrawer = true)]
	public System.Single value;

}

[System.Serializable, NodeMenuItem("Hyperchain/ClearSymmetry")]
[HCNodeDescriptionAttribute("Removes all symmetry from the active entity.")]
public class ClearSymmetryNode : HCFlowNode
{
	public override string commandName => "ClearSymmetry";

	public override string name => "ClearSymmetry";

}

[System.Serializable, NodeMenuItem("Hyperchain/SetIntVariable")]
[HCNodeDescriptionAttribute("Sets the value of the specified int variable. If no variable exists yet with that name, one is created.")]
public class SetIntVariableNode : HCFlowNode
{
	public override string commandName => "SetIntVariable";

	public override string name => "SetIntVariable";

	[Input(name = "value", showAsDrawer = true)]
	public System.Int32 value;

	[Input(name = "variableName", showAsDrawer = true)]
	public System.String variableName;

}

[System.Serializable, NodeMenuItem("Hyperchain/DoBossDeathEffects")]
[HCNodeDescriptionAttribute("Performs the screen shake effect on boss death.")]
public class DoBossDeathEffectsNode : HCFlowNode
{
	public override string commandName => "DoBossDeathEffects";

	public override string name => "DoBossDeathEffects";

}

[System.Serializable, NodeMenuItem("Hyperchain/SetSize")]
[HCNodeDescriptionAttribute("Sets the size of the active entity to the given value.")]
public class SetSizeNode : HCFlowNode
{
	public override string commandName => "SetSize";

	public override string name => "SetSize";

	[Input(name = "value", showAsDrawer = true)]
	public System.Single value;

}

[System.Serializable, NodeMenuItem("Hyperchain/DespawnAllEntities")]
[HCNodeDescriptionAttribute("Despawns all entities on the screen.")]
public class DespawnAllEntitiesNode : HCFlowNode
{
	public override string commandName => "DespawnAllEntities";

	public override string name => "DespawnAllEntities";

	[Input(name = "bomb", showAsDrawer = true)]
	public System.Boolean bomb = false;

}

[System.Serializable, NodeMenuItem("Hyperchain/SetSortingOrder")]
[HCNodeDescriptionAttribute("Sets the sorting order on the active entity's SpriteRenderer.")]
public class SetSortingOrderNode : HCFlowNode
{
	public override string commandName => "SetSortingOrder";

	public override string name => "SetSortingOrder";

	[Input(name = "sortingOrder", showAsDrawer = true)]
	public System.Int32 sortingOrder;

}

[System.Serializable, NodeMenuItem("Hyperchain/GotoPrevList")]
[HCNodeDescriptionAttribute("Forces the active entity's instruction traversal to return the first instruction in the previous instruction sublist in its traversal stack.")]
public class GotoPrevListNode : HCFlowNode
{
	public override string commandName => "GotoPrevList";

	public override string name => "GotoPrevList";

}

[System.Serializable, NodeMenuItem("Hyperchain/AddOverlayBinding")]
[HCNodeDescriptionAttribute("Overlays the given float onto the specified attribute of the active entity.")]
[HCPortTooltip("attribute", "The attribute to modify.")]
[HCPortTooltip("binding", "The binding to apply. This could be a constant value or a dynamic value that changes over time.")]
public class AddOverlayBindingNode : HCFlowNode
{
	public override string commandName => "AddOverlayBinding";

	public override string name => "AddOverlayBinding";

	[Input(name = "combineType", showAsDrawer = true)]
	public BindingCombine combineType;

	[Input(name = "binding", showAsDrawer = true)]
	public System.Single binding;

	[Input(name = "attribute", showAsDrawer = true)]
	public EntityFloatAttribute attribute;

}

[System.Serializable, NodeMenuItem("Hyperchain/FreezeMovement")]
[HCNodeDescriptionAttribute("Sets speed to zero and clears all bindings on position & speed.")]
public class FreezeMovementNode : HCFlowNode
{
	public override string commandName => "FreezeMovement";

	public override string name => "FreezeMovement";

}

[System.Serializable, NodeMenuItem("Hyperchain/SetColor")]
[HCNodeDescriptionAttribute("Sets the color of the active entity. This will be applied directly to the entity's attached SpriteRenderer.")]
public class SetColorNode : HCFlowNode
{
	public override string commandName => "SetColor";

	public override string name => "SetColor";

	[Input(name = "color", showAsDrawer = true)]
	public UnityEngine.Color color;

}

[System.Serializable, NodeMenuItem("Hyperchain/DriftRelative")]
[HCNodeDescriptionAttribute("Tweens the active entity's position to a position offset from its current position by the target amount over the specified amount of time.")]
public class DriftRelativeNode : HCFlowNode
{
	public override string commandName => "DriftRelative";

	public override string name => "DriftRelative";

	[Input(name = "easeType", showAsDrawer = true)]
	public LeanTweenType easeType = LeanTweenType.easeInOutQuad;

	[Input(name = "time", showAsDrawer = true)]
	public System.Single time;

	[Input(name = "offset", showAsDrawer = true)]
	public UnityEngine.Vector2 offset;

}

[System.Serializable, NodeMenuItem("Hyperchain/SetY")]
[HCNodeDescriptionAttribute("Sets the Y axis position of the active entity.")]
public class SetYNode : HCFlowNode
{
	public override string commandName => "SetY";

	public override string name => "SetY";

	[Input(name = "y", showAsDrawer = true)]
	public System.Single y;

}

[System.Serializable, NodeMenuItem("Hyperchain/SetFloatVariable")]
[HCNodeDescriptionAttribute("Sets the value of the specified float variable. If no variable exists yet with that name, one is created.")]
public class SetFloatVariableNode : HCFlowNode
{
	public override string commandName => "SetFloatVariable";

	public override string name => "SetFloatVariable";

	[Input(name = "value", showAsDrawer = true)]
	public System.Single value;

	[Input(name = "variableName", showAsDrawer = true)]
	public System.String variableName;

}

[System.Serializable, NodeMenuItem("Hyperchain/DieBoss")]
[HCNodeDescriptionAttribute("Performs the boss death sequence on the active entity.")]
public class DieBossNode : HCFlowNode
{
	public override string commandName => "DieBoss";

	public override string name => "DieBoss";

}

[System.Serializable, NodeMenuItem("Hyperchain/StartBossCombat")]
[HCNodeDescriptionAttribute("Initiates a boss combat.")]
public class StartBossCombatNode : HCFlowNode
{
	public override string commandName => "StartBossCombat";

	public override string name => "StartBossCombat";

	[Input(name = "healthBarCount", showAsDrawer = true)]
	public System.Int32 healthBarCount;

	[Input(name = "bossName", showAsDrawer = true)]
	public System.String bossName;

}

[System.Serializable, NodeMenuItem("Hyperchain/DespawnAllSpawned")]
[HCNodeDescriptionAttribute("Despawns all entities that were spawned by the active entity.")]
public class DespawnAllSpawnedNode : HCFlowNode
{
	public override string commandName => "DespawnAllSpawned";

	public override string name => "DespawnAllSpawned";

}

[System.Serializable, NodeMenuItem("Hyperchain/SetSpeed")]
[HCNodeDescriptionAttribute("Sets the speed of the active entity to the given value.")]
public class SetSpeedNode : HCFlowNode
{
	public override string commandName => "SetSpeed";

	public override string name => "SetSpeed";

	[Input(name = "value", showAsDrawer = true)]
	public System.Single value;

}

[System.Serializable, NodeMenuItem("Hyperchain/SpawnModifiers/SetPlayShootSound")]
[HCPortTooltip("playShootSound", "If true, the shoot sound will be played whenever an entity is spawned from the target entity spawn.")]
public class SetPlayShootSoundNode : HCSpawnModifierNode
{
	public override string commandName => "SetPlayShootSound";

	public override string name => "SetPlayShootSound";

	[Input(name = "playShootSound", showAsDrawer = true)]
	public System.Boolean playShootSound;

}

[System.Serializable, NodeMenuItem("Hyperchain/StopParallel")]
[HCNodeDescriptionAttribute("If an active parallel flow branch with the given branchId exists on this entity, it will be stopped instantly.")]
public class StopParallelNode : HCFlowNode
{
	public override string commandName => "StopParallel";

	public override string name => "StopParallel";

	[Input(name = "branchId", showAsDrawer = true)]
	public System.String branchId;

}

[System.Serializable, NodeMenuItem("Hyperchain/DoDialogue")]
[HCNodeDescriptionAttribute("Begins a dialogue.")]
public class DoDialogueNode : HCFlowNode
{
	public override string commandName => "DoDialogue";

	public override string name => "DoDialogue";

	[Input(name = "doPortrait", showAsDrawer = true)]
	public System.Boolean doPortrait;

	[Input(name = "left", showAsDrawer = true)]
	public System.Boolean left;

	[Input(name = "dialogue", showAsDrawer = true)]
	public System.String dialogue;

}

[System.Serializable, NodeMenuItem("Hyperchain/StopParallels")]
[HCNodeDescriptionAttribute("This node stops all active parallel flow branches on this entity (created with the Parallel node). ")]
[HCPortTooltip("takeOverAsMainFlow", "By default, all parallel branches are stopped, but the root flow remains. If this is set to true, whichever flow this node is in (even if it is a parallel flow branch) will take over as the root flow, and the old root flow branch will be discarded along with other parallel branches.")]
public class StopParallelsNode : HCFlowNode
{
	public override string commandName => "StopParallels";

	public override string name => "StopParallels";

	[Input(name = "takeOverAsMainFlow", showAsDrawer = true)]
	public System.Boolean takeOverAsMainFlow;

}

[System.Serializable, NodeMenuItem("Hyperchain/TweenFloat")]
[HCNodeDescriptionAttribute("Tweens the given attribute from its current value to the given target value over the specified amount of time.")]
[HCPortTooltip("attribute", "The attribute to tween. Any pre-existing tweens that are currently acting on this attribute will be cancelled.")]
[HCPortTooltip("targetValue", "The value to tween the target attribute to.")]
[HCPortTooltip("time", "The amount of time (seconds) over which the tween will be performed.")]
[HCPortTooltip("relative", "If true, targetValue will be treated as an offset instead of an absolute target. For example, tweening to a target value of 2 will instead tween the attribute to whatever its initial value was + 2.")]
[HCPortTooltip("awaitCompletion", "If true, the active entity will wait until the tween is complete to move onto the next instruction. If false, it will move onto the next instruction immediately.")]
[HCPortTooltip("easeType", "The easing to be applied to the tween. If left as Not Used, the tween will be linear.")]
public class TweenFloatNode : HCFlowNode
{
	public override string commandName => "TweenFloat";

	public override string name => "TweenFloat";

	[Input(name = "easeType", showAsDrawer = true)]
	public LeanTweenType easeType = LeanTweenType.notUsed;

	[Input(name = "awaitCompletion", showAsDrawer = true)]
	public System.Boolean awaitCompletion = true;

	[Input(name = "relative", showAsDrawer = true)]
	public System.Boolean relative;

	[Input(name = "time", showAsDrawer = true)]
	public System.Single time;

	[Input(name = "targetValue", showAsDrawer = true)]
	public System.Single targetValue;

	[Input(name = "attribute", showAsDrawer = true)]
	public EntityFloatAttribute attribute;

}

[System.Serializable, NodeMenuItem("Hyperchain/RemoveTag")]
[HCNodeDescriptionAttribute("Removes the given tag from the active entity.")]
public class RemoveTagNode : HCFlowNode
{
	public override string commandName => "RemoveTag";

	public override string name => "RemoveTag";

	[Input(name = "tag", showAsDrawer = true)]
	public System.String tag;

}

[System.Serializable, NodeMenuItem("Hyperchain/DropInstant")]
[HCNodeDescriptionAttribute("Makes the active entity spawn the given number of the specified object instantly.")]
[HCPortTooltip("poolName", "The pool from which the object will be spawned (see the Spawner object).")]
public class DropInstantNode : HCFlowNode
{
	public override string commandName => "DropInstant";

	public override string name => "DropInstant";

	[Input(name = "count", showAsDrawer = true)]
	public System.Int32 count;

	[Input(name = "poolName", showAsDrawer = true)]
	public System.String poolName;

}

[System.Serializable, NodeMenuItem("Hyperchain/SetDestroySpawnedEntitiesOnDeath")]
[HCNodeDescriptionAttribute("Sets the destroySpawnedEntitiesOnDeath property of the active entity. If this property is true, then when the active entity is despawned or killed, it will also despawn all the entities that it spawned.")]
public class SetDestroySpawnedEntitiesOnDeathNode : HCFlowNode
{
	public override string commandName => "SetDestroySpawnedEntitiesOnDeath";

	public override string name => "SetDestroySpawnedEntitiesOnDeath";

	[Input(name = "value", showAsDrawer = true)]
	public System.Boolean value;

}

[System.Serializable, NodeMenuItem("Hyperchain/SetIsPlayerProjectile")]
[HCNodeDescriptionAttribute("Tags the active entity as a player projectile.")]
public class SetIsPlayerProjectileNode : HCFlowNode
{
	public override string commandName => "SetIsPlayerProjectile";

	public override string name => "SetIsPlayerProjectile";

	[Input(name = "value", showAsDrawer = true)]
	public System.Boolean value;

}

[System.Serializable, NodeMenuItem("Hyperchain/SetBombImmune")]
[HCNodeDescriptionAttribute("Sets the BombImmune property on the active entity. If this is true, the active entity will not be destroyed when the user uses a bomb.")]
public class SetBombImmuneNode : HCFlowNode
{
	public override string commandName => "SetBombImmune";

	public override string name => "SetBombImmune";

	[Input(name = "bombImmune", showAsDrawer = true)]
	public System.Boolean bombImmune;

}

[System.Serializable, NodeMenuItem("Hyperchain/SpawnModifiers/SetSpawnPositionAbsolute")]
[HCPortTooltip("position", "Entities spawned from the target entity spawn will be spawned at this position.")]
public class SetSpawnPositionAbsoluteNode : HCSpawnModifierNode
{
	public override string commandName => "SetSpawnPositionAbsolute";

	public override string name => "SetSpawnPositionAbsolute";

	[Input(name = "position", showAsDrawer = true)]
	public UnityEngine.Vector3 position;

}

[System.Serializable, NodeMenuItem("Hyperchain/SpawnRatio")]
[HCNodeDescriptionAttribute("Spawns a number of entities from the loaded spawn instance.")]
[HCPortTooltip("ratio", "This value is used along with the loaded spawn's count to calculate the actual number of entities spawned. If ratio is 1, then [count] entities will be spawned. If ratio is 0.5, 0.5 * [count] entities will be spawned.")]
public class SpawnRatioNode : HCFlowNode
{
	public override string commandName => "SpawnRatio";

	public override string name => "SpawnRatio";

	[Input(name = "ratio", showAsDrawer = true)]
	public System.Single ratio;

}

[System.Serializable, NodeMenuItem("Hyperchain/ClearBaseBinding")]
[HCNodeDescriptionAttribute("Clears the base binding from the given attribute on the active entity.")]
public class ClearBaseBindingNode : HCFlowNode
{
	public override string commandName => "ClearBaseBinding";

	public override string name => "ClearBaseBinding";

	[Input(name = "attribute", showAsDrawer = true)]
	public EntityFloatAttribute attribute;

}

[System.Serializable, NodeMenuItem("Hyperchain/SetBasePositionBinding")]
[HCNodeDescriptionAttribute("Binds the active entity's base position to the given value.")]
[HCPortTooltip("binding", "The binding to apply. This could be a constant value or a dynamic value that changes over time.")]
[HCPortTooltip("rotationMode", "If set to Relative, the output of the binding will be aligned with the active entity's movement direction.")]
public class SetBasePositionBindingNode : HCFlowNode
{
	public override string commandName => "SetBasePositionBinding";

	public override string name => "SetBasePositionBinding";

	[Input(name = "rotationMode", showAsDrawer = true)]
	public VecBindingRotationMode rotationMode;

	[Input(name = "binding", showAsDrawer = true)]
	public UnityEngine.Vector2 binding;

}

[System.Serializable, NodeMenuItem("Hyperchain/SpawnModifiers/SetFacingPlayer")]
[HCPortTooltip("facingPlayer", "If true, spawn pattern will be centered on player.")]
public class SetFacingPlayerNode : HCSpawnModifierNode
{
	public override string commandName => "SetFacingPlayer";

	public override string name => "SetFacingPlayer";

	[Input(name = "facingPlayer", showAsDrawer = true)]
	public System.Boolean facingPlayer = true;

}

[System.Serializable, NodeMenuItem("Hyperchain/ClearOverlayPositionBindings")]
[HCNodeDescriptionAttribute("Clears all overlay position bindings on the active entity.")]
public class ClearOverlayPositionBindingsNode : HCFlowNode
{
	public override string commandName => "ClearOverlayPositionBindings";

	public override string name => "ClearOverlayPositionBindings";

	[Input(name = "applyToBase", showAsDrawer = true)]
	public System.Boolean applyToBase = true;

}

[System.Serializable, NodeMenuItem("Hyperchain/SetCollideable")]
[HCNodeDescriptionAttribute("Enables or disables the active entity's collider.")]
public class SetCollideableNode : HCFlowNode
{
	public override string commandName => "SetCollideable";

	public override string name => "SetCollideable";

	[Input(name = "collideable", showAsDrawer = true)]
	public System.Boolean collideable;

}

[System.Serializable, NodeMenuItem("Hyperchain/PerformOnDeath")]
[HCNodeDescriptionAttribute("When the active entity is killed (see MakeKillable node), send it to the instruction sublist at the specified index instead of despawning.")]
public class PerformOnDeathNode : HCFlowNode
{
	public override string commandName => "PerformOnDeath";

	public override string name => "PerformOnDeath";

	[Input(name = "onDeathSublistIndex", showAsDrawer = true)]
	public System.Int32 onDeathSublistIndex = -1;

}

[System.Serializable, NodeMenuItem("Hyperchain/SpawnModifiers/SetStagger")]
[HCNodeDescriptionAttribute("Sets stagger variables of the target entity spawn.")]
[HCPortTooltip("staggerTime", "The base time delay between each shot.")]
[HCPortTooltip("staggerAccel", "The amount by which the stagger delay will increase each shot.")]
[HCPortTooltip("minTime", "The minimum lower bound for the stagger time (staggerAccel will not bring it below this amount).")]
[HCPortTooltip("maxTime", "The maximum upper bound for the stagger time (staggerAccel will not bring it above this amount).")]
public class SetStaggerNode : HCSpawnModifierNode
{
	public override string commandName => "SetStagger";

	public override string name => "SetStagger";

	[Input(name = "maxTime", showAsDrawer = true)]
	public System.Single maxTime = 1f;

	[Input(name = "minTime", showAsDrawer = true)]
	public System.Single minTime = 0f;

	[Input(name = "staggerAccel", showAsDrawer = true)]
	public System.Single staggerAccel = 0f;

	[Input(name = "staggerTime", showAsDrawer = true)]
	public System.Single staggerTime;

}

[System.Serializable, NodeMenuItem("Hyperchain/SetParentedToSpawner")]
[HCNodeDescriptionAttribute("Parents the active entity to the entity that spawns it. A child entity follows the position and rotation of its parent.")]
public class SetParentedToSpawnerNode : HCFlowNode
{
	public override string commandName => "SetParentedToSpawner";

	public override string name => "SetParentedToSpawner";

	[Input(name = "parented", showAsDrawer = true)]
	public System.Boolean parented;

}

[System.Serializable, NodeMenuItem("Hyperchain/LoadSpawn")]
[HCNodeDescriptionAttribute("Loads the defined entity spawn with the provided Id. For this to work, an entity spawn with the provided Id must already be defined with a CreateEntitySpawn node.")]
public class LoadSpawnNode : HCFlowNode
{
	public override string commandName => "LoadSpawn";

	public override string name => "LoadSpawn";

	[Input(name = "id", showAsDrawer = true)]
	public System.String id;

}

[System.Serializable, NodeMenuItem("Hyperchain/SetRotationMode")]
[HCNodeDescriptionAttribute("Sets the rotation mode of the active entity.")]
[HCPortTooltip("rotationMode", "The target rotation mode. \nFacingDirection: The active entity will rotate to match its FacingDirection attribute. \nMovementDirection: The active entity will rotate to face its MovementDirection. \nStaticRotation: The active entity will not rotate automatically; it will only change its rotation if the SetRotation node is used.\nActualMovement: The active entity will rotate to face the direction of its actual movement. This is calculated using the actual position of the entity over the last two frames.")]
public class SetRotationModeNode : HCFlowNode
{
	public override string commandName => "SetRotationMode";

	public override string name => "SetRotationMode";

	[Input(name = "rotationMode", showAsDrawer = true)]
	public EntityRotationMode rotationMode;

}

[System.Serializable, NodeMenuItem("Hyperchain/AddTag")]
[HCNodeDescriptionAttribute("Adds the given tag to the active entity.")]
public class AddTagNode : HCFlowNode
{
	public override string commandName => "AddTag";

	public override string name => "AddTag";

	[Input(name = "tag", showAsDrawer = true)]
	public System.String tag;

}

[System.Serializable, NodeMenuItem("Hyperchain/SetMaterialFloat")]
[HCNodeDescriptionAttribute("Sets the value of a float parameter on the active entity's SpriteRenderer's material.")]
public class SetMaterialFloatNode : HCFlowNode
{
	public override string commandName => "SetMaterialFloat";

	public override string name => "SetMaterialFloat";

	[Input(name = "floatValue", showAsDrawer = true)]
	public System.Single floatValue;

	[Input(name = "floatName", showAsDrawer = true)]
	public System.String floatName;

}

[System.Serializable, NodeMenuItem("Hyperchain/SetSpriteFlippedX")]
[HCNodeDescriptionAttribute("Sets the flipX bool on the active entity's SpriteRenderer.")]
public class SetSpriteFlippedXNode : HCFlowNode
{
	public override string commandName => "SetSpriteFlippedX";

	public override string name => "SetSpriteFlippedX";

	[Input(name = "flippedX", showAsDrawer = true)]
	public System.Boolean flippedX;

}

[System.Serializable, NodeMenuItem("Hyperchain/SpawnModifiers/SetMirrorMode")]
[HCNodeDescriptionAttribute("Sets the mirror mode of the target entity spawn.")]
[HCPortTooltip("mirrorMode", "None: Default. No copies are spawned.\nxAxis: The spawn is mirrored on the X axis (i.e. vertically mirrored).\nyAxis: The spawn is mirrored on the Y axis (i.e. horizontally mirrored).\nBothAxes: The spawn is mirrored on both axes.")]
public class SetMirrorModeNode : HCSpawnModifierNode
{
	public override string commandName => "SetMirrorMode";

	public override string name => "SetMirrorMode";

	[Input(name = "mirrorMode", showAsDrawer = true)]
	public MirrorMode mirrorMode;

}

[System.Serializable, NodeMenuItem("Hyperchain/PlaySound")]
[HCNodeDescriptionAttribute("Plays the sound with the given name.")]
public class PlaySoundNode : HCFlowNode
{
	public override string commandName => "PlaySound";

	public override string name => "PlaySound";

	[Input(name = "soundName", showAsDrawer = true)]
	public System.String soundName;

}

[System.Serializable, NodeMenuItem("Hyperchain/SpawnModifiers/SetLoopMode")]
[HCNodeDescriptionAttribute("Sets the LoopMode of the target entity spawn, which handles the way spawnIndex increments as entities are spawned.")]
[HCPortTooltip("loopMode", "Repeat: Default. Every time an entity is spawned, spawnIndex increases. Once it reaches the maximum, it loops back around to zero.\nReverse: Every time an entity is spawned, spawnIndex decreases. When it reaches zero, it loops back around to the maximum.\nPingPong: Starts in Repeat mode. Once spawnIndex reaches the maximum, switches to Reverse mode. Swaps back to Repeat mode once spawnIndex hits zero.")]
public class SetLoopModeNode : HCSpawnModifierNode
{
	public override string commandName => "SetLoopMode";

	public override string name => "SetLoopMode";

	[Input(name = "loopMode", showAsDrawer = true)]
	public SpawnLoopMode loopMode;

}

[System.Serializable, NodeMenuItem("Hyperchain/Continue")]
[HCNodeDescriptionAttribute("Continues to the next iteration of the innermost active loop.")]
public class ContinueNode : HCFlowTerminationNode
{
	public override string commandName => "Continue";

	public override string name => "Continue";

}

[System.Serializable, NodeMenuItem("Hyperchain/SetBoolVariable")]
[HCNodeDescriptionAttribute("Sets the value of the specified bool variable. If no variable exists yet with that name, one is created.")]
public class SetBoolVariableNode : HCFlowNode
{
	public override string commandName => "SetBoolVariable";

	public override string name => "SetBoolVariable";

	[Input(name = "value", showAsDrawer = true)]
	public System.Boolean value;

	[Input(name = "variableName", showAsDrawer = true)]
	public System.String variableName;

}

[System.Serializable, NodeMenuItem("Hyperchain/Despawn")]
[HCNodeDescriptionAttribute("Despawns this entity.")]
public class DespawnNode : HCFlowTerminationNode
{
	public override string commandName => "Despawn";

	public override string name => "Despawn";

}

[System.Serializable, NodeMenuItem("Hyperchain/OffsetPosition")]
[HCNodeDescriptionAttribute("Offsets the position of the active entity by the given value.")]
public class OffsetPositionNode : HCFlowNode
{
	public override string commandName => "OffsetPosition";

	public override string name => "OffsetPosition";

	[Input(name = "offset", showAsDrawer = true)]
	public UnityEngine.Vector2 offset;

}

[System.Serializable, NodeMenuItem("Hyperchain/SetPositionVector")]
[HCNodeDescriptionAttribute("Same as SetPosition, but takes a Vector2 instead of the individual x and y components.")]
public class SetPositionVectorNode : HCFlowNode
{
	public override string commandName => "SetPositionVector";

	public override string name => "SetPositionVector";

	[Input(name = "pos", showAsDrawer = true)]
	public UnityEngine.Vector2 pos;

}

[System.Serializable, NodeMenuItem("Hyperchain/SetVisible")]
[HCNodeDescriptionAttribute("This node sets the visibility of this entity's SpriteRenderer.")]
[HCPortTooltip("visible", "Visibility of the SpriteRenderer.")]
public class SetVisibleNode : HCFlowNode
{
	public override string commandName => "SetVisible";

	public override string name => "SetVisible";

	[Input(name = "visible", showAsDrawer = true)]
	public System.Boolean visible = true;

}

[System.Serializable, NodeMenuItem("Hyperchain/Parallel")]
[HCNodeDescriptionAttribute("This node creates a new parallel flow branch for this entity. The parallel branch is executed CONCURRENTLY with the root flow (like a coroutine). There is no limit to the number of parallel branches that a single entity can run at once.")]
[HCPortTooltip("branchId", "The unique Id that will be assigned to the new branch. This can be used with StopParallel to stop a specific parallel flow branch. If you don't need to use StopParallel, then you can leave this blank.")]
public class ParallelNode : HCFlowSplitNode
{
	public override string commandName => "Parallel";

	public override string name => "Parallel";

	[Input(name = "branchId", showAsDrawer = true)]
	public System.String branchId;

}

[System.Serializable, NodeMenuItem("Hyperchain/DoParticles")]
[HCNodeDescriptionAttribute("Spawns a particle effect at the location of the active entity entity.")]
public class DoParticlesNode : HCFlowNode
{
	public override string commandName => "DoParticles";

	public override string name => "DoParticles";

	[Input(name = "particleType", showAsDrawer = true)]
	public ParticleType particleType;

}

[System.Serializable, NodeMenuItem("Hyperchain/TweenSpeed")]
[HCNodeDescriptionAttribute("Tweens the active entity's speed from its current value to the given target value over the specified amount of time.")]
[HCPortTooltip("targetValue", "The value to tween the target attribute to.")]
[HCPortTooltip("time", "The amount of time (seconds) over which the tween will be performed.")]
[HCPortTooltip("relative", "If true, targetValue will be treated as an offset instead of an absolute target. For example, tweening to a target value of 2 will instead tween the attribute to whatever its initial value was + 2.")]
[HCPortTooltip("awaitCompletion", "If true, the active entity will wait until the tween is complete to move onto the next instruction. If false, it will move onto the next instruction immediately.")]
[HCPortTooltip("easeType", "The easing to be applied to the tween.")]
public class TweenSpeedNode : HCFlowNode
{
	public override string commandName => "TweenSpeed";

	public override string name => "TweenSpeed";

	[Input(name = "easeType", showAsDrawer = true)]
	public LeanTweenType easeType = LeanTweenType.easeInOutQuad;

	[Input(name = "awaitCompletion", showAsDrawer = true)]
	public System.Boolean awaitCompletion = true;

	[Input(name = "relative", showAsDrawer = true)]
	public System.Boolean relative;

	[Input(name = "time", showAsDrawer = true)]
	public System.Single time;

	[Input(name = "targetValue", showAsDrawer = true)]
	public System.Single targetValue;

}

[System.Serializable, NodeMenuItem("Hyperchain/SpawnModifiers/SetMirrorSource")]
[HCNodeDescriptionAttribute("Sets the mirror source of the target entity spawn.")]
[HCPortTooltip("mirrorSource", "World: The global down vector is used as the base mirror axis.\nFacingDirection: The spawner's facing direction is used as the base mirror axis.")]
public class SetMirrorSourceNode : HCSpawnModifierNode
{
	public override string commandName => "SetMirrorSource";

	public override string name => "SetMirrorSource";

	[Input(name = "mirrorSource", showAsDrawer = true)]
	public MirrorSource mirrorSource;

}

[System.Serializable, NodeMenuItem("Hyperchain/ClearOverlayBindings")]
[HCNodeDescriptionAttribute("Clears all overlay bindings from the specified attribute on the active entity.")]
public class ClearOverlayBindingsNode : HCFlowNode
{
	public override string commandName => "ClearOverlayBindings";

	public override string name => "ClearOverlayBindings";

	[Input(name = "attribute", showAsDrawer = true)]
	public EntityFloatAttribute attribute;

}

[System.Serializable, NodeMenuItem("Hyperchain/DropOnDeath")]
[HCNodeDescriptionAttribute("Makes the active entity spawn the given number of the specified object on death (see MakeKillable node).")]
[HCPortTooltip("poolName", "The pool from which the object will be spawned (see the Spawner object).")]
public class DropOnDeathNode : HCFlowNode
{
	public override string commandName => "DropOnDeath";

	public override string name => "DropOnDeath";

	[Input(name = "count", showAsDrawer = true)]
	public System.Int32 count;

	[Input(name = "poolName", showAsDrawer = true)]
	public System.String poolName;

}

[System.Serializable, NodeMenuItem("Hyperchain/Fade")]
[HCNodeDescriptionAttribute("Fades the active entity's sprite in or out over the given time.")]
public class FadeNode : HCFlowNode
{
	public override string commandName => "Fade";

	public override string name => "Fade";

	[Input(name = "easeType", showAsDrawer = true)]
	public LeanTweenType easeType = LeanTweenType.easeInSine;

	[Input(name = "time", showAsDrawer = true)]
	public System.Single time;

	[Input(name = "fadeIn", showAsDrawer = true)]
	public System.Boolean fadeIn;

}

[System.Serializable, NodeMenuItem("Hyperchain/SetDamage")]
[HCNodeDescriptionAttribute("Sets the damage that the active entity deals on contact with an enemy (only relevant if a SetIsPlayerProjectile node was used previously).")]
public class SetDamageNode : HCFlowNode
{
	public override string commandName => "SetDamage";

	public override string name => "SetDamage";

	[Input(name = "value", showAsDrawer = true)]
	public System.Single value;

}

[System.Serializable, NodeMenuItem("Hyperchain/Wait")]
[HCNodeDescriptionAttribute("Pauses for the given amount of time before moving on to the next instruction.")]
[HCPortTooltip("time", "The number of seconds to pause for.")]
public class WaitNode : HCFlowNode
{
	public override string commandName => "Wait";

	public override string name => "Wait";

	[Input(name = "time", showAsDrawer = true)]
	public System.Single time;

}

[System.Serializable, NodeMenuItem("Hyperchain/AddOverlayPositionBinding")]
[HCNodeDescriptionAttribute("Overlays the given binding over the active entity's base position.")]
[HCPortTooltip("binding", "The binding to apply. This could be a constant value or a dynamic value that changes over time.")]
[HCPortTooltip("rotationMode", "If set to Relative, the output of the binding will be aligned with the active entity's movement direction.")]
public class AddOverlayPositionBindingNode : HCFlowNode
{
	public override string commandName => "AddOverlayPositionBinding";

	public override string name => "AddOverlayPositionBinding";

	[Input(name = "combineType", showAsDrawer = true)]
	public BindingCombine combineType;

	[Input(name = "rotationMode", showAsDrawer = true)]
	public VecBindingRotationMode rotationMode;

	[Input(name = "binding", showAsDrawer = true)]
	public UnityEngine.Vector2 binding;

}

[System.Serializable, NodeMenuItem("Hyperchain/SetMovementDirection")]
[HCNodeDescriptionAttribute("Sets the movement direction of the active entity to the given value.")]
public class SetMovementDirectionNode : HCFlowNode
{
	public override string commandName => "SetMovementDirection";

	public override string name => "SetMovementDirection";

	[Input(name = "value", showAsDrawer = true)]
	public System.Single value;

}

[System.Serializable, NodeMenuItem("Hyperchain/GotoList")]
[HCNodeDescriptionAttribute("Forces the active entity's instruction traversal to go the first instruction in the instruction sublist at the specified index of the master instruction list.")]
public class GotoListNode : HCFlowNode
{
	public override string commandName => "GotoList";

	public override string name => "GotoList";

	[Input(name = "index", showAsDrawer = true)]
	public System.Int32 index;

}

[System.Serializable, NodeMenuItem("Hyperchain/SpawnModifiers/SetRadialSymmetry")]
[HCNodeDescriptionAttribute("Sets radial symmetry variables on the target entity spawn.")]
[HCPortTooltip("copies", "The number of radial symmetry axes, i.e. the number of copies that will be made, evenly distributed across the provided radius.")]
[HCPortTooltip("radius", "Copies will be distributed evenly along this radius.")]
public class SetRadialSymmetryNode : HCSpawnModifierNode
{
	public override string commandName => "SetRadialSymmetry";

	public override string name => "SetRadialSymmetry";

	[Input(name = "radius", showAsDrawer = true)]
	public System.Single radius = 360f;

	[Input(name = "copies", showAsDrawer = true)]
	public System.Int32 copies = 1;

}

[System.Serializable, NodeMenuItem("Hyperchain/IncrementSpawnRadialOffset")]
public class IncrementSpawnRadialOffsetNode : HCFlowNode
{
	public override string commandName => "IncrementSpawnRadialOffset";

	public override string name => "IncrementSpawnRadialOffset";

	[Input(name = "offset", showAsDrawer = true)]
	public System.Single offset;

}

[System.Serializable, NodeMenuItem("Hyperchain/AwaitCondition")]
[HCNodeDescriptionAttribute("This node waits until the given condition is true before proceeding.")]
[HCPortTooltip("checkInterval", "The interval (in seconds) on which the condition will be checked. A lower number will be more responsive, but harder on the processor.")]
public class AwaitConditionNode : HCFlowNode
{
	public override string commandName => "AwaitCondition";

	public override string name => "AwaitCondition";

	[Input(name = "checkInterval", showAsDrawer = true)]
	public System.Single checkInterval = 0.1f;

	[Input(name = "condition", showAsDrawer = true)]
	public System.Boolean condition;

}

[System.Serializable, NodeMenuItem("Hyperchain/DriftTo")]
[HCNodeDescriptionAttribute("Tweens the active entity's position to the specified target position over the specified amount of time.")]
public class DriftToNode : HCFlowNode
{
	public override string commandName => "DriftTo";

	public override string name => "DriftTo";

	[Input(name = "easeType", showAsDrawer = true)]
	public LeanTweenType easeType = LeanTweenType.easeInOutQuad;

	[Input(name = "time", showAsDrawer = true)]
	public System.Single time;

	[Input(name = "targetPos", showAsDrawer = true)]
	public UnityEngine.Vector2 targetPos;

}

[System.Serializable, NodeMenuItem("Hyperchain/GrowIn")]
[HCNodeDescriptionAttribute("Tweens the active entity's size from 0 to the specified size over the specified time.")]
public class GrowInNode : HCFlowNode
{
	public override string commandName => "GrowIn";

	public override string name => "GrowIn";

	[Input(name = "time", showAsDrawer = true)]
	public System.Single time;

	[Input(name = "size", showAsDrawer = true)]
	public System.Single size;

}

[System.Serializable, NodeMenuItem("Hyperchain/EmitSignal")]
[HCNodeDescriptionAttribute("Emits a signal with the given name.")]
[HCPortTooltip("emissionMode", "Determines how the signal propagates to other nodes.\nAll: The signal will be emitted to all bullet instances spawned by this graph. \nParents: The signal will be propagated recursively upwards through the entity that spawned this entity (if it still exists).\nChildren: The signal will be will recursively propagated downwards through the entities spawned by this entity.")]
public class EmitSignalNode : HCFlowNode
{
	public override string commandName => "EmitSignal";

	public override string name => "EmitSignal";

	[Input(name = "signalData", showAsDrawer = true)]
	public System.Object signalData;

	[Input(name = "signalName", showAsDrawer = true)]
	public System.String signalName;

	[Input(name = "emissionMode", showAsDrawer = true)]
	public HCCommandHost.SignalEmissionMode emissionMode;

}

[System.Serializable, NodeMenuItem("Hyperchain/SetSpriteFlippedY")]
[HCNodeDescriptionAttribute("Sets the flipY bool on the active entity's SpriteRenderer.")]
public class SetSpriteFlippedYNode : HCFlowNode
{
	public override string commandName => "SetSpriteFlippedY";

	public override string name => "SetSpriteFlippedY";

	[Input(name = "flippedY", showAsDrawer = true)]
	public System.Boolean flippedY;

}

[System.Serializable, NodeMenuItem("Hyperchain/ClearBasePositionBinding")]
[HCNodeDescriptionAttribute("Clears the base position binding on the active entity.")]
public class ClearBasePositionBindingNode : HCFlowNode
{
	public override string commandName => "ClearBasePositionBinding";

	public override string name => "ClearBasePositionBinding";

}

[System.Serializable, NodeMenuItem("Hyperchain/SetPortraitInfo")]
[HCNodeDescriptionAttribute("Sets the name, description and sprite of a dialogue portrait.")]
public class SetPortraitInfoNode : HCFlowNode
{
	public override string commandName => "SetPortraitInfo";

	public override string name => "SetPortraitInfo";

	[Input(name = "spriteName", showAsDrawer = true)]
	public System.String spriteName;

	[Input(name = "charDescription", showAsDrawer = true)]
	public System.String charDescription;

	[Input(name = "charName", showAsDrawer = true)]
	public System.String charName;

	[Input(name = "left", showAsDrawer = true)]
	public System.Boolean left;

}

[System.Serializable, NodeMenuItem("Hyperchain/SetStringVariable")]
[HCNodeDescriptionAttribute("Sets the value of the specified string variable. If no variable exists yet with that name, one is created.")]
public class SetStringVariableNode : HCFlowNode
{
	public override string commandName => "SetStringVariable";

	public override string name => "SetStringVariable";

	[Input(name = "value", showAsDrawer = true)]
	public System.String value;

	[Input(name = "variableName", showAsDrawer = true)]
	public System.String variableName;

}

[System.Serializable, NodeMenuItem("Hyperchain/SpawnModifiers/SetPlayerSafeguard")]
[HCPortTooltip("playerSafeguard", "If true, entities spawned from the target entity spawn will not register collisions with the player.")]
public class SetPlayerSafeguardNode : HCSpawnModifierNode
{
	public override string commandName => "SetPlayerSafeguard";

	public override string name => "SetPlayerSafeguard";

	[Input(name = "playerSafeguard", showAsDrawer = true)]
	public System.Boolean playerSafeguard;

}

[System.Serializable, NodeMenuItem("Hyperchain/Die")]
[HCNodeDescriptionAttribute("Instantly kills the active entity (see the MakeKillable node).")]
public class DieNode : HCFlowNode
{
	public override string commandName => "Die";

	public override string name => "Die";

	[Input(name = "dropPickups", showAsDrawer = true)]
	public System.Boolean dropPickups = true;

}

[System.Serializable, NodeMenuItem("Hyperchain/SetSprite")]
[HCNodeDescriptionAttribute("Sets the active entity's sprite. This will be applied directly to the entity's attached SpriteRenderer.")]
public class SetSpriteNode : HCFlowNode
{
	public override string commandName => "SetSprite";

	public override string name => "SetSprite";

	[Input(name = "spriteName", showAsDrawer = true)]
	public System.String spriteName;

}

[System.Serializable, NodeMenuItem("Hyperchain/SetAnim")]
[HCNodeDescriptionAttribute("Searches the resources folder for a MicroAnim with the given name.")]
[HCPortTooltip("playOnEnd", "If this is not empty, the MicroAnim with this name will automatically be played after the animation specified by animName is complete.")]
public class SetAnimNode : HCFlowNode
{
	public override string commandName => "SetAnim";

	public override string name => "SetAnim";

	[Input(name = "playOnEnd", showAsDrawer = true)]
	public System.String playOnEnd;

	[Input(name = "animName", showAsDrawer = true)]
	public System.String animName;

}

[System.Serializable, NodeMenuItem("Hyperchain/SetDestroyOnScreenExit")]
[HCNodeDescriptionAttribute("Sets the active entity's DestroyOnScreenExit property.")]
[HCPortTooltip("destroyOnScreenExit", "If true, the active entity will automatically be despawned upon exiting the boundaries of the play area.")]
public class SetDestroyOnScreenExitNode : HCFlowNode
{
	public override string commandName => "SetDestroyOnScreenExit";

	public override string name => "SetDestroyOnScreenExit";

	[Input(name = "destroyOnScreenExit", showAsDrawer = true)]
	public System.Boolean destroyOnScreenExit;

}

[System.Serializable, NodeMenuItem("Hyperchain/MakeKillable")]
[HCNodeDescriptionAttribute("Turns the active entity into a killable entity by giving them an EnemyHealth component. It will take damage when colliding with other entity instances tagged with the PlayerProjectile tag.")]
[HCPortTooltip("maxHealth", "The health that the enemy will start off with. Once it reaches zero health, it dies.")]
public class MakeKillableNode : HCFlowNode
{
	public override string commandName => "MakeKillable";

	public override string name => "MakeKillable";

	[Input(name = "maxHealth", showAsDrawer = true)]
	public System.Single maxHealth;

}

[System.Serializable, NodeMenuItem("Hyperchain/FaceAwayFromSpawner")]
[HCNodeDescriptionAttribute("Sets the active entity's movement direction to face away from the entity that spawned it.")]
public class FaceAwayFromSpawnerNode : HCFlowNode
{
	public override string commandName => "FaceAwayFromSpawner";

	public override string name => "FaceAwayFromSpawner";

	[Input(name = "offset", showAsDrawer = true)]
	public System.Single offset;

}

[System.Serializable, NodeMenuItem("Hyperchain/SetX")]
[HCNodeDescriptionAttribute("Sets the X axis position of the active entity.")]
public class SetXNode : HCFlowNode
{
	public override string commandName => "SetX";

	public override string name => "SetX";

	[Input(name = "x", showAsDrawer = true)]
	public System.Single x;

}

[System.Serializable, NodeMenuItem("Hyperchain/FaceTowardsLocation")]
[HCNodeDescriptionAttribute("Sets the active entity's movement direction to face towards the specified location.")]
public class FaceTowardsLocationNode : HCFlowNode
{
	public override string commandName => "FaceTowardsLocation";

	public override string name => "FaceTowardsLocation";

	[Input(name = "location", showAsDrawer = true)]
	public UnityEngine.Vector2 location;

}

[System.Serializable, NodeMenuItem("Hyperchain/SpawnCount")]
[HCNodeDescriptionAttribute("Spawns a number of entities from the loaded spawn instance.")]
[HCPortTooltip("count", "The number of entities to spawn.")]
public class SpawnCountNode : HCFlowNode
{
	public override string commandName => "SpawnCount";

	public override string name => "SpawnCount";

	[Input(name = "count", showAsDrawer = true)]
	public System.Int32 count = 1;

}

[System.Serializable, NodeMenuItem("Hyperchain/RemoveKillable")]
[HCNodeDescriptionAttribute("If a MakeKillable node was previously executed by the active entity, this node will turn it back into a regular non-killable entity.")]
public class RemoveKillableNode : HCFlowNode
{
	public override string commandName => "RemoveKillable";

	public override string name => "RemoveKillable";

}

[System.Serializable, NodeMenuItem("Hyperchain/GotoStackByID")]
[HCNodeDescriptionAttribute("Forces the active entity's instruction traversal to go the first instruction in the instruction sublist with the specified ID.")]
public class GotoStackByIDNode : HCFlowNode
{
	public override string commandName => "GotoStackByID";

	public override string name => "GotoStackByID";

	[Input(name = "id", showAsDrawer = true)]
	public System.String id;

}

[System.Serializable, NodeMenuItem("Hyperchain/ResetSpawn")]
[HCNodeDescriptionAttribute("Resets the next spawn index to 0 on the currently loaded spawn.")]
public class ResetSpawnNode : HCFlowNode
{
	public override string commandName => "ResetSpawn";

	public override string name => "ResetSpawn";

}

[System.Serializable, NodeMenuItem("Hyperchain/WaitRandom")]
[HCNodeDescriptionAttribute("Waits a random amount of time between the two specified values before continuing to the next instruction.")]
[HCPortTooltip("min", "Minimum amount of time to wait (seconds).")]
[HCPortTooltip("max", "Maximum amount of time to wait (seconds).")]
public class WaitRandomNode : HCFlowNode
{
	public override string commandName => "WaitRandom";

	public override string name => "WaitRandom";

	[Input(name = "max", showAsDrawer = true)]
	public System.Single max;

	[Input(name = "min", showAsDrawer = true)]
	public System.Single min;

}

[System.Serializable, NodeMenuItem("Hyperchain/SetRotation")]
[HCNodeDescriptionAttribute("Sets the rotation of the active entity. Should only be used with an entity whose rotation mode is set to StaticRotation (see the SetRotationMode node).")]
[HCPortTooltip("rotation", "The target rotation (degrees).")]
[HCPortTooltip("space", "Indicates whether the given rotation should be interpreted in local or world space.")]
public class SetRotationNode : HCFlowNode
{
	public override string commandName => "SetRotation";

	public override string name => "SetRotation";

	[Input(name = "space", showAsDrawer = true)]
	public UnityEngine.Space space;

	[Input(name = "rotation", showAsDrawer = true)]
	public System.Single rotation;

}

