using Setting;

public class LevelUpSkillToOtherCharacterWithRelationEvaluator : ContextEvaluator
{
	public override (bool evaluatesTrue, float progress) EvaluateSince(ContextRequirement requirement, ContextData data)
	{
		SocialGroup characterCurrentSocialGroup = SocialGroupManager.Instance.GetCharacterCurrentSocialGroup(data.CharacterGUID);
		if (characterCurrentSocialGroup == null || characterCurrentSocialGroup.CharactersInGroup.Count == 0)
		{
			return (evaluatesTrue: false, progress: 0f);
		}
		foreach (ulong item in characterCurrentSocialGroup.CharactersInGroup)
		{
			if (item == data.CharacterGUID)
			{
				continue;
			}
			AssetCharacter character = _assetManager.GetCharacter(item);
			for (int num = character.Data.MemoryLogSaveData.Count - 1; num >= 0; num--)
			{
				AssetCharacterMemoryLogSaveData assetCharacterMemoryLogSaveData = character.Data.MemoryLogSaveData[num];
				if (assetCharacterMemoryLogSaveData.StartTime < data.TimeSince || assetCharacterMemoryLogSaveData.WasCancelled)
				{
					break;
				}
				if (assetCharacterMemoryLogSaveData.MemoryLogType == MemoryLogType.SkillLevelUp && (requirement.RelationshipLabel == 0L || RelationshipManager.Instance.IsRelationshipLabelPresent(data.CharacterGUID, data.OtherCharacterGUID, requirement.RelationshipLabel, requirement.RelationshipLabelUseEquivalences)) && (requirement.Skill == 0L || assetCharacterMemoryLogSaveData.Data.SkillGUID == requirement.Skill))
				{
					return (evaluatesTrue: true, progress: 1f);
				}
			}
		}
		return (evaluatesTrue: false, progress: 0f);
	}

	public override string GetControlPanelDisplayName(ContextRequirement requirement)
	{
		RelationshipLabel labelByGUID = Settings.Get<RelationshipLabels>().GetLabelByGUID(requirement.RelationshipLabel);
		string text = ((labelByGUID != null) ? ("with " + labelByGUID.DisplayName + " relation") : "");
		if (requirement.Skill == 0L)
		{
			return "Has leveled any skill to other character " + text;
		}
		return "Has leveled " + Settings.Get<Skills>().GetSkillByGUID(requirement.Skill)?.DisplayName + " skill to other character " + text;
	}
}
