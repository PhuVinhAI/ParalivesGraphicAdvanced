using Setting;

public class IsInSocialGroupForDurationEvaluator : ContextEvaluator
{
	public override bool Evaluate(ContextRequirement requirement, ContextData data)
	{
		float timeSince = ParaTime.TotalMinutes - requirement.Value;
		data.TimeSince = timeSince;
		return EvaluateSince(requirement, data).evaluatesTrue;
	}

	public override (bool evaluatesTrue, float progress) EvaluateSince(ContextRequirement requirement, ContextData data)
	{
		AssetCharacter character = _assetManager.GetCharacter(data.CharacterGUID);
		if (character == null)
		{
			return (evaluatesTrue: false, progress: 0f);
		}
		float num = 0f;
		for (int num2 = character.Data.MemoryLogSaveData.Count - 1; num2 >= 0; num2--)
		{
			AssetCharacterMemoryLogSaveData assetCharacterMemoryLogSaveData = character.Data.MemoryLogSaveData[num2];
			if (assetCharacterMemoryLogSaveData.MemoryLogType == MemoryLogType.IsInSocialGroup)
			{
				SocialGroup characterCurrentSocialGroup = SocialGroupManager.Instance.GetCharacterCurrentSocialGroup(character.GUID);
				if (!requirement.WithCurrentGroup || (characterCurrentSocialGroup != null && characterCurrentSocialGroup.CharactersInGroup.Count != 1 && assetCharacterMemoryLogSaveData.Data.SocialGroupGUID == characterCurrentSocialGroup.GUID))
				{
					float num3 = assetCharacterMemoryLogSaveData.EndTime - assetCharacterMemoryLogSaveData.StartTime;
					if (num3 > 0f)
					{
						assetCharacterMemoryLogSaveData.FlagTime = ParaTime.TotalMinutes;
						num += num3;
					}
					if (assetCharacterMemoryLogSaveData.EndTime < data.TimeSince)
					{
						break;
					}
				}
			}
		}
		float item = num / requirement.Value;
		return (evaluatesTrue: ComparaisonService.Compare(requirement.Rule, num, requirement.Value), progress: item);
	}

	public override string GetControlPanelDisplayName(ContextRequirement requirement)
	{
		string arg = (requirement.WithCurrentGroup ? " with current group" : " ");
		return $"Has been in group for {requirement.Rule} {FormatService.GetElapsedTimeFromMinutes(requirement.Value)} {arg}";
	}
}
