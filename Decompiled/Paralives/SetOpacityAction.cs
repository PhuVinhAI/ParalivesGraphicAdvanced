public class SetOpacityAction : UndoRedoAction
{
	public float PreviousOpacity;

	public float NewOpacity;

	public ulong AssetCharacterGUID;

	public ulong EquipmentGUID;

	public override void Undo()
	{
		SetOpacity(PreviousOpacity);
	}

	public override void Redo()
	{
		SetOpacity(NewOpacity);
	}

	private void SetOpacity(float value)
	{
		AssetCharacter characterByGUID = CharacterManager.Instance.GetCharacterByGUID(AssetCharacterGUID);
		EquipmentManager.Instance.GetEquippedEquipement(characterByGUID, EquipmentGUID).Opacity = value;
		EquipmentManager.Instance.SetEquipmentDirty(characterByGUID, EquipmentGUID);
		UI.Get<UISwatchSelection>(base.PlayerIndex).SwatchList.SliderOpacity.value = value;
	}
}
