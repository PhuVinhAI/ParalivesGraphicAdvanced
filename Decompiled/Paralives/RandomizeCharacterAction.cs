public class RandomizeCharacterAction : UndoRedoAction
{
	public ulong CharacterGUID;

	public AssetCharacterVisualData PreviousVisualData;

	public AssetCharacterVisualData NextVisualData;

	public override void Undo()
	{
		SetVisualData(undo: true);
	}

	public override void Redo()
	{
		SetVisualData(undo: false);
	}

	public void SetVisualData(bool undo)
	{
		AssetCharacter characterByGUID = CharacterManager.Instance.GetCharacterByGUID(CharacterGUID);
		if (undo)
		{
			characterByGUID.Visual.Data = PreviousVisualData;
		}
		else
		{
			characterByGUID.Visual.Data = NextVisualData;
		}
		characterByGUID.Visual.Data.IsTextureDirty = true;
		characterByGUID.Visual.Data.IsMeshCompositionDirty = true;
		characterByGUID.Visual.IsSaveDirty = true;
		CharacterThumbnailManager.Instance.CreateRequest(CharacterGUID, 0uL, 0uL, 0uL, null, null, 0uL, 0uL, 0uL, writeOnDisk: true, null, 0uL, 0uL);
	}
}
