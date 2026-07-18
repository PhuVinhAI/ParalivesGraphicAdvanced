using Setting;
using UnityEngine;

public class ActionPerformedAloneForDurationSinceEvaluator : ContextEvaluator
{
	public override bool Evaluate(ContextRequirement requirement, ContextData data)
	{
		if (!ControlPanelDataProvided(requirement.RecentAction))
		{
			return false;
		}
		SocialGroup socialGroupByGUID = SocialGroupManager.Instance.GetSocialGroupByGUID(data.SocialGroupGUID);
		if (socialGroupByGUID != null && socialGroupByGUID.CharactersInGroup.Count > 1)
		{
			return false;
		}
		AssetCharacter character = _assetManager.GetCharacter(data.CharacterGUID);
		float num = ParaTime.TotalMinutes - requirement.TimePeriodSinceInMinutes;
		float a = 0f;
		for (int num2 = character.Data.MemoryLogSaveData.Count - 1; num2 >= 0; num2--)
		{
			AssetCharacterMemoryLogSaveData assetCharacterMemoryLogSaveData = character.Data.MemoryLogSaveData[num2];
			if (assetCharacterMemoryLogSaveData.MemoryLogType == MemoryLogType.Action && !assetCharacterMemoryLogSaveData.WasCancelled && assetCharacterMemoryLogSaveData.Data.ActionGUID == requirement.RecentAction && assetCharacterMemoryLogSaveData.EndTime > num)
			{
				a = assetCharacterMemoryLogSaveData.EndTime - Mathf.Max(num, assetCharacterMemoryLogSaveData.StartTime);
				break;
			}
		}
		a = Mathf.Min(a, requirement.TimePeriodSinceInMinutes);
		return ComparaisonService.Compare(requirement.Rule, a, requirement.Value);
	}

	public override (bool evaluatesTrue, float progress) EvaluateSince(ContextRequirement requirement, ContextData data)
	{
		if (!ControlPanelDataProvided(requirement.RecentAction))
		{
			return (evaluatesTrue: false, progress: 0f);
		}
		SocialGroup socialGroupByGUID = SocialGroupManager.Instance.GetSocialGroupByGUID(data.SocialGroupGUID);
		if (socialGroupByGUID != null && socialGroupByGUID.CharactersInGroup.Count > 1)
		{
			return (evaluatesTrue: false, progress: 0f);
		}
		AssetCharacter character = _assetManager.GetCharacter(data.CharacterGUID);
		float num = 0f;
		for (int num2 = character.Data.MemoryLogSaveData.Count - 1; num2 >= 0; num2--)
		{
			AssetCharacterMemoryLogSaveData assetCharacterMemoryLogSaveData = character.Data.MemoryLogSaveData[num2];
			if (assetCharacterMemoryLogSaveData.MemoryLogType == MemoryLogType.Action && !assetCharacterMemoryLogSaveData.WasCancelled && assetCharacterMemoryLogSaveData.Data.ActionGUID == requirement.RecentAction)
			{
				float num3 = assetCharacterMemoryLogSaveData.EndTime - Mathf.Max(data.TimeSince, assetCharacterMemoryLogSaveData.StartTime);
				if (num3 > 0f)
				{
					num += num3;
					assetCharacterMemoryLogSaveData.FlagTime = ParaTime.TimeMultiplier;
				}
			}
		}
		num = Mathf.Min(num, ParaTime.TotalMinutes - data.TimeSince);
		float item = num / requirement.Value;
		return (evaluatesTrue: ComparaisonService.Compare(requirement.Rule, num, requirement.Value), progress: item);
	}

	public override string GetControlPanelDisplayName(ContextRequirement requirement)
	{
		if (requirement.RecentAction == 0L)
		{
			return $"Action [None Set] has been performed alone for {requirement.Rule} {requirement.Value} minutes in the last {requirement.TimePeriodSinceInMinutes} minutes";
		}
		ActionUnit actionByGUID = Settings.Get<Actions>().GetActionByGUID(requirement.RecentAction);
		if (actionByGUID == null)
		{
			return $"Action [NULL] has been performed alone for {requirement.Rule} {requirement.Value} minutes in the last {requirement.TimePeriodSinceInMinutes} minutes";
		}
		return $"Action [{actionByGUID.DisplayName}] has been performed alone for {requirement.Rule} {requirement.Value} minutes in the last {requirement.TimePeriodSinceInMinutes} minutes";
	}
}
