using System.Collections.Generic;
using Setting;

public class OtherCharacterHasOneSkillLowerLevelThanOneSkillWeLeveledInDurationEvaluator : ContextEvaluator
{
	public override bool Evaluate(ContextRequirement requirement, ContextData data)
	{
		AssetCharacter character = _assetManager.GetCharacter(data.CharacterGUID);
		if (character == null)
		{
			return false;
		}
		AssetCharacter character2 = _assetManager.GetCharacter(data.OtherCharacterGUID);
		if (character2 == null)
		{
			return false;
		}
		List<ulong> list = new List<ulong>();
		for (int num = character.Data.MemoryLogSaveData.Count - 1; num >= 0; num--)
		{
			AssetCharacterMemoryLogSaveData assetCharacterMemoryLogSaveData = character.Data.MemoryLogSaveData[num];
			if (assetCharacterMemoryLogSaveData.MemoryLogType == MemoryLogType.IsLearningSkill)
			{
				if (assetCharacterMemoryLogSaveData.EndTime < ParaTime.TotalMinutes - requirement.MinutesValue)
				{
					break;
				}
				if (!list.Contains(assetCharacterMemoryLogSaveData.Data.SkillGUID))
				{
					list.Add(assetCharacterMemoryLogSaveData.Data.SkillGUID);
				}
			}
		}
		foreach (ulong item in list)
		{
			int characterSkillLevel = SkillManager.Instance.GetCharacterSkillLevel(character, item);
			if (SkillManager.Instance.GetCharacterSkillLevel(character2, item) < characterSkillLevel)
			{
				return true;
			}
		}
		return false;
	}
}
