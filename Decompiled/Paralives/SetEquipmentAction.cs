using Setting;
using UnityEngine;

public class SetEquipmentAction : UndoRedoAction
{
	public ulong CharacterGUID;

	public ulong EquipmentGUID;

	public bool SetValue;

	public Color[] Colors;

	public float Opacity;

	public ulong PatternGUID;

	public BodySides Side;

	public ulong SelectedDecalSection;

	public ulong IsEquippedAsASecondaryLayerOf;

	public override void Undo()
	{
		SetEquipmentData(!SetValue);
	}

	public override void Redo()
	{
		SetEquipmentData(SetValue);
	}

	private void SetEquipmentData(bool setValue)
	{
		AssetCharacter character = AssetManager.Instance.GetCharacter(CharacterGUID);
		EquipmentManager.Instance.EquipOrUnequipEquipment(character, EquipmentGUID, setValue, Side, SelectedDecalSection, Colors, PatternGUID, -1, IsEquippedAsASecondaryLayerOf, 0uL, null, 0uL);
		if (setValue && Colors != null)
		{
			SaveDataCharacterEquipment equippedEquipement = EquipmentManager.Instance.GetEquippedEquipement(character, EquipmentGUID, Side);
			equippedEquipement.Opacity = Opacity;
			equippedEquipement.Colors = Colors;
			equippedEquipement.PatternGUID = PatternGUID;
			equippedEquipement.IsEquippedAsASecondaryLayerOf = IsEquippedAsASecondaryLayerOf;
			EquipmentManager.Instance.SetEquipmentDirty(character, EquipmentGUID);
		}
		if (!setValue)
		{
			UIStyleCreation orNull = UI.GetOrNull<UIStyleCreation>(base.PlayerIndex);
			if (orNull != null)
			{
				orNull.Hide();
			}
			UISwatchSelection orNull2 = UI.GetOrNull<UISwatchSelection>(base.PlayerIndex);
			if (orNull2 != null)
			{
				orNull2.Hide();
			}
		}
	}
}
