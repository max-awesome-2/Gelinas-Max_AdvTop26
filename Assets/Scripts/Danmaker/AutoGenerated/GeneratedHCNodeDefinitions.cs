using GraphProcessor;

// This file is auto-generated using the Danmaker -> Regenerate Hyperchain Node Classes menu item.
// It contains a single generated node class definition for each function in the project tagged with
// the [HcConstruction] attribute. See HCNodeClassGeneration.cs for more info.

[System.Serializable, NodeMenuItem("Hyperchain/SpawnModifiers/SetPlayerSafeguard")]
public class SetPlayerSafeguardNode : HCSpawnModifierNode
{
	public override string commandName => "SetPlayerSafeguard";

	public override string name => "SetPlayerSafeguard";

	[Input(name = "value", showAsDrawer = true)]
	public System.Boolean value;

}

[System.Serializable, NodeMenuItem("Hyperchain/ClearOverlayPositionBindings")]
public class ClearOverlayPositionBindingsNode : HCFlowNode
{
	public override string commandName => "ClearOverlayPositionBindings";

	public override string name => "ClearOverlayPositionBindings";

	[Input(name = "applyToBase", showAsDrawer = true)]
	public System.Boolean applyToBase = true;

}

[System.Serializable, NodeMenuItem("Hyperchain/GotoMarker")]
public class GotoMarkerNode : HCFlowNode
{
	public override string commandName => "GotoMarker";

	public override string name => "GotoMarker";

	[Input(name = "markerName", showAsDrawer = true)]
	public System.String markerName;

}

[System.Serializable, NodeMenuItem("Hyperchain/SpawnModifiers/SetRadialSymmetry")]
public class SetRadialSymmetryNode : HCSpawnModifierNode
{
	public override string commandName => "SetRadialSymmetry";

	public override string name => "SetRadialSymmetry";

	[Input(name = "radius", showAsDrawer = true)]
	public System.Single radius = 360f;

	[Input(name = "copies", showAsDrawer = true)]
	public System.Int32 copies = 1;

}

[System.Serializable, NodeMenuItem("Hyperchain/SetStringVariable")]
public class SetStringVariableNode : HCFlowNode
{
	public override string commandName => "SetStringVariable";

	public override string name => "SetStringVariable";

	[Input(name = "value", showAsDrawer = true)]
	public System.String value;

	[Input(name = "variableName", showAsDrawer = true)]
	public System.String variableName;

}

[System.Serializable, NodeMenuItem("Hyperchain/SetAnim")]
public class SetAnimNode : HCFlowNode
{
	public override string commandName => "SetAnim";

	public override string name => "SetAnim";

	[Input(name = "goToAnim", showAsDrawer = true)]
	public System.String goToAnim = "";

	[Input(name = "animName", showAsDrawer = true)]
	public System.String animName;

}

[System.Serializable, NodeMenuItem("Hyperchain/LoadSpawn")]
[HCNodeDescriptionAttribute("Loads a defined Entity Spawn from the provided Id.")]
public class LoadSpawnNode : HCFlowNode
{
	public override string commandName => "LoadSpawn";

	public override string name => "LoadSpawn";

	[Input(name = "id", showAsDrawer = true)]
	public System.String id;

}

[System.Serializable, NodeMenuItem("Hyperchain/SetMovementDirection")]
public class SetMovementDirectionNode : HCFlowNode
{
	public override string commandName => "SetMovementDirection";

	public override string name => "SetMovementDirection";

	[Input(name = "value", showAsDrawer = true)]
	public System.Single value;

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

[System.Serializable, NodeMenuItem("Hyperchain/DoParticles")]
public class DoParticlesNode : HCFlowNode
{
	public override string commandName => "DoParticles";

	public override string name => "DoParticles";

	[Input(name = "particleType", showAsDrawer = true)]
	public ParticleType particleType;

}

[System.Serializable, NodeMenuItem("Hyperchain/SetBoolVariable")]
public class SetBoolVariableNode : HCFlowNode
{
	public override string commandName => "SetBoolVariable";

	public override string name => "SetBoolVariable";

	[Input(name = "value", showAsDrawer = true)]
	public System.Boolean value;

	[Input(name = "variableName", showAsDrawer = true)]
	public System.String variableName;

}

[System.Serializable, NodeMenuItem("Hyperchain/SetIsPlayerProjectile")]
public class SetIsPlayerProjectileNode : HCFlowNode
{
	public override string commandName => "SetIsPlayerProjectile";

	public override string name => "SetIsPlayerProjectile";

	[Input(name = "value", showAsDrawer = true)]
	public System.Boolean value;

}

[System.Serializable, NodeMenuItem("Hyperchain/RandomizeFloatIndividual")]
public class RandomizeFloatIndividualNode : HCFlowNode
{
	public override string commandName => "RandomizeFloatIndividual";

	public override string name => "RandomizeFloatIndividual";

	[Input(name = "max", showAsDrawer = true)]
	public System.Single max;

	[Input(name = "min", showAsDrawer = true)]
	public System.Single min;

	[Input(name = "attr", showAsDrawer = true)]
	public EntityFloatAttribute attr;

}

[System.Serializable, NodeMenuItem("Hyperchain/WaitForHealthBarDelay")]
public class WaitForHealthBarDelayNode : HCFlowNode
{
	public override string commandName => "WaitForHealthBarDelay";

	public override string name => "WaitForHealthBarDelay";

}

[System.Serializable, NodeMenuItem("Hyperchain/SpawnModifiers/SetMirrorSpawnMode")]
public class SetMirrorSpawnModeNode : HCSpawnModifierNode
{
	public override string commandName => "SetMirrorSpawnMode";

	public override string name => "SetMirrorSpawnMode";

	[Input(name = "mode", showAsDrawer = true)]
	public MirrorSpawnMode mode;

}

[System.Serializable, NodeMenuItem("Hyperchain/PickByTag")]
public class PickByTagNode : HCFlowNode
{
	public override string commandName => "PickByTag";

	public override string name => "PickByTag";

	[Input(name = "newStackIndex", showAsDrawer = true)]
	public System.Int32 newStackIndex = -1;

	[Input(name = "newStackID", showAsDrawer = true)]
	public System.String newStackID = "";

	[Input(name = "tag", showAsDrawer = true)]
	public System.String tag;

}

[System.Serializable, NodeMenuItem("Hyperchain/SetCollideable")]
public class SetCollideableNode : HCFlowNode
{
	public override string commandName => "SetCollideable";

	public override string name => "SetCollideable";

	[Input(name = "colliderOn", showAsDrawer = true)]
	public System.Boolean colliderOn;

}

[System.Serializable, NodeMenuItem("Hyperchain/SetFacingDirection")]
public class SetFacingDirectionNode : HCFlowNode
{
	public override string commandName => "SetFacingDirection";

	public override string name => "SetFacingDirection";

	[Input(name = "value", showAsDrawer = true)]
	public System.Single value;

}

[System.Serializable, NodeMenuItem("Hyperchain/SetRotation")]
public class SetRotationNode : HCFlowNode
{
	public override string commandName => "SetRotation";

	public override string name => "SetRotation";

	[Input(name = "space", showAsDrawer = true)]
	public UnityEngine.Space space;

	[Input(name = "value", showAsDrawer = true)]
	public System.Single value;

}

[System.Serializable, NodeMenuItem("Hyperchain/SetBombImmune")]
public class SetBombImmuneNode : HCFlowNode
{
	public override string commandName => "SetBombImmune";

	public override string name => "SetBombImmune";

	[Input(name = "bombImmune", showAsDrawer = true)]
	public System.Boolean bombImmune;

}

[System.Serializable, NodeMenuItem("Hyperchain/Wait")]
[HCNodeDescriptionAttribute("Pauses execution for the given amount of time.")]
[HCPortTooltip("time", "The number of seconds to pause for.")]
public class WaitNode : HCFlowNode
{
	public override string commandName => "Wait";

	public override string name => "Wait";

	[Input(name = "time", showAsDrawer = true)]
	public System.Single time;

}

[System.Serializable, NodeMenuItem("Hyperchain/SetSortingOrder")]
public class SetSortingOrderNode : HCFlowNode
{
	public override string commandName => "SetSortingOrder";

	public override string name => "SetSortingOrder";

	[Input(name = "sortingOrder", showAsDrawer = true)]
	public System.Int32 sortingOrder;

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

[System.Serializable, NodeMenuItem("Hyperchain/Die")]
public class DieNode : HCFlowNode
{
	public override string commandName => "Die";

	public override string name => "Die";

	[Input(name = "dropPickups", showAsDrawer = true)]
	public System.Boolean dropPickups = true;

}

[System.Serializable, NodeMenuItem("Hyperchain/SetFloatVariable")]
public class SetFloatVariableNode : HCFlowNode
{
	public override string commandName => "SetFloatVariable";

	public override string name => "SetFloatVariable";

	[Input(name = "value", showAsDrawer = true)]
	public System.Single value;

	[Input(name = "variableName", showAsDrawer = true)]
	public System.String variableName;

}

[System.Serializable, NodeMenuItem("Hyperchain/SetPortraitInfo")]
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

[System.Serializable, NodeMenuItem("Hyperchain/SetColor")]
public class SetColorNode : HCFlowNode
{
	public override string commandName => "SetColor";

	public override string name => "SetColor";

	[Input(name = "c", showAsDrawer = true)]
	public UnityEngine.Color c;

}

[System.Serializable, NodeMenuItem("Hyperchain/AddOverlayPositionBinding")]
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

[System.Serializable, NodeMenuItem("Hyperchain/SetMaterialFloat")]
public class SetMaterialFloatNode : HCFlowNode
{
	public override string commandName => "SetMaterialFloat";

	public override string name => "SetMaterialFloat";

	[Input(name = "floatValue", showAsDrawer = true)]
	public System.Single floatValue;

	[Input(name = "floatName", showAsDrawer = true)]
	public System.String floatName;

}

[System.Serializable, NodeMenuItem("Hyperchain/EndDialogue")]
public class EndDialogueNode : HCFlowNode
{
	public override string commandName => "EndDialogue";

	public override string name => "EndDialogue";

}

[System.Serializable, NodeMenuItem("Hyperchain/SetSpriteFlippedY")]
public class SetSpriteFlippedYNode : HCFlowNode
{
	public override string commandName => "SetSpriteFlippedY";

	public override string name => "SetSpriteFlippedY";

	[Input(name = "flippedY", showAsDrawer = true)]
	public System.Boolean flippedY;

}

[System.Serializable, NodeMenuItem("Hyperchain/FaceTowardsPlayer")]
public class FaceTowardsPlayerNode : HCFlowNode
{
	public override string commandName => "FaceTowardsPlayer";

	public override string name => "FaceTowardsPlayer";

}

[System.Serializable, NodeMenuItem("Hyperchain/SpawnRatio")]
public class SpawnRatioNode : HCFlowNode
{
	public override string commandName => "SpawnRatio";

	public override string name => "SpawnRatio";

	[Input(name = "ratio", showAsDrawer = true)]
	public System.Single ratio;

}

[System.Serializable, NodeMenuItem("Hyperchain/PlaySound")]
public class PlaySoundNode : HCFlowNode
{
	public override string commandName => "PlaySound";

	public override string name => "PlaySound";

	[Input(name = "soundName", showAsDrawer = true)]
	public System.String soundName;

}

[System.Serializable, NodeMenuItem("Hyperchain/Continue")]
[HCNodeDescriptionAttribute("Continues to the next iteration of the innermost active loop.")]
public class ContinueNode : HCFlowTerminationNode
{
	public override string commandName => "Continue";

	public override string name => "Continue";

}

[System.Serializable, NodeMenuItem("Hyperchain/DriftTo")]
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

[System.Serializable, NodeMenuItem("Hyperchain/ClearBasePositionBinding")]
public class ClearBasePositionBindingNode : HCFlowNode
{
	public override string commandName => "ClearBasePositionBinding";

	public override string name => "ClearBasePositionBinding";

}

[System.Serializable, NodeMenuItem("Hyperchain/TweenFloatRelative")]
public class TweenFloatRelativeNode : HCFlowNode
{
	public override string commandName => "TweenFloatRelative";

	public override string name => "TweenFloatRelative";

	[Input(name = "easeType", showAsDrawer = true)]
	public LeanTweenType easeType = LeanTweenType.notUsed;

	[Input(name = "time", showAsDrawer = true)]
	public System.Single time;

	[Input(name = "offset", showAsDrawer = true)]
	public System.Single offset;

	[Input(name = "attr", showAsDrawer = true)]
	public EntityFloatAttribute attr;

}

[System.Serializable, NodeMenuItem("Hyperchain/PerformOnDeath")]
public class PerformOnDeathNode : HCFlowNode
{
	public override string commandName => "PerformOnDeath";

	public override string name => "PerformOnDeath";

	[Input(name = "onDeathStack", showAsDrawer = true)]
	public System.Int32 onDeathStack = -1;

}

[System.Serializable, NodeMenuItem("Hyperchain/SpawnCount")]
public class SpawnCountNode : HCFlowNode
{
	public override string commandName => "SpawnCount";

	public override string name => "SpawnCount";

	[Input(name = "count", showAsDrawer = true)]
	public System.Int32 count = 1;

}

[System.Serializable, NodeMenuItem("Hyperchain/SpawnModifiers/SetSpawnPositionAbsolute")]
public class SetSpawnPositionAbsoluteNode : HCSpawnModifierNode
{
	public override string commandName => "SetSpawnPositionAbsolute";

	public override string name => "SetSpawnPositionAbsolute";

	[Input(name = "pos", showAsDrawer = true)]
	public UnityEngine.Vector3 pos;

}

[System.Serializable, NodeMenuItem("Hyperchain/TweenFloatAbsolute")]
public class TweenFloatAbsoluteNode : HCFlowNode
{
	public override string commandName => "TweenFloatAbsolute";

	public override string name => "TweenFloatAbsolute";

	[Input(name = "easeType", showAsDrawer = true)]
	public LeanTweenType easeType = LeanTweenType.notUsed;

	[Input(name = "time", showAsDrawer = true)]
	public System.Single time;

	[Input(name = "targetValue", showAsDrawer = true)]
	public System.Single targetValue;

	[Input(name = "attr", showAsDrawer = true)]
	public EntityFloatAttribute attr;

}

[System.Serializable, NodeMenuItem("Hyperchain/SetSpriteFlippedX")]
public class SetSpriteFlippedXNode : HCFlowNode
{
	public override string commandName => "SetSpriteFlippedX";

	public override string name => "SetSpriteFlippedX";

	[Input(name = "flippedX", showAsDrawer = true)]
	public System.Boolean flippedX;

}

[System.Serializable, NodeMenuItem("Hyperchain/SetRotationMode")]
public class SetRotationModeNode : HCFlowNode
{
	public override string commandName => "SetRotationMode";

	public override string name => "SetRotationMode";

	[Input(name = "value", showAsDrawer = true)]
	public EntityRotationMode value;

}

[System.Serializable, NodeMenuItem("Hyperchain/SpawnModifiers/SetStagger")]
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

[System.Serializable, NodeMenuItem("Hyperchain/Despawn")]
[HCNodeDescriptionAttribute("Despawns this entity.")]
public class DespawnNode : HCFlowTerminationNode
{
	public override string commandName => "Despawn";

	public override string name => "Despawn";

}

[System.Serializable, NodeMenuItem("Hyperchain/SpawnModifiers/SetLoopMode")]
public class SetLoopModeNode : HCSpawnModifierNode
{
	public override string commandName => "SetLoopMode";

	public override string name => "SetLoopMode";

	[Input(name = "loopMode", showAsDrawer = true)]
	public SpawnLoopMode loopMode;

}

[System.Serializable, NodeMenuItem("Hyperchain/SetPositionVector")]
public class SetPositionVectorNode : HCFlowNode
{
	public override string commandName => "SetPositionVector";

	public override string name => "SetPositionVector";

	[Input(name = "pos", showAsDrawer = true)]
	public UnityEngine.Vector2 pos;

}

[System.Serializable, NodeMenuItem("Hyperchain/SetBasePositionBinding")]
public class SetBasePositionBindingNode : HCFlowNode
{
	public override string commandName => "SetBasePositionBinding";

	public override string name => "SetBasePositionBinding";

	[Input(name = "combineType", showAsDrawer = true)]
	public BindingCombine combineType;

	[Input(name = "rotationMode", showAsDrawer = true)]
	public VecBindingRotationMode rotationMode;

	[Input(name = "binding", showAsDrawer = true)]
	public UnityEngine.Vector2 binding;

}

[System.Serializable, NodeMenuItem("Hyperchain/GotoPrevStack")]
public class GotoPrevStackNode : HCFlowNode
{
	public override string commandName => "GotoPrevStack";

	public override string name => "GotoPrevStack";

}

[System.Serializable, NodeMenuItem("Hyperchain/OffsetFloatBy")]
public class OffsetFloatByNode : HCFlowNode
{
	public override string commandName => "OffsetFloatBy";

	public override string name => "OffsetFloatBy";

	[Input(name = "offset", showAsDrawer = true)]
	public System.Single offset;

	[Input(name = "attr", showAsDrawer = true)]
	public EntityFloatAttribute attr;

}

[System.Serializable, NodeMenuItem("Hyperchain/GotoStack")]
public class GotoStackNode : HCFlowNode
{
	public override string commandName => "GotoStack";

	public override string name => "GotoStack";

	[Input(name = "index", showAsDrawer = true)]
	public System.Int32 index;

}

[System.Serializable, NodeMenuItem("Hyperchain/WaitRandom")]
public class WaitRandomNode : HCFlowNode
{
	public override string commandName => "WaitRandom";

	public override string name => "WaitRandom";

	[Input(name = "max", showAsDrawer = true)]
	public System.Single max;

	[Input(name = "min", showAsDrawer = true)]
	public System.Single min;

}

[System.Serializable, NodeMenuItem("Hyperchain/SpawnModifiers/SetMirrorSource")]
public class SetMirrorSourceNode : HCSpawnModifierNode
{
	public override string commandName => "SetMirrorSource";

	public override string name => "SetMirrorSource";

	[Input(name = "source", showAsDrawer = true)]
	public MirrorSource source;

}

[System.Serializable, NodeMenuItem("Hyperchain/FreezeMovement")]
public class FreezeMovementNode : HCFlowNode
{
	public override string commandName => "FreezeMovement";

	public override string name => "FreezeMovement";

}

[System.Serializable, NodeMenuItem("Hyperchain/DistributeFloatByIndex")]
public class DistributeFloatByIndexNode : HCFlowNode
{
	public override string commandName => "DistributeFloatByIndex";

	public override string name => "DistributeFloatByIndex";

	[Input(name = "incr", showAsDrawer = true)]
	public System.Single incr;

	[Input(name = "start", showAsDrawer = true)]
	public System.Single start;

	[Input(name = "attr", showAsDrawer = true)]
	public EntityFloatAttribute attr;

}

[System.Serializable, NodeMenuItem("Hyperchain/GotoStackByID")]
public class GotoStackByIDNode : HCFlowNode
{
	public override string commandName => "GotoStackByID";

	public override string name => "GotoStackByID";

	[Input(name = "id", showAsDrawer = true)]
	public System.String id;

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

[System.Serializable, NodeMenuItem("Hyperchain/DoDialogue")]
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

[System.Serializable, NodeMenuItem("Hyperchain/RemoveTag")]
public class RemoveTagNode : HCFlowNode
{
	public override string commandName => "RemoveTag";

	public override string name => "RemoveTag";

	[Input(name = "tag", showAsDrawer = true)]
	public System.String tag;

}

[System.Serializable, NodeMenuItem("Hyperchain/AddTag")]
public class AddTagNode : HCFlowNode
{
	public override string commandName => "AddTag";

	public override string name => "AddTag";

	[Input(name = "tag", showAsDrawer = true)]
	public System.String tag;

}

[System.Serializable, NodeMenuItem("Hyperchain/AddOverlayBinding")]
public class AddOverlayBindingNode : HCFlowNode
{
	public override string commandName => "AddOverlayBinding";

	public override string name => "AddOverlayBinding";

	[Input(name = "combineType", showAsDrawer = true)]
	public BindingCombine combineType;

	[Input(name = "binding", showAsDrawer = true)]
	public System.Single binding;

	[Input(name = "attr", showAsDrawer = true)]
	public EntityFloatAttribute attr;

}

[System.Serializable, NodeMenuItem("Hyperchain/EndBossPhase")]
public class EndBossPhaseNode : HCFlowNode
{
	public override string commandName => "EndBossPhase";

	public override string name => "EndBossPhase";

}

[System.Serializable, NodeMenuItem("Hyperchain/StartBossCombat")]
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
public class DespawnAllSpawnedNode : HCFlowNode
{
	public override string commandName => "DespawnAllSpawned";

	public override string name => "DespawnAllSpawned";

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

[System.Serializable, NodeMenuItem("Hyperchain/DoBossDeathEffects")]
public class DoBossDeathEffectsNode : HCFlowNode
{
	public override string commandName => "DoBossDeathEffects";

	public override string name => "DoBossDeathEffects";

}

[System.Serializable, NodeMenuItem("Hyperchain/SetPosition")]
public class SetPositionNode : HCFlowNode
{
	public override string commandName => "SetPosition";

	public override string name => "SetPosition";

	[Input(name = "y", showAsDrawer = true)]
	public System.Single y;

	[Input(name = "x", showAsDrawer = true)]
	public System.Single x;

}

[System.Serializable, NodeMenuItem("Hyperchain/SetSpeed")]
public class SetSpeedNode : HCFlowNode
{
	public override string commandName => "SetSpeed";

	public override string name => "SetSpeed";

	[Input(name = "value", showAsDrawer = true)]
	public System.Single value;

}

[System.Serializable, NodeMenuItem("Hyperchain/SetSize")]
public class SetSizeNode : HCFlowNode
{
	public override string commandName => "SetSize";

	public override string name => "SetSize";

	[Input(name = "value", showAsDrawer = true)]
	public System.Single value;

}

[System.Serializable, NodeMenuItem("Hyperchain/EmitSignal")]
[HCNodeDescriptionAttribute("Emits a signal with the given name.")]
[HCPortTooltip("emissionMode", "All will emit the signal to all bullet instances spawned by this graph. Parents will recursively emit the signal upwards to the bullet that spawned this entity, and Children will recursively emit the signal downwards to the bullets spawned by this entity.")]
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

[System.Serializable, NodeMenuItem("Hyperchain/SetDestroyOnScreenExit")]
public class SetDestroyOnScreenExitNode : HCFlowNode
{
	public override string commandName => "SetDestroyOnScreenExit";

	public override string name => "SetDestroyOnScreenExit";

	[Input(name = "destroyOnScreenExit", showAsDrawer = true)]
	public System.Boolean destroyOnScreenExit;

}

[System.Serializable, NodeMenuItem("Hyperchain/SpawnModifiers/BindSpawnPositionToFunction")]
public class BindSpawnPositionToFunctionNode : HCSpawnModifierNode
{
	public override string commandName => "BindSpawnPositionToFunction";

	public override string name => "BindSpawnPositionToFunction";

	[Input(name = "timeType", showAsDrawer = true)]
	public FuncTimeType timeType = FuncTimeType.SpawnIndex;

	[Input(name = "func", showAsDrawer = true)]
	public System.Single func;

}

[System.Serializable, NodeMenuItem("Hyperchain/TweenSpeed")]
public class TweenSpeedNode : HCFlowNode
{
	public override string commandName => "TweenSpeed";

	public override string name => "TweenSpeed";

	[Input(name = "easeType", showAsDrawer = true)]
	public LeanTweenType easeType = LeanTweenType.easeInOutQuad;

	[Input(name = "time", showAsDrawer = true)]
	public System.Single time;

	[Input(name = "targetValue", showAsDrawer = true)]
	public System.Single targetValue;

}

[System.Serializable, NodeMenuItem("Hyperchain/SetDestroySpawnedEntitiesOnDeath")]
public class SetDestroySpawnedEntitiesOnDeathNode : HCFlowNode
{
	public override string commandName => "SetDestroySpawnedEntitiesOnDeath";

	public override string name => "SetDestroySpawnedEntitiesOnDeath";

	[Input(name = "value", showAsDrawer = true)]
	public System.Boolean value;

}

[System.Serializable, NodeMenuItem("Hyperchain/SpawnModifiers/SetMirrorMode")]
public class SetMirrorModeNode : HCSpawnModifierNode
{
	public override string commandName => "SetMirrorMode";

	public override string name => "SetMirrorMode";

	[Input(name = "mode", showAsDrawer = true)]
	public MirrorMode mode;

}

[System.Serializable, NodeMenuItem("Hyperchain/ClearSymmetry")]
public class ClearSymmetryNode : HCFlowNode
{
	public override string commandName => "ClearSymmetry";

	public override string name => "ClearSymmetry";

}

[System.Serializable, NodeMenuItem("Hyperchain/RemoveKillable")]
public class RemoveKillableNode : HCFlowNode
{
	public override string commandName => "RemoveKillable";

	public override string name => "RemoveKillable";

}

[System.Serializable, NodeMenuItem("Hyperchain/SetSprite")]
public class SetSpriteNode : HCFlowNode
{
	public override string commandName => "SetSprite";

	public override string name => "SetSprite";

	[Input(name = "spriteName", showAsDrawer = true)]
	public System.String spriteName;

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

[System.Serializable, NodeMenuItem("Hyperchain/ResetSpawn")]
public class ResetSpawnNode : HCFlowNode
{
	public override string commandName => "ResetSpawn";

	public override string name => "ResetSpawn";

}

[System.Serializable, NodeMenuItem("Hyperchain/FaceTowardsLocation")]
public class FaceTowardsLocationNode : HCFlowNode
{
	public override string commandName => "FaceTowardsLocation";

	public override string name => "FaceTowardsLocation";

	[Input(name = "location", showAsDrawer = true)]
	public UnityEngine.Vector2 location;

}

[System.Serializable, NodeMenuItem("Hyperchain/SetDamage")]
public class SetDamageNode : HCFlowNode
{
	public override string commandName => "SetDamage";

	public override string name => "SetDamage";

	[Input(name = "value", showAsDrawer = true)]
	public System.Single value;

}

[System.Serializable, NodeMenuItem("Hyperchain/MakeKillable")]
public class MakeKillableNode : HCFlowNode
{
	public override string commandName => "MakeKillable";

	public override string name => "MakeKillable";

	[Input(name = "hp", showAsDrawer = true)]
	public System.Single hp;

}

[System.Serializable, NodeMenuItem("Hyperchain/VaryFloatBy")]
public class VaryFloatByNode : HCFlowNode
{
	public override string commandName => "VaryFloatBy";

	public override string name => "VaryFloatBy";

	[Input(name = "max", showAsDrawer = true)]
	public System.Single max;

	[Input(name = "min", showAsDrawer = true)]
	public System.Single min;

	[Input(name = "attr", showAsDrawer = true)]
	public EntityFloatAttribute attr;

}

[System.Serializable, NodeMenuItem("Hyperchain/IncrementSpawnRadialOffset")]
public class IncrementSpawnRadialOffsetNode : HCFlowNode
{
	public override string commandName => "IncrementSpawnRadialOffset";

	public override string name => "IncrementSpawnRadialOffset";

	[Input(name = "offset", showAsDrawer = true)]
	public System.Single offset;

}

[System.Serializable, NodeMenuItem("Hyperchain/DriftRelative")]
public class DriftRelativeNode : HCFlowNode
{
	public override string commandName => "DriftRelative";

	public override string name => "DriftRelative";

	[Input(name = "easeType", showAsDrawer = true)]
	public LeanTweenType easeType = LeanTweenType.easeInOutQuad;

	[Input(name = "time", showAsDrawer = true)]
	public System.Single time;

	[Input(name = "targetPos", showAsDrawer = true)]
	public UnityEngine.Vector2 targetPos;

}

[System.Serializable, NodeMenuItem("Hyperchain/DropInstant")]
public class DropInstantNode : HCFlowNode
{
	public override string commandName => "DropInstant";

	public override string name => "DropInstant";

	[Input(name = "count", showAsDrawer = true)]
	public System.Int32 count;

	[Input(name = "poolName", showAsDrawer = true)]
	public System.String poolName;

}

[System.Serializable, NodeMenuItem("Hyperchain/SetIntVariable")]
public class SetIntVariableNode : HCFlowNode
{
	public override string commandName => "SetIntVariable";

	public override string name => "SetIntVariable";

	[Input(name = "value", showAsDrawer = true)]
	public System.Int32 value;

	[Input(name = "variableName", showAsDrawer = true)]
	public System.String variableName;

}

[System.Serializable, NodeMenuItem("Hyperchain/SpawnModifiers/SetRadialOffset")]
public class SetRadialOffsetNode : HCSpawnModifierNode
{
	public override string commandName => "SetRadialOffset";

	public override string name => "SetRadialOffset";

	[Input(name = "offset", showAsDrawer = true)]
	public System.Single offset;

}

[System.Serializable, NodeMenuItem("Hyperchain/SpawnModifiers/SetSpawnPositionOffset")]
public class SetSpawnPositionOffsetNode : HCSpawnModifierNode
{
	public override string commandName => "SetSpawnPositionOffset";

	public override string name => "SetSpawnPositionOffset";

	[Input(name = "offs", showAsDrawer = true)]
	public UnityEngine.Vector3 offs;

}

[System.Serializable, NodeMenuItem("Hyperchain/FaceAwayFromParent")]
public class FaceAwayFromParentNode : HCFlowNode
{
	public override string commandName => "FaceAwayFromParent";

	public override string name => "FaceAwayFromParent";

	[Input(name = "offset", showAsDrawer = true)]
	public System.Single offset;

}

[System.Serializable, NodeMenuItem("Hyperchain/SpawnEntity")]
public class SpawnEntityNode : HCFlowSplitNode
{
	public override string commandName => "SpawnEntity";

	public override string name => "SpawnEntity";

	[Input(name = "entityType", showAsDrawer = true)]
	public EntityType entityType = EntityType.Circle;

}

[System.Serializable, NodeMenuItem("Hyperchain/GrowIn")]
public class GrowInNode : HCFlowNode
{
	public override string commandName => "GrowIn";

	public override string name => "GrowIn";

	[Input(name = "time", showAsDrawer = true)]
	public System.Single time;

	[Input(name = "size", showAsDrawer = true)]
	public System.Single size;

}

[System.Serializable, NodeMenuItem("Hyperchain/SetParentedToSpawner")]
public class SetParentedToSpawnerNode : HCFlowNode
{
	public override string commandName => "SetParentedToSpawner";

	public override string name => "SetParentedToSpawner";

	[Input(name = "parented", showAsDrawer = true)]
	public System.Boolean parented;

}

[System.Serializable, NodeMenuItem("Hyperchain/ClearBaseBinding")]
public class ClearBaseBindingNode : HCFlowNode
{
	public override string commandName => "ClearBaseBinding";

	public override string name => "ClearBaseBinding";

	[Input(name = "attr", showAsDrawer = true)]
	public EntityFloatAttribute attr;

}

[System.Serializable, NodeMenuItem("Hyperchain/SpawnModifiers/SetPlayShootSound")]
public class SetPlayShootSoundNode : HCSpawnModifierNode
{
	public override string commandName => "SetPlayShootSound";

	public override string name => "SetPlayShootSound";

	[Input(name = "p", showAsDrawer = true)]
	public System.Boolean p;

}

[System.Serializable, NodeMenuItem("Hyperchain/Break")]
[HCNodeDescriptionAttribute("Breaks out of the innermost active loop.")]
public class BreakNode : HCFlowTerminationNode
{
	public override string commandName => "Break";

	public override string name => "Break";

}

[System.Serializable, NodeMenuItem("Hyperchain/ClearOverlayBindings")]
public class ClearOverlayBindingsNode : HCFlowNode
{
	public override string commandName => "ClearOverlayBindings";

	public override string name => "ClearOverlayBindings";

	[Input(name = "applyToBase", showAsDrawer = true)]
	public System.Boolean applyToBase = true;

	[Input(name = "attr", showAsDrawer = true)]
	public EntityFloatAttribute attr;

}

[System.Serializable, NodeMenuItem("Hyperchain/Fade")]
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

[System.Serializable, NodeMenuItem("Hyperchain/SetBaseBinding")]
[HCPortTooltip("attr", "The attribute to attach the binding to.")]
public class SetBaseBindingNode : HCFlowNode
{
	public override string commandName => "SetBaseBinding";

	public override string name => "SetBaseBinding";

	[Input(name = "combineType", showAsDrawer = true)]
	public BindingCombine combineType;

	[Input(name = "binding", showAsDrawer = true)]
	public System.Single binding;

	[Input(name = "attr", showAsDrawer = true)]
	public EntityFloatAttribute attr;

}

[System.Serializable, NodeMenuItem("Hyperchain/DespawnAllBullets")]
public class DespawnAllBulletsNode : HCFlowNode
{
	public override string commandName => "DespawnAllBullets";

	public override string name => "DespawnAllBullets";

	[Input(name = "bomb", showAsDrawer = true)]
	public System.Boolean bomb = false;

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

[System.Serializable, NodeMenuItem("Hyperchain/DieBoss")]
public class DieBossNode : HCFlowNode
{
	public override string commandName => "DieBoss";

	public override string name => "DieBoss";

}

[System.Serializable, NodeMenuItem("Hyperchain/SpawnModifiers/IncrementRadialOffset")]
public class IncrementRadialOffsetNode : HCSpawnModifierNode
{
	public override string commandName => "IncrementRadialOffset";

	public override string name => "IncrementRadialOffset";

	[Input(name = "offset", showAsDrawer = true)]
	public System.Single offset;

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

[System.Serializable, NodeMenuItem("Hyperchain/SetFloatAttribute")]
public class SetFloatAttributeNode : HCFlowNode
{
	public override string commandName => "SetFloatAttribute";

	public override string name => "SetFloatAttribute";

	[Input(name = "newVal", showAsDrawer = true)]
	public System.Single newVal;

	[Input(name = "attr", showAsDrawer = true)]
	public EntityFloatAttribute attr;

}

[System.Serializable, NodeMenuItem("Hyperchain/DropOnDeath")]
public class DropOnDeathNode : HCFlowNode
{
	public override string commandName => "DropOnDeath";

	public override string name => "DropOnDeath";

	[Input(name = "count", showAsDrawer = true)]
	public System.Int32 count;

	[Input(name = "poolName", showAsDrawer = true)]
	public System.String poolName;

}

