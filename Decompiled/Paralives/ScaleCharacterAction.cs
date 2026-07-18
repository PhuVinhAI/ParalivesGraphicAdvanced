using UnityEngine;

public class ScaleCharacterAction : UndoRedoAction
{
	public Vector3 Scale;

	public CharacterVisual characterVisual;

	public AssetCharacterData characterData;

	public Transform characterTransform;

	public override void Undo()
	{
		SetScale(-Scale);
	}

	public override void Redo()
	{
		SetScale(Scale);
	}

	private void SetScale(Vector3 scale)
	{
		if (characterVisual != null && characterVisual.IsFakePhotoModeModel)
		{
			characterTransform.localScale += scale;
		}
		else
		{
			characterVisual.RootScale += scale;
		}
	}
}
