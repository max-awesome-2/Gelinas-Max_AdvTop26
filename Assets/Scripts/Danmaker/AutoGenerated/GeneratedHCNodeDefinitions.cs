using GraphProcessor;

// This file is auto-generated using the Danmaker -> Regenerate Hyperchain Node Classes menu item.
// It contains a single generated node class definition for each function in the project tagged with
// the [HcConstruction] attribute. See HCNodeClassGeneration.cs for more info.

 [System.Serializable, NodeMenuItem("Hyperchain/SetRotation")]
public class SetRotationNode : HCFlowNode
{
	public override string commandName => "SetRotation";

	public override string name => "SetRotation";

	[Input(name = "value", allowMultiple = false), ShowAsDrawer]
	public System.Single value;

	[Input(name = "space", allowMultiple = false), ShowAsDrawer]
	public UnityEngine.Space space;

}

 [System.Serializable, NodeMenuItem("Hyperchain/SetColor")]
public class SetColorNode : HCFlowNode
{
	public override string commandName => "SetColor";

	public override string name => "SetColor";

	[Input(name = "c", allowMultiple = false), ShowAsDrawer]
	public UnityEngine.Color c;

}

 [System.Serializable, NodeMenuItem("Hyperchain/Fade")]
public class FadeNode : HCFlowNode
{
	public override string commandName => "Fade";

	public override string name => "Fade";

	[Input(name = "fadeIn", allowMultiple = false), ShowAsDrawer]
	public System.Boolean fadeIn;

	[Input(name = "time", allowMultiple = false), ShowAsDrawer]
	public System.Single time;

	[Input(name = "easeType", allowMultiple = false), ShowAsDrawer]
	public LeanTweenType easeType;

}

 [System.Serializable, NodeMenuItem("Hyperchain/SetMirrorSpawnMode")]
public class SetMirrorSpawnModeNode : HCSpawnModifierNode
{
	public override string commandName => "SetMirrorSpawnMode";

	public override string name => "SetMirrorSpawnMode";

	[Input(name = "mode", allowMultiple = false), ShowAsDrawer]
	public MirrorSpawnMode mode;

}

 [System.Serializable, NodeMenuItem("Hyperchain/SetPortraitInfo")]
public class SetPortraitInfoNode : HCFlowNode
{
	public override string commandName => "SetPortraitInfo";

	public override string name => "SetPortraitInfo";

	[Input(name = "left", allowMultiple = false), ShowAsDrawer]
	public System.Boolean left;

	[Input(name = "charName", allowMultiple = false), ShowAsDrawer]
	public System.String charName;

	[Input(name = "charDescription", allowMultiple = false), ShowAsDrawer]
	public System.String charDescription;

	[Input(name = "spriteName", allowMultiple = false), ShowAsDrawer]
	public System.String spriteName;

}

 [System.Serializable, NodeMenuItem("Hyperchain/SetFacingDirection")]
public class SetFacingDirectionNode : HCFlowNode
{
	public override string commandName => "SetFacingDirection";

	public override string name => "SetFacingDirection";

	[Input(name = "value", allowMultiple = false), ShowAsDrawer]
	public System.Single value;

}

 [System.Serializable, NodeMenuItem("Hyperchain/DoBossDeathEffects")]
public class DoBossDeathEffectsNode : HCFlowNode
{
	public override string commandName => "DoBossDeathEffects";

	public override string name => "DoBossDeathEffects";

}

 [System.Serializable, NodeMenuItem("Hyperchain/SetDestroyOnScreenExit")]
public class SetDestroyOnScreenExitNode : HCFlowNode
{
	public override string commandName => "SetDestroyOnScreenExit";

	public override string name => "SetDestroyOnScreenExit";

	[Input(name = "destroyOnScreenExit", allowMultiple = false), ShowAsDrawer]
	public System.Boolean destroyOnScreenExit;

}

 [System.Serializable, NodeMenuItem("Hyperchain/Parallel")]
public class ParallelNode : HCFlowSplitNode
{
	public override string commandName => "Parallel";

	public override string name => "Parallel";

	[Input(name = "stackID", allowMultiple = false), ShowAsDrawer]
	public System.String stackID;

	[Input(name = "gotoNewStackmeta", allowMultiple = false), ShowAsDrawer]
	public System.Boolean gotoNewStackmeta;

	[Input(name = "firstCommandIndex", allowMultiple = false), ShowAsDrawer]
	public System.Int32 firstCommandIndex;

}

 [System.Serializable, NodeMenuItem("Hyperchain/SetIsPlayerProjectile")]
public class SetIsPlayerProjectileNode : HCFlowNode
{
	public override string commandName => "SetIsPlayerProjectile";

	public override string name => "SetIsPlayerProjectile";

	[Input(name = "value", allowMultiple = false), ShowAsDrawer]
	public System.Boolean value;

}

 [System.Serializable, NodeMenuItem("Hyperchain/DespawnInstant")]
public class DespawnInstantNode : HCFlowNode
{
	public override string commandName => "DespawnInstant";

	public override string name => "DespawnInstant";

}

 [System.Serializable, NodeMenuItem("Hyperchain/FaceTowardsPlayer")]
public class FaceTowardsPlayerNode : HCFlowNode
{
	public override string commandName => "FaceTowardsPlayer";

	public override string name => "FaceTowardsPlayer";

}

 [System.Serializable, NodeMenuItem("Hyperchain/SetPlayerSafeguard")]
public class SetPlayerSafeguardNode : HCSpawnModifierNode
{
	public override string commandName => "SetPlayerSafeguard";

	public override string name => "SetPlayerSafeguard";

	[Input(name = "value", allowMultiple = false), ShowAsDrawer]
	public System.Boolean value;

}

 [System.Serializable, NodeMenuItem("Hyperchain/TweenFloatRelative")]
public class TweenFloatRelativeNode : HCFlowNode
{
	public override string commandName => "TweenFloatRelative";

	public override string name => "TweenFloatRelative";

	[Input(name = "attr", allowMultiple = false), ShowAsDrawer]
	public EntityFloatAttribute attr;

	[Input(name = "offset", allowMultiple = false), ShowAsDrawer]
	public System.Single offset;

	[Input(name = "time", allowMultiple = false), ShowAsDrawer]
	public System.Single time;

	[Input(name = "easeType", allowMultiple = false), ShowAsDrawer]
	public LeanTweenType easeType;

}

 [System.Serializable, NodeMenuItem("Hyperchain/SetDestroySpawnedEntitiesOnDeath")]
public class SetDestroySpawnedEntitiesOnDeathNode : HCFlowNode
{
	public override string commandName => "SetDestroySpawnedEntitiesOnDeath";

	public override string name => "SetDestroySpawnedEntitiesOnDeath";

	[Input(name = "value", allowMultiple = false), ShowAsDrawer]
	public System.Boolean value;

}

 [System.Serializable, NodeMenuItem("Hyperchain/TweenSpeed")]
public class TweenSpeedNode : HCFlowNode
{
	public override string commandName => "TweenSpeed";

	public override string name => "TweenSpeed";

	[Input(name = "targetValue", allowMultiple = false), ShowAsDrawer]
	public System.Single targetValue;

	[Input(name = "time", allowMultiple = false), ShowAsDrawer]
	public System.Single time;

	[Input(name = "easeType", allowMultiple = false), ShowAsDrawer]
	public LeanTweenType easeType;

}

 [System.Serializable, NodeMenuItem("Hyperchain/FreezeMovement")]
public class FreezeMovementNode : HCFlowNode
{
	public override string commandName => "FreezeMovement";

	public override string name => "FreezeMovement";

}

 [System.Serializable, NodeMenuItem("Hyperchain/FaceTowardsLocation")]
public class FaceTowardsLocationNode : HCFlowNode
{
	public override string commandName => "FaceTowardsLocation";

	public override string name => "FaceTowardsLocation";

	[Input(name = "location", allowMultiple = false), ShowAsDrawer]
	public UnityEngine.Vector2 location;

}

 [System.Serializable, NodeMenuItem("Hyperchain/SetMirrorSource")]
public class SetMirrorSourceNode : HCSpawnModifierNode
{
	public override string commandName => "SetMirrorSource";

	public override string name => "SetMirrorSource";

	[Input(name = "source", allowMultiple = false), ShowAsDrawer]
	public MirrorSource source;

}

 [System.Serializable, NodeMenuItem("Hyperchain/SetDamage")]
public class SetDamageNode : HCFlowNode
{
	public override string commandName => "SetDamage";

	public override string name => "SetDamage";

	[Input(name = "value", allowMultiple = false), ShowAsDrawer]
	public System.Single value;

}

 [System.Serializable, NodeMenuItem("Hyperchain/PlaySound")]
public class PlaySoundNode : HCFlowNode
{
	public override string commandName => "PlaySound";

	public override string name => "PlaySound";

	[Input(name = "soundName", allowMultiple = false), ShowAsDrawer]
	public System.String soundName;

}

 [System.Serializable, NodeMenuItem("Hyperchain/LoadSpawn")]
public class LoadSpawnNode : HCFlowNode
{
	public override string commandName => "LoadSpawn";

	public override string name => "LoadSpawn";

	[Input(name = "id", allowMultiple = false), ShowAsDrawer]
	public System.String id;

}

 [System.Serializable, NodeMenuItem("Hyperchain/SetRotationMode")]
public class SetRotationModeNode : HCFlowNode
{
	public override string commandName => "SetRotationMode";

	public override string name => "SetRotationMode";

	[Input(name = "value", allowMultiple = false), ShowAsDrawer]
	public EntityRotationMode value;

}

 [System.Serializable, NodeMenuItem("Hyperchain/ResetSpawn")]
public class ResetSpawnNode : HCFlowNode
{
	public override string commandName => "ResetSpawn";

	public override string name => "ResetSpawn";

}

 [System.Serializable, NodeMenuItem("Hyperchain/IncrementRadialOffset")]
public class IncrementRadialOffsetNode : HCSpawnModifierNode
{
	public override string commandName => "IncrementRadialOffset";

	public override string name => "IncrementRadialOffset";

	[Input(name = "offset", allowMultiple = false), ShowAsDrawer]
	public System.Single offset;

}

 [System.Serializable, NodeMenuItem("Hyperchain/DistributeFloatByIndex")]
public class DistributeFloatByIndexNode : HCFlowNode
{
	public override string commandName => "DistributeFloatByIndex";

	public override string name => "DistributeFloatByIndex";

	[Input(name = "attr", allowMultiple = false), ShowAsDrawer]
	public EntityFloatAttribute attr;

	[Input(name = "start", allowMultiple = false), ShowAsDrawer]
	public System.Single start;

	[Input(name = "incr", allowMultiple = false), ShowAsDrawer]
	public System.Single incr;

}

 [System.Serializable, NodeMenuItem("Hyperchain/EndDialogue")]
public class EndDialogueNode : HCFlowNode
{
	public override string commandName => "EndDialogue";

	public override string name => "EndDialogue";

}

 [System.Serializable, NodeMenuItem("Hyperchain/SetAnim")]
public class SetAnimNode : HCFlowNode
{
	public override string commandName => "SetAnim";

	public override string name => "SetAnim";

	[Input(name = "animName", allowMultiple = false), ShowAsDrawer]
	public System.String animName;

	[Input(name = "goToAnim", allowMultiple = false), ShowAsDrawer]
	public System.String goToAnim;

}

 [System.Serializable, NodeMenuItem("Hyperchain/SetRadialOffset")]
public class SetRadialOffsetNode : HCSpawnModifierNode
{
	public override string commandName => "SetRadialOffset";

	public override string name => "SetRadialOffset";

	[Input(name = "offset", allowMultiple = false), ShowAsDrawer]
	public System.Single offset;

}

 [System.Serializable, NodeMenuItem("Hyperchain/Wait")]
public class WaitNode : HCFlowNode
{
	public override string commandName => "Wait";

	public override string name => "Wait";

	[Input(name = "time", allowMultiple = false), ShowAsDrawer]
	public System.Single time;

}

 [System.Serializable, NodeMenuItem("Hyperchain/SpawnRatio")]
public class SpawnRatioNode : HCFlowNode
{
	public override string commandName => "SpawnRatio";

	public override string name => "SpawnRatio";

	[Input(name = "ratio", allowMultiple = false), ShowAsDrawer]
	public System.Single ratio;

}

 [System.Serializable, NodeMenuItem("Hyperchain/PointAtPlayer")]
public class PointAtPlayerNode : HCSpawnModifierNode
{
	public override string commandName => "PointAtPlayer";

	public override string name => "PointAtPlayer";

	[Input(name = "p", allowMultiple = false), ShowAsDrawer]
	public System.Boolean p;

}

 [System.Serializable, NodeMenuItem("Hyperchain/ClearOverlayPositionBindings")]
public class ClearOverlayPositionBindingsNode : HCFlowNode
{
	public override string commandName => "ClearOverlayPositionBindings";

	public override string name => "ClearOverlayPositionBindings";

	[Input(name = "applyToBase", allowMultiple = false), ShowAsDrawer]
	public System.Boolean applyToBase;

}

 [System.Serializable, NodeMenuItem("Hyperchain/ClearSymmetry")]
public class ClearSymmetryNode : HCFlowNode
{
	public override string commandName => "ClearSymmetry";

	public override string name => "ClearSymmetry";

}

 [System.Serializable, NodeMenuItem("Hyperchain/SetSize")]
public class SetSizeNode : HCFlowNode
{
	public override string commandName => "SetSize";

	public override string name => "SetSize";

	[Input(name = "value", allowMultiple = false), ShowAsDrawer]
	public System.Single value;

}

 [System.Serializable, NodeMenuItem("Hyperchain/IncrementSpawnRadialOffset")]
public class IncrementSpawnRadialOffsetNode : HCFlowNode
{
	public override string commandName => "IncrementSpawnRadialOffset";

	public override string name => "IncrementSpawnRadialOffset";

	[Input(name = "offset", allowMultiple = false), ShowAsDrawer]
	public System.Single offset;

}

 [System.Serializable, NodeMenuItem("Hyperchain/BossPhase")]
public class BossPhaseNode : HCFlowNode
{
	public override string commandName => "BossPhase";

	public override string name => "BossPhase";

	[Input(name = "phaseName", allowMultiple = false), ShowAsDrawer]
	public System.String phaseName;

	[Input(name = "hp", allowMultiple = false), ShowAsDrawer]
	public System.Single hp;

	[Input(name = "maxTime", allowMultiple = false), ShowAsDrawer]
	public System.Single maxTime;

}

 [System.Serializable, NodeMenuItem("Hyperchain/SetFloatAttribute")]
public class SetFloatAttributeNode : HCFlowNode
{
	public override string commandName => "SetFloatAttribute";

	public override string name => "SetFloatAttribute";

	[Input(name = "attr", allowMultiple = false), ShowAsDrawer]
	public EntityFloatAttribute attr;

	[Input(name = "newVal", allowMultiple = false), ShowAsDrawer]
	public System.Single newVal;

}

 [System.Serializable, NodeMenuItem("Hyperchain/GrowIn")]
public class GrowInNode : HCFlowNode
{
	public override string commandName => "GrowIn";

	public override string name => "GrowIn";

	[Input(name = "size", allowMultiple = false), ShowAsDrawer]
	public System.Single size;

	[Input(name = "time", allowMultiple = false), ShowAsDrawer]
	public System.Single time;

}

 [System.Serializable, NodeMenuItem("Hyperchain/Loop")]
public class LoopNode : HCFlowNode
{
	public override string commandName => "Loop";

	public override string name => "Loop";

	[Input(name = "loopTo", allowMultiple = false), ShowAsDrawer]
	public System.Int32 loopTo;

	[Input(name = "loopName", allowMultiple = false), ShowAsDrawer]
	public System.String loopName;

}

 [System.Serializable, NodeMenuItem("Hyperchain/GotoMarker")]
public class GotoMarkerNode : HCFlowNode
{
	public override string commandName => "GotoMarker";

	public override string name => "GotoMarker";

	[Input(name = "markerName", allowMultiple = false), ShowAsDrawer]
	public System.String markerName;

}

 [System.Serializable, NodeMenuItem("Hyperchain/GotoPrevStack")]
public class GotoPrevStackNode : HCFlowNode
{
	public override string commandName => "GotoPrevStack";

	public override string name => "GotoPrevStack";

}

 [System.Serializable, NodeMenuItem("Hyperchain/SetSpawnPositionOffset")]
public class SetSpawnPositionOffsetNode : HCSpawnModifierNode
{
	public override string commandName => "SetSpawnPositionOffset";

	public override string name => "SetSpawnPositionOffset";

	[Input(name = "offs", allowMultiple = false), ShowAsDrawer]
	public UnityEngine.Vector3 offs;

}

 [System.Serializable, NodeMenuItem("Hyperchain/StopParallels")]
public class StopParallelsNode : HCFlowNode
{
	public override string commandName => "StopParallels";

	public override string name => "StopParallels";

}

 [System.Serializable, NodeMenuItem("Hyperchain/EndBranch")]
public class EndBranchNode : HCFlowNode
{
	public override string commandName => "EndBranch";

	public override string name => "EndBranch";

}

 [System.Serializable, NodeMenuItem("Hyperchain/WaitRandom")]
public class WaitRandomNode : HCFlowNode
{
	public override string commandName => "WaitRandom";

	public override string name => "WaitRandom";

	[Input(name = "min", allowMultiple = false), ShowAsDrawer]
	public System.Single min;

	[Input(name = "max", allowMultiple = false), ShowAsDrawer]
	public System.Single max;

}

 [System.Serializable, NodeMenuItem("Hyperchain/VaryFloatBy")]
public class VaryFloatByNode : HCFlowNode
{
	public override string commandName => "VaryFloatBy";

	public override string name => "VaryFloatBy";

	[Input(name = "attr", allowMultiple = false), ShowAsDrawer]
	public EntityFloatAttribute attr;

	[Input(name = "min", allowMultiple = false), ShowAsDrawer]
	public System.Single min;

	[Input(name = "max", allowMultiple = false), ShowAsDrawer]
	public System.Single max;

}

 [System.Serializable, NodeMenuItem("Hyperchain/SetMaterialFloat")]
public class SetMaterialFloatNode : HCFlowNode
{
	public override string commandName => "SetMaterialFloat";

	public override string name => "SetMaterialFloat";

	[Input(name = "floatName", allowMultiple = false), ShowAsDrawer]
	public System.String floatName;

	[Input(name = "floatValue", allowMultiple = false), ShowAsDrawer]
	public System.Single floatValue;

}

 [System.Serializable, NodeMenuItem("Hyperchain/Die")]
public class DieNode : HCFlowNode
{
	public override string commandName => "Die";

	public override string name => "Die";

	[Input(name = "dropPickups", allowMultiple = false), ShowAsDrawer]
	public System.Boolean dropPickups;

}

 [System.Serializable, NodeMenuItem("Hyperchain/DespawnAllBullets")]
public class DespawnAllBulletsNode : HCFlowNode
{
	public override string commandName => "DespawnAllBullets";

	public override string name => "DespawnAllBullets";

	[Input(name = "bomb", allowMultiple = false), ShowAsDrawer]
	public System.Boolean bomb;

}

 [System.Serializable, NodeMenuItem("Hyperchain/PerformOnDeath")]
public class PerformOnDeathNode : HCFlowNode
{
	public override string commandName => "PerformOnDeath";

	public override string name => "PerformOnDeath";

	[Input(name = "onDeathStack", allowMultiple = false), ShowAsDrawer]
	public System.Int32 onDeathStack;

}

 [System.Serializable, NodeMenuItem("Hyperchain/TweenFloatAbsolute")]
public class TweenFloatAbsoluteNode : HCFlowNode
{
	public override string commandName => "TweenFloatAbsolute";

	public override string name => "TweenFloatAbsolute";

	[Input(name = "attr", allowMultiple = false), ShowAsDrawer]
	public EntityFloatAttribute attr;

	[Input(name = "targetValue", allowMultiple = false), ShowAsDrawer]
	public System.Single targetValue;

	[Input(name = "time", allowMultiple = false), ShowAsDrawer]
	public System.Single time;

	[Input(name = "easeType", allowMultiple = false), ShowAsDrawer]
	public LeanTweenType easeType;

}

 [System.Serializable, NodeMenuItem("Hyperchain/SetSprite")]
public class SetSpriteNode : HCFlowNode
{
	public override string commandName => "SetSprite";

	public override string name => "SetSprite";

	[Input(name = "spriteName", allowMultiple = false), ShowAsDrawer]
	public System.String spriteName;

}

 [System.Serializable, NodeMenuItem("Hyperchain/RemoveKillable")]
public class RemoveKillableNode : HCFlowNode
{
	public override string commandName => "RemoveKillable";

	public override string name => "RemoveKillable";

}

 [System.Serializable, NodeMenuItem("Hyperchain/RandomizeFloatIndividual")]
public class RandomizeFloatIndividualNode : HCFlowNode
{
	public override string commandName => "RandomizeFloatIndividual";

	public override string name => "RandomizeFloatIndividual";

	[Input(name = "attr", allowMultiple = false), ShowAsDrawer]
	public EntityFloatAttribute attr;

	[Input(name = "min", allowMultiple = false), ShowAsDrawer]
	public System.Single min;

	[Input(name = "max", allowMultiple = false), ShowAsDrawer]
	public System.Single max;

}

 [System.Serializable, NodeMenuItem("Hyperchain/FaceAwayFromParent")]
public class FaceAwayFromParentNode : HCFlowNode
{
	public override string commandName => "FaceAwayFromParent";

	public override string name => "FaceAwayFromParent";

	[Input(name = "offset", allowMultiple = false), ShowAsDrawer]
	public System.Single offset;

}

 [System.Serializable, NodeMenuItem("Hyperchain/DriftRelative")]
public class DriftRelativeNode : HCFlowNode
{
	public override string commandName => "DriftRelative";

	public override string name => "DriftRelative";

	[Input(name = "targetPos", allowMultiple = false), ShowAsDrawer]
	public UnityEngine.Vector2 targetPos;

	[Input(name = "time", allowMultiple = false), ShowAsDrawer]
	public System.Single time;

	[Input(name = "easeType", allowMultiple = false), ShowAsDrawer]
	public LeanTweenType easeType;

}

 [System.Serializable, NodeMenuItem("Hyperchain/EndLoop")]
public class EndLoopNode : HCFlowNode
{
	public override string commandName => "EndLoop";

	public override string name => "EndLoop";

}

 [System.Serializable, NodeMenuItem("Hyperchain/SetBombImmune")]
public class SetBombImmuneNode : HCFlowNode
{
	public override string commandName => "SetBombImmune";

	public override string name => "SetBombImmune";

	[Input(name = "bombImmune", allowMultiple = false), ShowAsDrawer]
	public System.Boolean bombImmune;

}

 [System.Serializable, NodeMenuItem("Hyperchain/RemoveTag")]
public class RemoveTagNode : HCFlowNode
{
	public override string commandName => "RemoveTag";

	public override string name => "RemoveTag";

	[Input(name = "tag", allowMultiple = false), ShowAsDrawer]
	public System.String tag;

}

 [System.Serializable, NodeMenuItem("Hyperchain/SpawnCount")]
public class SpawnCountNode : HCFlowNode
{
	public override string commandName => "SpawnCount";

	public override string name => "SpawnCount";

	[Input(name = "count", allowMultiple = false), ShowAsDrawer]
	public System.Int32 count;

}

 [System.Serializable, NodeMenuItem("Hyperchain/SetRadialSymmetry")]
public class SetRadialSymmetryNode : HCSpawnModifierNode
{
	public override string commandName => "SetRadialSymmetry";

	public override string name => "SetRadialSymmetry";

	[Input(name = "copies", allowMultiple = false), ShowAsDrawer]
	public System.Int32 copies;

}

 [System.Serializable, NodeMenuItem("Hyperchain/EndBossPhase")]
public class EndBossPhaseNode : HCFlowNode
{
	public override string commandName => "EndBossPhase";

	public override string name => "EndBossPhase";

}

 [System.Serializable, NodeMenuItem("Hyperchain/SetMirrorMode")]
public class SetMirrorModeNode : HCSpawnModifierNode
{
	public override string commandName => "SetMirrorMode";

	public override string name => "SetMirrorMode";

	[Input(name = "mode", allowMultiple = false), ShowAsDrawer]
	public MirrorMode mode;

}

 [System.Serializable, NodeMenuItem("Hyperchain/SetParentedToSpawner")]
public class SetParentedToSpawnerNode : HCFlowNode
{
	public override string commandName => "SetParentedToSpawner";

	public override string name => "SetParentedToSpawner";

	[Input(name = "parented", allowMultiple = false), ShowAsDrawer]
	public System.Boolean parented;

}

 [System.Serializable, NodeMenuItem("Hyperchain/DespawnAllSpawned")]
public class DespawnAllSpawnedNode : HCFlowNode
{
	public override string commandName => "DespawnAllSpawned";

	public override string name => "DespawnAllSpawned";

}

 [System.Serializable, NodeMenuItem("Hyperchain/MakeKillable")]
public class MakeKillableNode : HCFlowNode
{
	public override string commandName => "MakeKillable";

	public override string name => "MakeKillable";

	[Input(name = "hp", allowMultiple = false), ShowAsDrawer]
	public System.Single hp;

}

 [System.Serializable, NodeMenuItem("Hyperchain/SetSpeed")]
public class SetSpeedNode : HCFlowNode
{
	public override string commandName => "SetSpeed";

	public override string name => "SetSpeed";

	[Input(name = "value", allowMultiple = false), ShowAsDrawer]
	public System.Single value;

}

 [System.Serializable, NodeMenuItem("Hyperchain/DieBoss")]
public class DieBossNode : HCFlowNode
{
	public override string commandName => "DieBoss";

	public override string name => "DieBoss";

}

 [System.Serializable, NodeMenuItem("Hyperchain/Despawn")]
public class DespawnNode : HCFlowNode
{
	public override string commandName => "Despawn";

	public override string name => "Despawn";

}

 [System.Serializable, NodeMenuItem("Hyperchain/StartBossCombat")]
public class StartBossCombatNode : HCFlowNode
{
	public override string commandName => "StartBossCombat";

	public override string name => "StartBossCombat";

	[Input(name = "bossName", allowMultiple = false), ShowAsDrawer]
	public System.String bossName;

	[Input(name = "healthBarCount", allowMultiple = false), ShowAsDrawer]
	public System.Int32 healthBarCount;

}

 [System.Serializable, NodeMenuItem("Hyperchain/GotoStack")]
public class GotoStackNode : HCFlowNode
{
	public override string commandName => "GotoStack";

	public override string name => "GotoStack";

	[Input(name = "index", allowMultiple = false), ShowAsDrawer]
	public System.Int32 index;

}

 [System.Serializable, NodeMenuItem("Hyperchain/BindSpawnPositionToFunction")]
public class BindSpawnPositionToFunctionNode : HCSpawnModifierNode
{
	public override string commandName => "BindSpawnPositionToFunction";

	public override string name => "BindSpawnPositionToFunction";

	[Input(name = "func", allowMultiple = false), ShowAsDrawer]
	public System.Single func;

	[Input(name = "timeType", allowMultiple = false), ShowAsDrawer]
	public FuncTimeType timeType;

}

 [System.Serializable, NodeMenuItem("Hyperchain/ClearBasePositionBinding")]
public class ClearBasePositionBindingNode : HCFlowNode
{
	public override string commandName => "ClearBasePositionBinding";

	public override string name => "ClearBasePositionBinding";

}

 [System.Serializable, NodeMenuItem("Hyperchain/Branch")]
public class BranchNode : HCFlowNode
{
	public override string commandName => "Branch";

	public override string name => "Branch";

	[Input(name = "condition", allowMultiple = false), ShowAsDrawer]
	public System.Boolean condition;

}

 [System.Serializable, NodeMenuItem("Hyperchain/DriftTo")]
public class DriftToNode : HCFlowNode
{
	public override string commandName => "DriftTo";

	public override string name => "DriftTo";

	[Input(name = "targetPos", allowMultiple = false), ShowAsDrawer]
	public UnityEngine.Vector2 targetPos;

	[Input(name = "time", allowMultiple = false), ShowAsDrawer]
	public System.Single time;

	[Input(name = "easeType", allowMultiple = false), ShowAsDrawer]
	public LeanTweenType easeType;

}

 [System.Serializable, NodeMenuItem("Hyperchain/SetPlayShootSound")]
public class SetPlayShootSoundNode : HCSpawnModifierNode
{
	public override string commandName => "SetPlayShootSound";

	public override string name => "SetPlayShootSound";

	[Input(name = "p", allowMultiple = false), ShowAsDrawer]
	public System.Boolean p;

}

 [System.Serializable, NodeMenuItem("Hyperchain/Print")]
public class PrintNode : HCFlowNode
{
	public override string commandName => "Print";

	public override string name => "Print";

	[Input(name = "text", allowMultiple = false), ShowAsDrawer]
	public System.String text;

}

 [System.Serializable, NodeMenuItem("Hyperchain/PickByTag")]
public class PickByTagNode : HCFlowNode
{
	public override string commandName => "PickByTag";

	public override string name => "PickByTag";

	[Input(name = "tag", allowMultiple = false), ShowAsDrawer]
	public System.String tag;

	[Input(name = "newStackID", allowMultiple = false), ShowAsDrawer]
	public System.String newStackID;

	[Input(name = "newStackIndex", allowMultiple = false), ShowAsDrawer]
	public System.Int32 newStackIndex;

}

 [System.Serializable, NodeMenuItem("Hyperchain/SetSpawnPositionAbsolute")]
public class SetSpawnPositionAbsoluteNode : HCSpawnModifierNode
{
	public override string commandName => "SetSpawnPositionAbsolute";

	public override string name => "SetSpawnPositionAbsolute";

	[Input(name = "pos", allowMultiple = false), ShowAsDrawer]
	public UnityEngine.Vector3 pos;

}

 [System.Serializable, NodeMenuItem("Hyperchain/AddTag")]
public class AddTagNode : HCFlowNode
{
	public override string commandName => "AddTag";

	public override string name => "AddTag";

	[Input(name = "tag", allowMultiple = false), ShowAsDrawer]
	public System.String tag;

}

 [System.Serializable, NodeMenuItem("Hyperchain/DoDialogue")]
public class DoDialogueNode : HCFlowNode
{
	public override string commandName => "DoDialogue";

	public override string name => "DoDialogue";

	[Input(name = "dialogue", allowMultiple = false), ShowAsDrawer]
	public System.String dialogue;

	[Input(name = "left", allowMultiple = false), ShowAsDrawer]
	public System.Boolean left;

	[Input(name = "doPortrait", allowMultiple = false), ShowAsDrawer]
	public System.Boolean doPortrait;

}

 [System.Serializable, NodeMenuItem("Hyperchain/WaitForHealthBarDelay")]
public class WaitForHealthBarDelayNode : HCFlowNode
{
	public override string commandName => "WaitForHealthBarDelay";

	public override string name => "WaitForHealthBarDelay";

}

 [System.Serializable, NodeMenuItem("Hyperchain/SetPosition")]
public class SetPositionNode : HCFlowNode
{
	public override string commandName => "SetPosition";

	public override string name => "SetPosition";

	[Input(name = "x", allowMultiple = false), ShowAsDrawer]
	public System.Single x;

	[Input(name = "y", allowMultiple = false), ShowAsDrawer]
	public System.Single y;

}

 [System.Serializable, NodeMenuItem("Hyperchain/Stagger")]
public class StaggerNode : HCSpawnModifierNode
{
	public override string commandName => "Stagger";

	public override string name => "Stagger";

	[Input(name = "staggerTime", allowMultiple = false), ShowAsDrawer]
	public System.Single staggerTime;

	[Input(name = "staggerAccel", allowMultiple = false), ShowAsDrawer]
	public System.Single staggerAccel;

	[Input(name = "minTime", allowMultiple = false), ShowAsDrawer]
	public System.Single minTime;

	[Input(name = "maxTime", allowMultiple = false), ShowAsDrawer]
	public System.Single maxTime;

}

 [System.Serializable, NodeMenuItem("Hyperchain/DropInstant")]
public class DropInstantNode : HCFlowNode
{
	public override string commandName => "DropInstant";

	public override string name => "DropInstant";

	[Input(name = "poolName", allowMultiple = false), ShowAsDrawer]
	public System.String poolName;

	[Input(name = "count", allowMultiple = false), ShowAsDrawer]
	public System.Int32 count;

}

 [System.Serializable, NodeMenuItem("Hyperchain/GotoStackByID")]
public class GotoStackByIDNode : HCFlowNode
{
	public override string commandName => "GotoStackByID";

	public override string name => "GotoStackByID";

	[Input(name = "id", allowMultiple = false), ShowAsDrawer]
	public System.String id;

}

 [System.Serializable, NodeMenuItem("Hyperchain/DoParticles")]
public class DoParticlesNode : HCFlowNode
{
	public override string commandName => "DoParticles";

	public override string name => "DoParticles";

	[Input(name = "particleType", allowMultiple = false), ShowAsDrawer]
	public ParticleType particleType;

}

 [System.Serializable, NodeMenuItem("Hyperchain/DropOnDeath")]
public class DropOnDeathNode : HCFlowNode
{
	public override string commandName => "DropOnDeath";

	public override string name => "DropOnDeath";

	[Input(name = "poolName", allowMultiple = false), ShowAsDrawer]
	public System.String poolName;

	[Input(name = "count", allowMultiple = false), ShowAsDrawer]
	public System.Int32 count;

}

 [System.Serializable, NodeMenuItem("Hyperchain/SetPositionVector")]
public class SetPositionVectorNode : HCFlowNode
{
	public override string commandName => "SetPositionVector";

	public override string name => "SetPositionVector";

	[Input(name = "pos", allowMultiple = false), ShowAsDrawer]
	public UnityEngine.Vector2 pos;

}

 [System.Serializable, NodeMenuItem("Hyperchain/SpawnOne")]
public class SpawnOneNode : HCFlowSplitNode
{
	public override string commandName => "SpawnOne";

	public override string name => "SpawnOne";

	[Input(name = "eType", allowMultiple = false), ShowAsDrawer]
	public EntityType eType;

	[Input(name = "in_newStackIndex", allowMultiple = false), ShowAsDrawer]
	public System.Int32 in_newStackIndex;

}

 [System.Serializable, NodeMenuItem("Hyperchain/SetVisible")]
public class SetVisibleNode : HCFlowNode
{
	public override string commandName => "SetVisible";

	public override string name => "SetVisible";

	[Input(name = "visible", allowMultiple = false), ShowAsDrawer]
	public System.Boolean visible;

}

 [System.Serializable, NodeMenuItem("Hyperchain/SetMovementDirection")]
public class SetMovementDirectionNode : HCFlowNode
{
	public override string commandName => "SetMovementDirection";

	public override string name => "SetMovementDirection";

	[Input(name = "value", allowMultiple = false), ShowAsDrawer]
	public System.Single value;

}

 [System.Serializable, NodeMenuItem("Hyperchain/SetCollideable")]
public class SetCollideableNode : HCFlowNode
{
	public override string commandName => "SetCollideable";

	public override string name => "SetCollideable";

	[Input(name = "colliderOn", allowMultiple = false), ShowAsDrawer]
	public System.Boolean colliderOn;

}

 [System.Serializable, NodeMenuItem("Hyperchain/SetSortingOrder")]
public class SetSortingOrderNode : HCFlowNode
{
	public override string commandName => "SetSortingOrder";

	public override string name => "SetSortingOrder";

	[Input(name = "sortingOrder", allowMultiple = false), ShowAsDrawer]
	public System.Int32 sortingOrder;

}

