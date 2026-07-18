using UnityEngine;

namespace Setting;

public class CharacterLocomotion : SettingBase
{
	[Header("General Pathfinding Settings")]
	[Tooltip("If the distance to the target is greater than this value, the character will use waypoints for pathfinding, if failing to find a path directly.")]
	public float MinDistanceToUseWaypointsWhenPathfindingFails = 20f;

	[Header("Pathfinding Smoothing")]
	[Tooltip("When the Para gets that close to their next point they will start smoothing their path towards the point after that")]
	public float DistanceToSmooth = 0.5f;

	[Tooltip("How long can the smoothing last")]
	public float SmoothDuration = 1f;

	[Tooltip("The distance a Para must be to a point on the Pathfinding Path to continue to another point")]
	public float DistanceToNextPoint = 0.1f;

	public float MinimumDistanceToUseEndTurnAnimations = 0.6f;

	public float MinimumDistanceToUseStartTurnAnimations = 0.2f;

	[Header("Pathfinding Obstacles")]
	public float FloorObstaclesMinimumHeight;

	public float WallObstaclesMinimumDepth;

	public float CeilingObstaclesMinimumHeight;

	[Header("NavMeshLinks - Door")]
	[SettingItemReference(typeof(BuildModeCatalogTags), "Tags", true)]
	public ulong DoorTag;

	public float DoorCloseWaitTime = 0.5f;

	[SettingItemReference(typeof(Actions), "AllActions", true)]
	public ulong WaitAction;

	[Header("Items")]
	public float DistanceForPathFindingToItem = 1f;

	[Tooltip("Amount of points considered in the radius of the item. Max: 360")]
	public int SamplesRadiusCountForItem = 8;

	[Header("NavMeshLinks - Stair")]
	[SettingItemReference(typeof(Actions), "AllActions", true)]
	public ulong WalkUpStair;

	[SettingItemReference(typeof(Actions), "AllActions", true)]
	public ulong WalkDownStair;

	public float StairDepth = 0.25f;

	public float StairHeight = 0.2f;

	public float StairOffset = 0.127f;

	public float StairsSmallCharacterYOffset = 0.04f;

	public float StairsTallCharacterYOffset = -0.02f;

	[Tooltip("Condition for a character to end up looking backward when going down stairs. Used for toddlers.")]
	public ContextRequirement StairsGoingDownBackwardContextRequirement;

	[Tooltip("Condition for a character to be able to use the stairs. Used for babies.")]
	public ContextRequirement CanUseStairsContextRequirement;

	[Header("NavMeshLinks - Ladder")]
	public float DistanceFromLadderBottom;

	public float DistanceFromLadderTop;

	[SettingItemReference(typeof(Actions), "AllActions", true)]
	public ulong GrabLadderFromBottomAction;

	[SettingItemReference(typeof(Actions), "AllActions", true)]
	public ulong GrabLadderFromTopAction;

	[SettingItemReference(typeof(Actions), "AllActions", true)]
	public ulong ClimbLadderAction;

	[SettingItemReference(typeof(Actions), "AllActions", true)]
	public ulong DismountLadderFromBottomAction;

	[SettingItemReference(typeof(Actions), "AllActions", true)]
	public ulong DismountLadderFromTopAction;

	[Header("NavMeshLinks - Plateforms")]
	[Tooltip("The max distance from the edge of the plateform down to the ground or the next plateform")]
	public int MaxHeightStepsDownForLocomotion = 3;

	[Tooltip("The min distance from the edge of the plateform (A) to the plateform above (B) to be able to walk down from plateform (A) down")]
	public int MinHeightStepsUpForLocomotion = 8;

	[Header("Path Line")]
	public float PathLineWidthForSelectedCharacters = 0.06f;

	public float PathLineWidthForOtherCharacters = 0.04f;

	public float PathLineYOffsetForSelectedCharacter = 0.1f;

	public float PathLineYOffsetForOtherCharacter = 0.06f;

	public CharacterPathLineVisiblity PathLineVisibility = CharacterPathLineVisiblity.OnlyWhenSelected;

	[Header("FindRandomPositionInLot")]
	[Tooltip("Maximum number of tries to find a random position in the lot zones.")]
	public float FindRandomPositionInLotMaxTryInZones = 5f;

	[Tooltip("Distance away from the door to try to find a random position.")]
	public float FindRandomPositionInLotDoorDistance = 2f;

	[Tooltip("Radius around the door to try to find a random position.")]
	public float FindRandomPositionInLotDoorRadius = 1.75f;

	[Tooltip("Distance away from the front segment in the lot perimeter to try to find a random position.")]
	public float FindRandomPositionInLotFrontSegmentDistance = 2f;

	[Header("NavMesh Area Costs")]
	[Tooltip("The cost multiplier for the floor navmesh area. A higher number makes the NPC less likely to choose paths that go through floor areas, which can help prevent them from passing through houses when trying to navigate around them.")]
	public float InsideFloorNavmeshAreaCostForNPCS = 2f;

	[Tooltip("The cost multiplier for the floor navmesh area. A higher number makes the player less likely to choose paths that go through floor areas, which can help prevent them from passing through houses when trying to navigate around them.")]
	public float InsideFloorNavmeshAreaCostForPlayers = 1f;

	[Header("Debug")]
	public bool DebugShowFullCharacterPath;

	public bool UpdateNavmeshOnlyWhenInLiveMode = true;

	public bool DebugBreakGameOnPathfindingFailure;

	public bool ZoomOnCharacterWhenPathfindingFails = true;

	[Header("NPC Walk Pathfinding")]
	public bool AlwaysUseWaypointNpcWalk;

	[VisibilityBasedOnBoolField("AlwaysUseWaypointNpcWalk", false)]
	public bool NeverUseWaypointNpcWalk;
}
