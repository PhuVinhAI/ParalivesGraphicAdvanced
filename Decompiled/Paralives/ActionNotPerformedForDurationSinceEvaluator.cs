using Setting;
using UnityEngine;

public class ActionNotPerformedForDurationSinceEvaluator : ContextEvaluator
{
	public override (bool evaluatesTrue, float progress) EvaluateSince(ContextRequirement requirement, ContextData data)
	{
		if (!ControlPanelDataProvided(requirement.RecentAction))
		{
			return (evaluatesTrue: false, progress: 0f);
		}
		Items items = Settings.Get<Items>();
		float a = ParaTime.TotalMinutes - data.TimeSince;
		AssetCharacter character = _assetManager.GetCharacter(data.CharacterGUID);
		for (int num = character.Data.MemoryLogSaveData.Count - 1; num >= 0; num--)
		{
			AssetCharacterMemoryLogSaveData assetCharacterMemoryLogSaveData = character.Data.MemoryLogSaveData[num];
			if (assetCharacterMemoryLogSaveData.StartTime < data.TimeSince)
			{
				break;
			}
			if (assetCharacterMemoryLogSaveData.MemoryLogType != MemoryLogType.Action || assetCharacterMemoryLogSaveData.Data.ActionGUID != requirement.RecentAction)
			{
				continue;
			}
			if (requirement.TargettingSpecificItemTag && assetCharacterMemoryLogSaveData.Data.ItemInstanceID != 0)
			{
				bool flag = false;
				CatalogueItem itemByGUID = items.GetItemByGUID(ItemManager.Instance.GetItemByInstanceID(assetCharacterMemoryLogSaveData.Data.ItemInstanceID).CatalogueGUID);
				if (itemByGUID != null && itemByGUID.Tag != null && itemByGUID.Tag.Length != 0)
				{
					UlongAndGuid[] tag = itemByGUID.Tag;
					for (int i = 0; i < tag.Length; i++)
					{
						if (tag[i] == requirement.CatalogueItemTag)
						{
							flag = true;
						}
					}
				}
				if (!flag)
				{
					continue;
				}
			}
			assetCharacterMemoryLogSaveData.FlagTime = ParaTime.TotalMinutes;
			a = ParaTime.TotalMinutes - assetCharacterMemoryLogSaveData.EndTime;
			break;
		}
		a = Mathf.Min(a, ParaTime.TotalMinutes - data.TimeSince);
		float item = a / requirement.Value;
		return (evaluatesTrue: ComparaisonService.Compare(requirement.Rule, a, requirement.Value), progress: item);
	}

	public override string GetControlPanelDisplayName(ContextRequirement requirement)
	{
		string text = "";
		if (requirement.TargettingSpecificItemTag)
		{
			if (requirement.CatalogueItemTag == 0L)
			{
				text = " on items of tag [undefined]";
			}
			else
			{
				BuildModeCatalogTag tagByGUID = Settings.Get<BuildModeCatalogTags>().GetTagByGUID(requirement.CatalogueItemTag);
				text = ((tagByGUID != null) ? (" on items of tag [" + tagByGUID.DisplayName + "]") : " on items of tag [NULL]");
			}
		}
		if (requirement.RecentAction == 0L)
		{
			return $"Action [None Set] has NOT been performed for {requirement.Rule} {FormatService.GetElapsedTimeFromMinutes(requirement.Value)}{text}";
		}
		ActionUnit actionByGUID = Settings.Get<Actions>().GetActionByGUID(requirement.RecentAction);
		if (actionByGUID == null)
		{
			return $"Action [NULL] has NOT been performed for {requirement.Rule} {FormatService.GetElapsedTimeFromMinutes(requirement.Value)}{text}";
		}
		return $"Action [{actionByGUID.DisplayName}] has NOT been performed for {requirement.Rule} {FormatService.GetElapsedTimeFromMinutes(requirement.Value)}{text}";
	}
}
