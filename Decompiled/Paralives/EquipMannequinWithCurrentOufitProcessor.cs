public class EquipMannequinWithCurrentOufitProcessor : OutcomeProcessor
{
	public override OutcomeResult Process(Outcome outcome, OutcomeData data)
	{
		ItemObjectRoot itemByInstanceID = ItemManager.Instance.GetItemByInstanceID(data.ItemInstanceID);
		if (itemByInstanceID == null)
		{
			return _errorResult;
		}
		AssetCharacter character = AssetManager.Instance.GetCharacter(data.CharacterGUID);
		if (character == null)
		{
			return _errorResult;
		}
		SaveDataCharacterOutfit currentOutfit = OutfitManager.Instance.GetCurrentOutfit(character);
		ItemObjectMannequin component = itemByInstanceID.GetComponent<ItemObjectMannequin>();
		ulong currentOutfitGUID = OutfitManager.Instance.SaveOutfitAsPremade(currentOutfit, "Mannequin_" + itemByInstanceID.InstanceID);
		component.CurrentOutfitGUID = currentOutfitGUID;
		ItemManager.Instance.DirtyMannequins.Add(component);
		return _normalResult;
	}
}
