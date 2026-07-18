using Setting;
using UnityEngine;

public class SetSwatchAction : UndoRedoAction
{
	public ulong AssetCharacterGUID;

	public ulong EquipmentGUID;

	public Color[] PreviousColors;

	public Color[] NewColors;

	public ulong PreviousPatternGUID;

	public ulong NewPatternGUID;

	public BodySides Side;

	public override void Undo()
	{
		SetSwatch(PreviousColors, PreviousPatternGUID);
	}

	public override void Redo()
	{
		SetSwatch(NewColors, NewPatternGUID);
	}

	private void SetSwatch(Color[] colors, ulong patternGUID)
	{
		AssetCharacter characterByGUID = CharacterManager.Instance.GetCharacterByGUID(AssetCharacterGUID);
		SaveDataCharacterEquipment equippedEquipement = EquipmentManager.Instance.GetEquippedEquipement(characterByGUID, EquipmentGUID, Side);
		equippedEquipement.Colors = colors;
		equippedEquipement.PatternGUID = patternGUID;
		EquipmentManager.Instance.SetEquipmentDirty(characterByGUID, EquipmentGUID);
		Swatch swatchByColor = SwatchManager.Instance.GetSwatchByColor(colors, 0uL);
		UISwatchSelection orNull = UI.GetOrNull<UISwatchSelection>(base.PlayerIndex);
		if (orNull != null)
		{
			orNull.SwatchList.RefreshSelected(swatchByColor?.GUID ?? 0);
		}
		UICharacterCreator orNull2 = UI.GetOrNull<UICharacterCreator>(base.PlayerIndex);
		if (orNull2 != null)
		{
			orNull2.RefreshEquipmentListEquipedSwatch(EquipmentGUID, colors, 0uL);
		}
	}
}
