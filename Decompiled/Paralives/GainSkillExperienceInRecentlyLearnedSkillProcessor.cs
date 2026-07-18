using System.Collections.Generic;
using Setting;

public class GainSkillExperienceInRecentlyLearnedSkillProcessor : OutcomeProcessor
{
	public override OutcomeResult Process(Outcome outcome, OutcomeData data)
	{
		if (outcome.SkillExperienceGained == 0 || data.CharacterGUID == 0L)
		{
			return _errorResult;
		}
		Skills skills = Settings.Get<Skills>();
		List<AssetCharacterMemoryLogSaveData> memoryLogSaveData = AssetManager.Instance.GetCharacter(data.CharacterGUID).Data.MemoryLogSaveData;
		for (int num = memoryLogSaveData.Count - 1; num >= 0; num--)
		{
			AssetCharacterMemoryLogSaveData assetCharacterMemoryLogSaveData = memoryLogSaveData[num];
			if (assetCharacterMemoryLogSaveData.MemoryLogType == MemoryLogType.IsLearningSkill)
			{
				Skill skillByGUID = skills.GetSkillByGUID(assetCharacterMemoryLogSaveData.Data.SkillGUID);
				if (skillByGUID != null && skillByGUID.ParentKnowledgeSkill != 0L)
				{
					SkillManager.Instance.IncrementCharacterSkillBurst(AssetManager.Instance.GetCharacter(data.CharacterGUID), skillByGUID.GUID, outcome.SkillExperienceGained);
					return _normalResult;
				}
			}
		}
		return _errorResult;
	}

	public override string GetControlPanelDisplayName(Outcome outcome)
	{
		return $"Gain {outcome.SkillExperienceGained} experience in most recently learned skill";
	}
}
