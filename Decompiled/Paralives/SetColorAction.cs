using Setting;
using UnityEngine;

public class SetColorAction : UndoRedoAction
{
	public int ColorID;

	public Color NewColor;

	public Color OldColor;

	public ulong EquipmentGUID;

	public ulong AssetCharacterGUID;

	public BodySides Side;

	public override void Undo()
	{
		SetColor(OldColor);
	}

	public override void Redo()
	{
		SetColor(NewColor);
	}

	private void SetColor(Color color)
	{
		AssetCharacter characterByGUID = CharacterManager.Instance.GetCharacterByGUID(AssetCharacterGUID);
		EquipmentManager.Instance.GetEquippedEquipement(characterByGUID, EquipmentGUID, Side).Colors[ColorID] = color;
		EquipmentManager.Instance.SetEquipmentDirty(characterByGUID, EquipmentGUID);
	}
}
