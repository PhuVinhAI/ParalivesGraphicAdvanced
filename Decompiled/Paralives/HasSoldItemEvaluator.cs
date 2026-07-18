using Setting;

public class HasSoldItemEvaluator : ContextEvaluator
{
	public override (bool evaluatesTrue, float progress) EvaluateSince(ContextRequirement requirement, ContextData data)
	{
		if (data.CharacterGUID == 0L)
		{
			return (evaluatesTrue: false, progress: 0f);
		}
		Items items = Settings.Get<Items>();
		ItemManager instance = ItemManager.Instance;
		AssetCharacter character = _assetManager.GetCharacter(data.CharacterGUID);
		for (int num = character.Data.MemoryLogSaveData.Count - 1; num >= 0; num--)
		{
			AssetCharacterMemoryLogSaveData assetCharacterMemoryLogSaveData = character.Data.MemoryLogSaveData[num];
			if (assetCharacterMemoryLogSaveData.StartTime < data.TimeSince)
			{
				break;
			}
			if (assetCharacterMemoryLogSaveData.MemoryLogType == MemoryLogType.LotItemSold && (requirement.CatalogueItem == 0L || assetCharacterMemoryLogSaveData.Data.ItemGUID == requirement.CatalogueItem))
			{
				CatalogueItem itemByGUID = items.GetItemByGUID(assetCharacterMemoryLogSaveData.Data.ItemGUID);
				ItemObjectRoot itemByInstanceID = instance.GetItemByInstanceID(assetCharacterMemoryLogSaveData.Data.ItemInstanceID);
				if (itemByGUID != null && !(itemByInstanceID == null) && (requirement.CatalogueItemTag == 0L || itemByGUID.Tag.Contains(requirement.CatalogueItemTag)) && (!requirement.TargettingSpecificItemSkin || itemByInstanceID.CurrentSkinGUID == requirement.ItemSkin))
				{
					return (evaluatesTrue: true, progress: 1f);
				}
			}
		}
		return (evaluatesTrue: false, progress: 0f);
	}
}
