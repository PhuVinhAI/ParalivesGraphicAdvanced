using UnityEngine;

namespace Setting;

public class LifeStages : SettingBase
{
	public LifeStage[] AllLifeStages;

	public LifeStageDuration[] AllLifeStageDurations;

	public float DefaultDurationMultiplier = 1f;

	[SettingItemReference(typeof(Notifications), "AllNotifications", true)]
	public ulong NotificationLifestageUp;

	[Header("References")]
	[SettingItemReference(typeof(LifeStages), "AllLifeStages", true)]
	public ulong TeenLifeStage;

	[Header("Debug")]
	public bool ActivateDebugLifeStageDuration;

	[VisibilityBasedOnBoolField("ActivateDebugLifeStageDuration", true)]
	[Minutes(true)]
	public float DebugLifeStageDurationInMinutes;

	public LifeStage GetLifeStageByGUID(ulong lifestageGUID)
	{
		LifeStage[] allLifeStages = AllLifeStages;
		foreach (LifeStage lifeStage in allLifeStages)
		{
			if (lifeStage.GUID == lifestageGUID)
			{
				return lifeStage;
			}
		}
		return null;
	}

	public LifeStageDuration GetLifeStageDurationByGUID(ulong lifestageDurationGUID)
	{
		LifeStageDuration[] allLifeStageDurations = AllLifeStageDurations;
		foreach (LifeStageDuration lifeStageDuration in allLifeStageDurations)
		{
			if (lifeStageDuration.GUID == lifestageDurationGUID)
			{
				return lifeStageDuration;
			}
		}
		return null;
	}
}
