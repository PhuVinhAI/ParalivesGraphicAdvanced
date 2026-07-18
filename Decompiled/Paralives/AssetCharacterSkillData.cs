using System;

[Serializable]
public class AssetCharacterSkillData
{
	public ulong Skill;

	public int Level;

	public float CurrentLevelExperience;

	public float TotalExperience;

	public int LastLearnedSkinPackLevel;

	public float BurstExperience { get; set; }

	public float BurstStart { get; set; }

	public int BurstLevel { get; set; }

	public float BurstValue { get; set; }

	public float LevelingSpeed { get; set; }

	public float LevelArrowsTimer { get; set; }

	public bool IsSlowLearning { get; set; }
}
