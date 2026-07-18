using Setting;

public class UnequipEquipmentProcessor : OutcomeProcessor
{
	public override OutcomeResult Process(Outcome outcome, OutcomeData data)
	{
		if (data.CharacterGUID == 0L)
		{
			return _errorResult;
		}
		AssetCharacter characterByGUID = CharacterManager.Instance.GetCharacterByGUID(data.CharacterGUID);
		EquipmentManager.Instance.EquipOrUnequipEquipment(characterByGUID, outcome.Equipment, toEquip: false, BodySides.Unspecified, 0uL, null, 0uL, -1, 0uL, 0uL, null, 0uL);
		return _normalResult;
	}

	public override string GetControlPanelDisplayName(Outcome outcome)
	{
		if (outcome.Equipment == 0L)
		{
			return "Unequip [No Equipment Set]";
		}
		EquipmentItem equipmentByGUID = Settings.Get<Equipment>().GetEquipmentByGUID(outcome.Equipment);
		if (equipmentByGUID == null)
		{
			return "Unequip [Null]";
		}
		return "Unequip " + equipmentByGUID.DisplayName;
	}
}
