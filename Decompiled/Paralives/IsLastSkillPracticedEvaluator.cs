using Setting;

public class IsLastSkillPracticedEvaluator : ContextEvaluator
{
	public override bool Evaluate(ContextRequirement requirement, ContextData data)
	{
		AssetCharacter character = _assetManager.GetCharacter(data.CharacterGUID);
		Skills skills = Settings.Get<Skills>();
		for (int num = character.Data.MemoryLogSaveData.Count - 1; num >= 0; num--)
		{
			AssetCharacterMemoryLogSaveData assetCharacterMemoryLogSaveData = character.Data.MemoryLogSaveData[num];
			if (assetCharacterMemoryLogSaveData.MemoryLogType == MemoryLogType.IsLearningSkill && (!requirement.IgnoreKnowledgeSkills || skills.GetSkillByGUID(assetCharacterMemoryLogSaveData.Data.SkillGUID).ParentKnowledgeSkill != 0L))
			{
				return assetCharacterMemoryLogSaveData.Data.SkillGUID == requirement.Skill;
			}
		}
		return false;
	}

	public override string GetControlPanelDisplayName(ContextRequirement requirement)
	{
		string text = "";
		if (requirement.Skill == 0L)
		{
			text = "Skill [NOT SET] the last one practiced";
		}
		else
		{
			Skill skillByGUID = Settings.Get<Skills>().GetSkillByGUID(requirement.Skill);
			text = ((skillByGUID != null) ? ("Skill [" + skillByGUID.DisplayName + "] the last one practiced") : "Skill [NULL] the last one practiced");
		}
		if (requirement.IgnoreKnowledgeSkills)
		{
			text += " (Ignoring Knowledge Skills)";
		}
		return text;
	}
}
