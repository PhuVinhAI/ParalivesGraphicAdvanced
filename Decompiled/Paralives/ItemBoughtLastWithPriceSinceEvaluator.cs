using Setting;

public class ItemBoughtLastWithPriceSinceEvaluator : ContextEvaluator
{
	public override (bool evaluatesTrue, float progress) EvaluateSince(ContextRequirement requirement, ContextData data)
	{
		AssetCharacter character = _assetManager.GetCharacter(data.CharacterGUID);
		for (int num = character.Data.MemoryLogSaveData.Count - 1; num >= 0; num--)
		{
			AssetCharacterMemoryLogSaveData assetCharacterMemoryLogSaveData = character.Data.MemoryLogSaveData[num];
			if (assetCharacterMemoryLogSaveData.StartTime < data.TimeSince)
			{
				break;
			}
			if (assetCharacterMemoryLogSaveData.MemoryLogType == MemoryLogType.LotItemPurchased)
			{
				CatalogueItem itemByGUID = Settings.Get<Items>().GetItemByGUID(assetCharacterMemoryLogSaveData.Data.ItemGUID);
				if (itemByGUID == null)
				{
					return (evaluatesTrue: false, progress: 0f);
				}
				bool num2 = ComparaisonService.Compare(requirement.Rule, itemByGUID.GetPrice(), requirement.Price);
				return (evaluatesTrue: num2, progress: num2 ? 1f : 0f);
			}
		}
		return (evaluatesTrue: false, progress: 0f);
	}
}
