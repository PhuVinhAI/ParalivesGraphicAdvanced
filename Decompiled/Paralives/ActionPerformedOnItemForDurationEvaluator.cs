using Setting;
using UnityEngine;

public class ActionPerformedOnItemForDurationEvaluator : ContextEvaluator
{
	public override (bool evaluatesTrue, float progress) EvaluateSince(ContextRequirement requirement, ContextData data)
	{
		if (!ControlPanelDataProvided(requirement.CatalogueItem))
		{
			return (evaluatesTrue: false, progress: 0f);
		}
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
				ItemObjectRoot itemByInstanceID = ItemManager.Instance.GetItemByInstanceID(assetCharacterMemoryLogSaveData.Data.ItemInstanceID);
				if (!(itemByInstanceID == null) && itemByInstanceID.CatalogueGUID == requirement.CatalogueItem)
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
		CatalogueItem itemByGUID = Settings.Get<Items>().GetItemByGUID(requirement.CatalogueItem);
		if (itemByGUID == null)
		{
			return $"Action performed on [ITEM] for {requirement.Rule} {requirement.Value} minutes";
		}
		return $"Action performed on {itemByGUID.DisplayName} for {requirement.Rule} {requirement.Value} minutes";
	}
}
