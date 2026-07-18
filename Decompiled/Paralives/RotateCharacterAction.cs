using UnityEngine;

public class RotateCharacterAction : UndoRedoAction
{
	public Quaternion RotationDifference;

	public CharacterVisual characterVisual;

	public AssetCharacterData characterData;

	public Transform characterTransform;

	public override void Undo()
	{
		SetRotation(RotationDifference);
	}

	public override void Redo()
	{
		SetRotation(Quaternion.Inverse(RotationDifference));
	}

	private void SetRotation(Quaternion movement)
	{
		if (characterVisual != null && characterVisual.IsFakePhotoModeModel)
		{
			characterTransform.localRotation *= movement;
		}
		else if (characterData != null)
		{
			characterData.Rotation *= movement;
		}
	}
}
