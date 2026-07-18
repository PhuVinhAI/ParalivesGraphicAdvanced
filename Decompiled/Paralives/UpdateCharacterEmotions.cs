using Setting;

public class UpdateCharacterEmotions : ParaSystemBase
{
	public override void Update()
	{
		if (ParaTime.IsPaused)
		{
			return;
		}
		Emotions emotions = Settings.Get<Emotions>();
		foreach (AssetCharacter character in CharacterManager.Instance.Characters)
		{
			if (!character.IsDummy && !character.Data.IsDeadOrTakenAway && character.IsInHousehold && !character.DoNotLoadVisual)
			{
				Emotion[] allEmotions = emotions.AllEmotions;
				foreach (Emotion emotion in allEmotions)
				{
					MemoryManager.Instance.WriteMemory(character, MemoryLogType.Emotion, new MemoryData
					{
						EmotionGUID = emotion.GUID,
						Value = EmotionManager.Instance.GetEmotionValue(character, emotion.GUID)
					});
				}
			}
		}
	}
}
