using Unity.Mathematics;
using UnityEngine;

public class EditDecalAction : UndoRedoAction
{
	public Vector2 PreviousPosition;

	public Vector2 NewPosition;

	public float PreviousRotation;

	public float NewRotation;

	public float PreviousScale;

	public float NewScale;

	public bool2 PreviousFlip;

	public bool2 NewFlip;

	public ulong AssetCharacterGUID;

	public ulong EquipmentGUID;

	public override void Undo()
	{
		SetDecalData(PreviousScale, PreviousPosition, PreviousRotation, PreviousFlip);
	}

	public override void Redo()
	{
		SetDecalData(NewScale, NewPosition, NewRotation, NewFlip);
	}

	private void SetDecalData(float scale, Vector2 position, float rotation, bool2 flip)
	{
		AssetCharacter characterByGUID = CharacterManager.Instance.GetCharacterByGUID(AssetCharacterGUID);
		SaveDataCharacterEquipment equippedEquipement = EquipmentManager.Instance.GetEquippedEquipement(characterByGUID, EquipmentGUID);
		equippedEquipement.RealScale = scale;
		equippedEquipement.Position = position;
		equippedEquipement.Rotation = rotation;
		equippedEquipement.Flip = flip;
		EquipmentManager.Instance.SetEquipmentDirty(characterByGUID, EquipmentGUID);
		UIDecalPlacement uIDecalPlacement = UI.Get<UIDecalPlacement>(base.PlayerIndex);
		if (uIDecalPlacement.IsVisible)
		{
			uIDecalPlacement.SetData(position, rotation, scale, flip);
		}
	}
}
