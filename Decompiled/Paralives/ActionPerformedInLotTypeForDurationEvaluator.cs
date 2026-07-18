using Setting;
using UnityEngine;

public class ActionPerformedInLotTypeForDurationEvaluator : ContextEvaluator
{
	public override (bool evaluatesTrue, float progress) EvaluateSince(ContextRequirement requirement, ContextData data)
	{
		AssetCharacter character = _assetManager.GetCharacter(data.CharacterGUID);
		float num = 0f;
		for (int num2 = character.Data.MemoryLogSaveData.Count - 1; num2 >= 0; num2--)
		{
			if (character.Data.OnLotPerimeterZone == null || character.Data.OnLotPerimeterZone.GetLotTypeGUID() != requirement.LotType)
			{
				return (evaluatesTrue: false, progress: 0f);
			}
			AssetCharacterMemoryLogSaveData assetCharacterMemoryLogSaveData = character.Data.MemoryLogSaveData[num2];
			if (assetCharacterMemoryLogSaveData.StartTime < data.TimeSince)
			{
				break;
			}
			if (assetCharacterMemoryLogSaveData.MemoryLogType == MemoryLogType.Action && assetCharacterMemoryLogSaveData.Data.ActionGUID == requirement.RecentAction)
			{
				assetCharacterMemoryLogSaveData.FlagTime = ParaTime.TotalMinutes;
				num += assetCharacterMemoryLogSaveData.EndTime - assetCharacterMemoryLogSaveData.StartTime;
			}
		}
		num = Mathf.Min(num, ParaTime.TotalMinutes - data.TimeSince);
		float item = num / requirement.Value;
		return (evaluatesTrue: ComparaisonService.Compare(requirement.Rule, num, requirement.Value), progress: item);
	}

	public override string GetControlPanelDisplayName(ContextRequirement requirement)
	{
		LotType lotTypeByGUID = Settings.Get<LotTypes>().GetLotTypeByGUID(requirement.LotType);
		string text = ((lotTypeByGUID != null) ? lotTypeByGUID.DisplayName : "[LOT TYPE]");
		if (requirement.RecentAction == 0L)
		{
			return $"Performing [action] for {requirement.Rule} {requirement.Value} mins in {text}";
		}
		ActionUnit actionByGUID = Settings.Get<Actions>().GetActionByGUID(requirement.RecentAction);
		return $"Performing {actionByGUID.DisplayName} for {requirement.Rule} {requirement.Value} mins in {text}";
	}
}
