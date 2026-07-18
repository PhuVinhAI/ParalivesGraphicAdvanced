using Setting;

public class InteractionOfGroupPerformedNumberOfTimesEvaluator : ContextEvaluator
{
	public override (bool evaluatesTrue, float progress) EvaluateSince(ContextRequirement requirement, ContextData data)
	{
		if (!ControlPanelDataProvided(requirement.InteractionGroup))
		{
			return (evaluatesTrue: false, progress: 0f);
		}
		Items items = Settings.Get<Items>();
		Interactions interactions = Settings.Get<Interactions>();
		BuildModeCatalogTags buildModeCatalogTags = Settings.Get<BuildModeCatalogTags>();
		int num = 0;
		AssetCharacter character = _assetManager.GetCharacter(data.CharacterGUID);
		for (int num2 = character.Data.MemoryLogSaveData.Count - 1; num2 >= 0; num2--)
		{
			AssetCharacterMemoryLogSaveData assetCharacterMemoryLogSaveData = character.Data.MemoryLogSaveData[num2];
			if (assetCharacterMemoryLogSaveData.StartTime < data.TimeSince)
			{
				break;
			}
			if (assetCharacterMemoryLogSaveData.MemoryLogType != MemoryLogType.Interaction)
			{
				continue;
			}
			InteractionGroup interactionGroupByGUID = interactions.GetInteractionGroupByGUID(requirement.InteractionGroup);
			if (interactionGroupByGUID == null)
			{
				return (evaluatesTrue: false, progress: 0f);
			}
			if (requirement.TargettingSpecificItemTag && assetCharacterMemoryLogSaveData.Data.ItemInstanceID != 0)
			{
				bool flag = false;
				ItemObjectRoot itemByInstanceID = ItemManager.Instance.GetItemByInstanceID(assetCharacterMemoryLogSaveData.Data.ItemInstanceID);
				if (itemByInstanceID == null)
				{
					continue;
				}
				CatalogueItem itemByGUID = items.GetItemByGUID(itemByInstanceID.CatalogueGUID);
				if (itemByGUID != null && itemByGUID.Tag != null && itemByGUID.Tag.Length != 0 && buildModeCatalogTags.CompareTagToTags(requirement.CatalogueItemTag, itemByGUID.Tag))
				{
					flag = true;
				}
				if (!flag)
				{
					continue;
				}
			}
			InteractionGroupItem[] childrenInteractionAndGroups = interactionGroupByGUID.ChildrenInteractionAndGroups;
			foreach (InteractionGroupItem interactionGroupItem in childrenInteractionAndGroups)
			{
				if (interactionGroupItem.Type == InteractionItemType.Interaction && interactionGroupItem.Interaction == assetCharacterMemoryLogSaveData.Data.InteractionGUID)
				{
					num++;
					assetCharacterMemoryLogSaveData.FlagTime = ParaTime.TotalMinutes;
				}
			}
		}
		float item = (float)num / requirement.Value;
		return (evaluatesTrue: ComparaisonService.Compare(requirement.Rule, num, requirement.Value), progress: item);
	}
}
