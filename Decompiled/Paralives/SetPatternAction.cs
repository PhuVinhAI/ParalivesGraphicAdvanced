using Setting;

public class SetPatternAction : UndoRedoAction
{
	public ulong AssetCharacterGUID;

	public ulong EquipmentGUID;

	public ulong PreviousPatternGUID;

	public ulong NewPatternGUID;

	public BodySides Side;

	public override void Undo()
	{
		SetPattern(PreviousPatternGUID);
	}

	public override void Redo()
	{
		SetPattern(NewPatternGUID);
	}

	private void SetPattern(ulong patternGUID)
	{
		AssetCharacter characterByGUID = CharacterManager.Instance.GetCharacterByGUID(AssetCharacterGUID);
		EquipmentManager.Instance.GetEquippedEquipement(characterByGUID, EquipmentGUID, Side).PatternGUID = patternGUID;
		UIStyleCreation orNull = UI.GetOrNull<UIStyleCreation>(base.PlayerIndex);
		if (orNull != null)
		{
			orNull.PatternItem.RefreshPattern(patternGUID);
		}
		UIGenericImageSelection orNull2 = UI.GetOrNull<UIGenericImageSelection>(base.PlayerIndex);
		if (orNull2 != null)
		{
			orNull2.SelectImageWithSpecificGUID(patternGUID);
		}
		EquipmentManager.Instance.SetEquipmentDirty(characterByGUID, EquipmentGUID);
		UICharacterCreator orNull3 = UI.GetOrNull<UICharacterCreator>(base.PlayerIndex);
		if (orNull3 != null)
		{
			orNull3.RefreshEquipmentListEquipedSwatch(EquipmentGUID, null, patternGUID);
		}
	}
}
