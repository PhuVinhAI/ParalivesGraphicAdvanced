using System.Collections.Generic;
using Setting;

public class ItemBoughtToNumberEvaluator : ContextEvaluator
{
	public override (bool evaluatesTrue, float progress) EvaluateSince(ContextRequirement requirement, ContextData data)
	{
		if (HouseholdManager.Instance.CurrentPlayerHouseholdLots == null)
		{
			return (evaluatesTrue: false, progress: 0f);
		}
		Items items = Settings.Get<Items>();
		List<int> list = new List<int>();
		foreach (ItemObjectRoot itemsInOwnLot in ItemManager.Instance.GetItemsInOwnLots())
		{
			if (itemsInOwnLot == null || !itemsInOwnLot.isActiveAndEnabled)
			{
				continue;
			}
			if (requirement.CatalogueItemTag != 0L)
			{
				CatalogueItem itemByGUID = items.GetItemByGUID(itemsInOwnLot.CatalogueGUID);
				if (itemByGUID == null)
				{
					continue;
				}
				if (itemByGUID.Tag.Contains(requirement.CatalogueItemTag))
				{
					list.Add(itemsInOwnLot.InstanceID);
				}
			}
			if (requirement.CatalogueItem != 0L && itemsInOwnLot.CatalogueGUID == requirement.CatalogueItem)
			{
				list.Add(itemsInOwnLot.InstanceID);
			}
		}
		AssetCharacter character = _assetManager.GetCharacter(data.CharacterGUID);
		int num = 0;
		for (int num2 = character.Data.MemoryLogSaveData.Count - 1; num2 >= 0; num2--)
		{
			AssetCharacterMemoryLogSaveData assetCharacterMemoryLogSaveData = character.Data.MemoryLogSaveData[num2];
			if (assetCharacterMemoryLogSaveData.StartTime < data.TimeSince)
			{
				break;
			}
			if ((assetCharacterMemoryLogSaveData.MemoryLogType == MemoryLogType.LotItemPurchased || assetCharacterMemoryLogSaveData.MemoryLogType == MemoryLogType.ShopItemPurchased) && list.Contains(assetCharacterMemoryLogSaveData.Data.ItemInstanceID))
			{
				if (requirement.CatalogueItem != 0L && assetCharacterMemoryLogSaveData.Data.ItemGUID == requirement.CatalogueItem)
				{
					num++;
				}
				else if (requirement.CatalogueItemTag != 0L)
				{
					CatalogueItem itemByGUID2 = items.GetItemByGUID(assetCharacterMemoryLogSaveData.Data.ItemGUID);
					if (itemByGUID2 != null && itemByGUID2.Tag != null)
					{
						UlongAndGuid[] tag = itemByGUID2.Tag;
						for (int i = 0; i < tag.Length; i++)
						{
							if (tag[i] == requirement.CatalogueItemTag)
							{
								num++;
								break;
							}
						}
					}
				}
			}
		}
		return (evaluatesTrue: ComparaisonService.Compare(requirement.Rule, num, requirement.Value), progress: (float)num / requirement.Value);
	}

	public override string GetControlPanelDisplayName(ContextRequirement requirement)
	{
		if (requirement.CatalogueItem != 0L)
		{
			CatalogueItem itemByGUID = Settings.Get<Items>().GetItemByGUID(requirement.CatalogueItem);
			if (itemByGUID == null)
			{
				return $"Has bought [NULL] to have {requirement.Rule} {requirement.Value} in lot";
			}
			return $"Has bough {itemByGUID.DisplayName} for a total of {requirement.Rule} {requirement.Value} in lot";
		}
		if (requirement.CatalogueItemTag != 0L)
		{
			BuildModeCatalogTag tagByGUID = Settings.Get<BuildModeCatalogTags>().GetTagByGUID(requirement.CatalogueItemTag);
			if (tagByGUID == null)
			{
				return $"Has bought item with tag [NULL] to have {requirement.Rule} {requirement.Value} items in lot";
			}
			return $"Has bought items with tag {tagByGUID.DisplayName} for a total of {requirement.Rule} {requirement.Value} items in lot";
		}
		return $"Has bought [ITEM] for a total of {requirement.Rule} {requirement.Value} items in lot";
	}
}
