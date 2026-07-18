using UnityEngine;

public class UpdateCharacterSkillProgressArrows : ParaSystemBase
{
	public override void Update()
	{
		if (ParaTime.IsPaused)
		{
			return;
		}
		foreach (AssetCharacter character in CharacterManager.Instance.Characters)
		{
			foreach (AssetCharacterSkillData skill in character.Data.Skills)
			{
				if (skill.LevelArrowsTimer <= 0f)
				{
					skill.LevelingSpeed = 0f;
				}
				if (skill.LevelArrowsTimer > 0f)
				{
					skill.LevelArrowsTimer -= Time.fixedDeltaTime;
				}
				if (skill.BurstValue > 0f)
				{
					skill.BurstValue -= 0.1f;
					if (skill.BurstValue <= 0f)
					{
						skill.BurstValue = 0f;
						skill.BurstStart = 0f;
						skill.BurstLevel = 0;
						skill.BurstExperience = 0f;
					}
				}
			}
		}
	}
}
