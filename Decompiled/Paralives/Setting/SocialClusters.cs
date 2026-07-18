using UnityEngine;

namespace Setting;

public class SocialClusters : SettingBase
{
	public SocialClustersUnit[] SocialClustersUnits;

	public SocialForm[] SocialForms;

	public PostureScorings[] AllPostureScorings;

	[Header("Social Cluster Formation")]
	[SettingItemReference(typeof(Actions), "AllActions", true)]
	public ulong WaitUntilSocialClusterIsFormedAction;

	[SettingItemReference(typeof(Actions), "AllActions", true)]
	[Tooltip("The action that will be played by the characters when they are waiting for the others to finish their action.")]
	public ulong WaitForOthersHangoutAction;

	[SettingItemReference(typeof(Actions), "AllActions", true)]
	[Tooltip("The action that will be played by the characters when they are waiting for the others to finish their action in a social Activity.")]
	public ulong WaitForOthersHangoutActionForActivity;

	[Header("Grid")]
	[Tooltip("The distance between points in the grid")]
	[Min(0.1f)]
	public float GridDistanceBetweenPoints;

	[Min(0f)]
	public float GridPointDistanceVariation;

	[Header("Room Polygon")]
	[Tooltip("The Maximum distance that is considered to be inside the room polygon.")]
	[Min(0.1f)]
	public float RoomPolygonRaycastDistance = 4f;

	[Tooltip("The number of raycasts used to create the room polygon. The higher the value, the more accurate the room polygon will be. The lower the value, the less accurate the room polygon will be. ")]
	[Min(3f)]
	public int RoomPolygonRaycastCount = 24;

	[SettingItemReference(typeof(Actions), "AllPostures", true)]
	public ulong StandingPosture;

	[Range(0f, 360f)]
	[Tooltip("The angle of the arc in which the character can look when sitting.")]
	public float SittingLookingAngleFreedomDegree;

	[Header("References")]
	[SettingItemReference(typeof(SocialClusters), "SocialClustersUnits", true)]
	public ulong GetPositionForCharactersRule;

	[Header("Debug")]
	[Dangerous(true, 0f)]
	public bool EnableSocialClusterDebug;

	[Dangerous(true, 0f)]
	public bool EnableDebugSphereClickInfo;

	public SocialClustersUnit GetSocialClustersUnitByGUID(ulong guid)
	{
		SocialClustersUnit[] socialClustersUnits = SocialClustersUnits;
		foreach (SocialClustersUnit socialClustersUnit in socialClustersUnits)
		{
			if (socialClustersUnit.GUID == guid)
			{
				return socialClustersUnit;
			}
		}
		return null;
	}

	public SocialForm GetSocialFormByGUID(ulong guid)
	{
		SocialForm[] socialForms = SocialForms;
		foreach (SocialForm socialForm in socialForms)
		{
			if (socialForm.GUID == guid)
			{
				return socialForm;
			}
		}
		return null;
	}

	public PostureScorings GetPostureScoringsByGUID(ulong postureScorings)
	{
		PostureScorings[] allPostureScorings = AllPostureScorings;
		foreach (PostureScorings postureScorings2 in allPostureScorings)
		{
			if (postureScorings2.GUID == postureScorings)
			{
				return postureScorings2;
			}
		}
		return null;
	}
}
