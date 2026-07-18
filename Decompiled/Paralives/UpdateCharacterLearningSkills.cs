using Setting;

public class UpdateCharacterLearningSkills : ParaSystemBase
{
	public override void LateUpdate()
	{
		if (ParaTime.IsPaused || PlayerManager.Instance.HybridPlayer1.Player.IsInIntro)
		{
			return;
		}
		Skills skills = Settings.Get<Skills>();
		foreach (AssetCharacter character in CharacterManager.Instance.Characters)
		{
			if (character.IsDummy || character.Data.IsDeadOrTakenAway || !character.IsInHousehold || character.DoNotLoadVisual)
			{
				continue;
			}
			Skill[] allSkills = skills.AllSkills;
			foreach (Skill skill in allSkills)
			{
				if (skill.HasSkins)
				{
					int characterLastLevelSkinSetForSkill = SkillManager.Instance.GetCharacterLastLevelSkinSetForSkill(character, skill.GUID);
					int characterSkillLevel = SkillManager.Instance.GetCharacterSkillLevel(character, skill.GUID);
					if (characterSkillLevel > characterLastLevelSkinSetForSkill)
					{
						SkillManager.Instance.AddNewSkins(character, skill, characterLastLevelSkinSetForSkill, characterSkillLevel);
					}
				}
				if (StatusEffectManager.Instance.GetStatusEffectValueForEffectType(StatusEffectEffectTypes.IsLearningSkill, skill.GUID, character).foundStatus)
				{
					SkillManager.Instance.IncrementCharacterSkillOverTime(character, skill.GUID, isSlowLearning: false);
				}
				if (StatusEffectManager.Instance.GetStatusEffectValueForEffectType(StatusEffectEffectTypes.IsSlowLearningSkill, skill.GUID, character).foundStatus)
				{
					SkillManager.Instance.IncrementCharacterSkillOverTime(character, skill.GUID, isSlowLearning: true);
				}
			}
			for (int num = character.Data.MemoryLogSaveData.Count - 1; num >= 0; num--)
			{
				AssetCharacterMemoryLogSaveData assetCharacterMemoryLogSaveData = character.Data.MemoryLogSaveData[num];
				if (assetCharacterMemoryLogSaveData.StartTime == ParaTime.TotalMinutes || assetCharacterMemoryLogSaveData.EndTime == ParaTime.TotalMinutes)
				{
					if (assetCharacterMemoryLogSaveData.MemoryLogType == MemoryLogType.IsLearningSkill)
					{
						SkillManager.Instance.IncrementCharacterSkillOverTime(character, assetCharacterMemoryLogSaveData.Data.SkillGUID, isSlowLearning: false);
					}
					if (assetCharacterMemoryLogSaveData.MemoryLogType == MemoryLogType.IsSlowLearningSkill)
					{
						SkillManager.Instance.IncrementCharacterSkillOverTime(character, assetCharacterMemoryLogSaveData.Data.SkillGUID, isSlowLearning: true);
					}
				}
				if (assetCharacterMemoryLogSaveData.EndTime == ParaTime.LastTotalMinutes)
				{
					break;
				}
			}
		}
	}
}
