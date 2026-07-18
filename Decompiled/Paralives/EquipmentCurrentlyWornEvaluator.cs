public class EquipmentCurrentlyWornEvaluator : ContextEvaluator
{
	public override bool Evaluate(ContextRequirement requirement, ContextData data)
	{
		if (!ControlPanelDataProvided(requirement.Equipment))
		{
			return false;
		}
		foreach (SaveDataCharacterEquipment item in _assetManager.GetCharacter(data.CharacterGUID).GetCurrentCharacterModel().CurrentEquipment)
		{
			if (item.EquipmentGUID == requirement.Equipment)
			{
				return true;
			}
		}
		return false;
	}
}
