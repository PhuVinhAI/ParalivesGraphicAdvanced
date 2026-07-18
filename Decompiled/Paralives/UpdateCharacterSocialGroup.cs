using Setting;

public class UpdateCharacterSocialGroup : ParaSystemBase
{
	public override void LateUpdate()
	{
		if (ParaTime.IsPaused)
		{
			return;
		}
		foreach (AssetCharacter character in CharacterManager.Instance.Characters)
		{
			if (character.IsDummy || character.Data.IsDeadOrTakenAway || character.DoNotLoadVisual)
			{
				continue;
			}
			ulong currentSocialGroup = SocialGroupManager.Instance.GetCurrentSocialGroup(character);
			if (currentSocialGroup == 0L)
			{
				continue;
			}
			SocialGroup socialGroupByGUID = SocialGroupManager.Instance.GetSocialGroupByGUID(currentSocialGroup);
			if (socialGroupByGUID == null)
			{
				continue;
			}
			MemoryManager.Instance.WriteMemory(character, MemoryLogType.IsInSocialGroup, new MemoryData
			{
				SocialGroupGUID = currentSocialGroup
			});
			foreach (ulong item in socialGroupByGUID.CharactersInGroup)
			{
				if (item != character.GUID)
				{
					MemoryManager.Instance.WriteMemory(character, MemoryLogType.InGroupWithCharacter, new MemoryData
					{
						OtherCharacterGUID = item
					});
				}
			}
		}
	}
}
