using UnityEngine;

namespace Setting;

[ClassGUID("GUID", "DisplayName", "")]
public class SocialClustersUnit
{
	public ulong GUID;

	public string DisplayName;

	[SettingItemReference(typeof(SocialClusters), "SocialForms", true)]
	public ulong SocialForm;

	[Header("Position Scoring on Social Target")]
	public ArcConstraint[] SocialTargetArcConstraints;

	public bool IfPositionIsOutsideAllArcConstraintsMakeItInvalid = true;

	public bool IfPositionCantLookAtTargetMakeItInvalid = true;

	public float CanLookAtSocialTargetScore = 1f;

	[Header("Position Scoring for Posture")]
	[SettingItemReference(typeof(SocialClusters), "AllPostureScorings", true)]
	public ulong PostureScorings;

	public float PostureChangeScoreMalus;

	[Header("Position Scoring from Distance")]
	public GaussianParameters DistanceToMoveToPosition;

	public GaussianParameters PlacementProximityMalus;

	[Header("Position Scoring from Room")]
	public float InsideOfRoomPolygonScoreBonus = 100f;

	public float RoomBlobScore = 10f;

	[Header("Position Scoring Other")]
	public float KeepPreviousPositionScoreBonus;

	[Tooltip("A random score variation that is added to the final score of each position to add some randomness to the selection. 0 will mean no variation.")]
	public float RandomPositionScoreVariation;
}
