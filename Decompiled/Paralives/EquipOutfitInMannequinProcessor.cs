using System.Collections.Generic;
using Setting;

public class EquipOutfitInMannequinProcessor : OutcomeProcessor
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
		if (!itemByInstanceID.TryGetComponent<ItemObjectMannequin>(out var component) || component.CurrentOutfitGUID == 0L)
		{
			return _errorResult;
		}
		switch (component.OutfitEquippingType)
		{
		case OutfitEquippingType.EquipOutfit:
			OutfitManager.Instance.EquipPremadeOutfit(character, component.CurrentOutfitGUID);
			break;
		case OutfitEquippingType.EquipEquipments:
			OutfitManager.Instance.EquipEquipmentsFromOutfit(character, component.CurrentOutfitGUID);
			break;
		}
		return _normalResult;
	}

	private void PurgeEquipmentList(List<SaveDataCharacterEquipment> equipments)
	{
		Equipment equipment = Settings.Get<Equipment>();
		for (int num = equipments.Count - 1; num >= 0; num--)
		{
			EquipmentItem equipmentByGUID = equipment.GetEquipmentByGUID(equipments[num].EquipmentGUID);
			if (equipmentByGUID != null && equipmentByGUID.Tags != null)
			{
				bool flag = false;
				UlongAndGuid[] tags = equipmentByGUID.Tags;
				int num2 = 0;
				if (num2 < tags.Length)
				{
					UlongAndGuid ulongAndGuid = tags[num2];
					if (OutfitManager.Instance.GetMostParentWithIgnorePerOutfitType(ulongAndGuid) == null)
					{
						flag = true;
					}
				}
				if (flag)
				{
					equipments.RemoveAt(num);
				}
			}
		}
	}
}
