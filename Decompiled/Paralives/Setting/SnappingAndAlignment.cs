using UnityEngine;

namespace Setting;

public class SnappingAndAlignment : SettingBase
{
	[Header("Rotation")]
	[Tooltip("How many screen space pixels the mouse must move before we consider to be in a rotation")]
	public float MouseDragRotateDistanceTreshold;

	[Tooltip("How many degrees of difference an item must be rotated with the hotkeys before we apply an extra rotation on it.")]
	public float AlignmentDifferenceTreshold = 2f;

	[Tooltip("How many degrees an item rotates when the player presses . and , (default hotkeys)")]
	[Slider(1f, 360f)]
	[Round(0)]
	public float SmallItemRotation = 45f;

	[Tooltip("How many degrees an item rotates when the player presses Z (default hotkey)")]
	[Slider(1f, 360f)]
	[Round(0)]
	public float BigItemRotation = 90f;

	[Tooltip("The treshold in angles where an item in rotation will snap to the rotation aligned to a wall")]
	public float TresholdForWallAlignmentRotation = 10f;

	[Tooltip("The distance to walls on the terrain where an item will snap to while rotating")]
	public float TerrainItemsRotationDistance = 3f;

	[Header("Alignment")]
	[Tooltip("The distance between item sides and alignment lines before they are considered")]
	public float AlignmentDistance;

	[Header("Snap")]
	[Tooltip("The maximum distance at which an item will snap to other items")]
	public float SnapDistanceWithOtherItems = 0.15f;

	[Tooltip("The maximum distance at which an item will snap to walls")]
	public float SnapDistanceWithWalls = 0.3f;

	[Tooltip("The maximum angle at which an item will consider another item or a wall to be a valid snap")]
	public float SnapMaximumAngle = 45f;

	[Tooltip("In order to snap items, we do not only consider their four corners, but many points alongside the most promising side too. A smaller number means more points, which might impact performance")]
	public float SnapPointsInterval;

	[Tooltip("The distance at which an item will snap, if the item placing it on has a slot, to that slot")]
	public float SnapDistanceWithPlacementSlots = 0.2f;

	[Header("Offset")]
	[Tooltip("The distance at which the item in offset will snap back to its original height")]
	public float OffsetSnappingDistance;

	[Header("Scaling")]
	[Tooltip("The threshold at which scaling an item will snap it back to its original scale")]
	public float ScalingSnapDistance;

	[Header("Snap Profiles and Layers")]
	public ItemPlacementProfile DefaultSnapProfile;

	public BuildModeItemLayer[] SnapAlignmentLayers;

	public BuildModeItemLayer GetLayerByGUID(ulong guid)
	{
		BuildModeItemLayer[] snapAlignmentLayers = SnapAlignmentLayers;
		foreach (BuildModeItemLayer buildModeItemLayer in snapAlignmentLayers)
		{
			if (buildModeItemLayer.GUID == guid)
			{
				return buildModeItemLayer;
			}
		}
		return null;
	}
}
