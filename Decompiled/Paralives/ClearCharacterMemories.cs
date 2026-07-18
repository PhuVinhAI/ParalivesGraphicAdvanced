using Setting;

public class ClearCharacterMemories : ParaSystemBase
{
	private int _characterIndexToClear;

	public override void LateUpdate()
	{
		if (!ParaTime.IsPaused)
		{
			ClearForOneCharacter();
			_characterIndexToClear++;
			if (_characterIndexToClear >= CharacterManager.Instance.Characters.Count)
			{
				_characterIndexToClear = 0;
			}
		}
	}

	private void ClearForOneCharacter()
	{
		if (_characterIndexToClear >= CharacterManager.Instance.Characters.Count)
		{
			return;
		}
		AssetCharacter assetCharacter = CharacterManager.Instance.Characters[_characterIndexToClear];
		if (assetCharacter.IsDummy || assetCharacter.Data.IsDeadOrTakenAway || assetCharacter.DoNotLoadVisual)
		{
			return;
		}
		BrainLogic brainLogic = Settings.Get<BrainLogic>();
		for (int num = assetCharacter.Data.MemoryLogSaveData.Count - 1; num >= 0; num--)
		{
			AssetCharacterMemoryLogSaveData assetCharacterMemoryLogSaveData = assetCharacter.Data.MemoryLogSaveData[num];
			float flagTime = assetCharacterMemoryLogSaveData.FlagTime;
			if (!(ParaTime.TotalMinutes - brainLogic.MaximumMemoryLifetime < flagTime))
			{
				float endTime = assetCharacterMemoryLogSaveData.EndTime;
				if (ParaTime.TotalMinutes - brainLogic.MaximumMemoryLifetime > endTime)
				{
					assetCharacter.Data.MemoryLogSaveData.RemoveAt(num);
				}
			}
		}
	}
}
