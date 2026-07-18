using Setting;

public class HasSoldItemsForValueEvaluator : ContextEvaluator
{
	public override (bool evaluatesTrue, float progress) EvaluateSince(ContextRequirement requirement, ContextData data)
	{
		if (data.CharacterGUID == 0L)
		{
			return (evaluatesTrue: false, progress: 0f);
		}
		Skins skins = Settings.Get<Skins>();
		Items items = Settings.Get<Items>();
		_ = ItemManager.Instance;
		AssetCharacter character = _assetManager.GetCharacter(data.CharacterGUID);
		float num = 0f;
		for (int num2 = character.Data.MemoryLogSaveData.Count - 1; num2 >= 0; num2--)
		{
			AssetCharacterMemoryLogSaveData assetCharacterMemoryLogSaveData = character.Data.MemoryLogSaveData[num2];
			if (assetCharacterMemoryLogSaveData.StartTime < data.TimeSince)
			{
				break;
			}
			if (assetCharacterMemoryLogSaveData.MemoryLogType != MemoryLogType.LotItemSold || (requirement.CatalogueItem != 0L && assetCharacterMemoryLogSaveData.Data.ItemGUID != requirement.CatalogueItem))
			{
				continue;
			}
			CatalogueItem itemByGUID = items.GetItemByGUID(assetCharacterMemoryLogSaveData.Data.ItemGUID);
			if (itemByGUID == null || (requirement.CatalogueItemTag != 0L && !itemByGUID.Tag.Contains(requirement.CatalogueItemTag)) || (requirement.TargettingSpecificItemSkin && assetCharacterMemoryLogSaveData.Data.ItemSkinGUID != requirement.ItemSkin))
			{
				continue;
			}
			if (requirement.TargettingSpecificItemSkinProperty)
			{
				Skin skinByGUID = skins.GetSkinByGUID(assetCharacterMemoryLogSaveData.Data.ItemSkinGUID);
				if (skinByGUID == null || skinByGUID.GetProperty(requirement.SkinPropertyTag) == null)
				{
					continue;
				}
			}
			assetCharacterMemoryLogSaveData.FlagTime = ParaTime.TotalMinutes;
			num += assetCharacterMemoryLogSaveData.Data.Value;
		}
		return (evaluatesTrue: ComparaisonService.Compare(requirement.Rule, num, requirement.Value), progress: num / requirement.Value);
	}

	public override string GetControlPanelDisplayName(ContextRequirement requirement)
	{
		if (requirement.CatalogueItem != 0L)
		{
			CatalogueItem itemByGUID = Settings.Get<Items>().GetItemByGUID(requirement.CatalogueItem);
			if (itemByGUID == null)
			{
				return "Has sold [null]";
			}
			return $"Has sold {itemByGUID.DisplayName} for a total of {requirement.Rule} {requirement.Value}$";
		}
		if (requirement.ItemSkin != 0L)
		{
			Skin skinByGUID = Settings.Get<Skins>().GetSkinByGUID(requirement.ItemSkin);
			if (skinByGUID == null)
			{
				return "Has sold items of type [null]";
			}
			return $"Has sold items of type {skinByGUID.DisplayName} for a total of {requirement.Rule} {requirement.Value}$";
		}
		if (requirement.CatalogueItemTag != 0L)
		{
			BuildModeCatalogTag tagByGUID = Settings.Get<BuildModeCatalogTags>().GetTagByGUID(requirement.CatalogueItemTag);
			if (tagByGUID == null)
			{
				return "Has sold items with tag [null]";
			}
			return $"Has sold items with tag {tagByGUID.DisplayName} for a total of {requirement.Rule} {requirement.Value}$";
		}
		return $"Has sold items for a total of {requirement.Rule} {requirement.Value}$";
	}
}
