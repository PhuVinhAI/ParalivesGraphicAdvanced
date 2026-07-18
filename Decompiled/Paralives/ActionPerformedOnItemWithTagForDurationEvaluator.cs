using Setting;
using UnityEngine;

public class ActionPerformedOnItemWithTagForDurationEvaluator : ContextEvaluator
{
	public override (bool evaluatesTrue, float progress) EvaluateSince(ContextRequirement requirement, ContextData data)
	{
		if (!ControlPanelDataProvided(requirement.CatalogueItemTag))
		{
			return (evaluatesTrue: false, progress: 0f);
		}
		Items items = Settings.Get<Items>();
		AssetCharacter character = _assetManager.GetCharacter(data.CharacterGUID);
		float num = 0f;
		for (int num2 = character.Data.MemoryLogSaveData.Count - 1; num2 >= 0; num2--)
		{
			AssetCharacterMemoryLogSaveData assetCharacterMemoryLogSaveData = character.Data.MemoryLogSaveData[num2];
			if (assetCharacterMemoryLogSaveData.StartTime < data.TimeSince)
			{
				break;
			}
			if (assetCharacterMemoryLogSaveData.MemoryLogType == MemoryLogType.Action && !assetCharacterMemoryLogSaveData.WasCancelled)
			{
				CatalogueItem itemByGUID = items.GetItemByGUID(assetCharacterMemoryLogSaveData.Data.ItemGUID);
				if (itemByGUID != null && itemByGUID.Tag.Contains(requirement.CatalogueItemTag))
				{
					float num3 = assetCharacterMemoryLogSaveData.EndTime - Mathf.Max(data.TimeSince, assetCharacterMemoryLogSaveData.StartTime);
					if (num3 > 0f)
					{
						num += num3;
						assetCharacterMemoryLogSaveData.FlagTime = ParaTime.TimeMultiplier;
					}
				}
			}
		}
		num = Mathf.Min(num, ParaTime.TotalMinutes - data.TimeSince);
		float item = num / requirement.Value;
		return (evaluatesTrue: ComparaisonService.Compare(requirement.Rule, num, requirement.Value), progress: item);
	}

	public override string GetControlPanelDisplayName(ContextRequirement requirement)
	{
		BuildModeCatalogTag tagByGUID = Settings.Get<BuildModeCatalogTags>().GetTagByGUID(requirement.CatalogueItemTag);
		if (tagByGUID == null)
		{
			return $"Action performed on item with [TAG] for {requirement.Rule} {requirement.Value} minutes";
		}
		return $"Action performed on item with Tag {tagByGUID.DisplayName} for {requirement.Rule} {requirement.Value} minutes";
	}
}
