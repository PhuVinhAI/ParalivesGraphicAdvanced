using UnityEngine;

public class MoveCharacterAction : UndoRedoAction
{
	public Vector3 Movement;

	public CharacterVisual characterVisual;

	public AssetCharacterData characterData;

	public Transform characterTransform;

	public override void Undo()
	{
		SetMovement(-Movement);
	}

	public override void Redo()
	{
		SetMovement(Movement);
	}

	private void SetMovement(Vector3 movement)
	{
		if (!(characterTransform == null) && characterData != null)
		{
			if (characterVisual != null && characterVisual.IsFakePhotoModeModel)
			{
				characterTransform.localPosition += movement;
			}
			else
			{
				characterData.Position += movement;
			}
		}
	}
}
