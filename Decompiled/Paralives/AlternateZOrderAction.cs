public class AlternateZOrderAction : UndoRedoAction
{
	public ulong AssetCharacterGUID;

	public ulong EquipmentGUID;

	public bool NewValue;

	public override void Undo()
	{
		SetZOrderData(!NewValue);
	}

	public override void Redo()
	{
		SetZOrderData(NewValue);
	}

	private void SetZOrderData(bool value)
	{
		AssetCharacter characterByGUID = CharacterManager.Instance.GetCharacterByGUID(AssetCharacterGUID);
		EquipmentManager.Instance.GetEquippedEquipement(characterByGUID, EquipmentGUID).UsesAlternateZOrder = value;
		EquipmentManager.Instance.SetEquipmentDirty(characterByGUID, EquipmentGUID);
	}
}
