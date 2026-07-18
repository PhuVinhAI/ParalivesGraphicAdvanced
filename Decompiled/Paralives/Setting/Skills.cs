using System.Collections.Generic;
using UnityEngine;

namespace Setting;

public class Skills : SettingBase
{
	public Skill[] AllSkills;

	[Header("Experience Points Needed to Level Up")]
	[Tooltip("A character needs this amount of points to level up from level 1 to level 2")]
	public float ExperiencePointsNeededFromLevel1To2 = 10f;

	[Tooltip("After level 2, the amount of points to level is equal to ExperiencePointsNeededFromLevel1To2 + [CurrentLevel - 1] * ExtraExperiencePointsNeededForSubsequentLevels.")]
	public float ExtraExperiencePointsNeededForSubsequentLevels = 5f;

	[Header("More Settings")]
	public float SkillExperienceUnitsGainedPerHour = 4f;

	public float SkillExperienceUnitsSlowGainedPerHour = 1f;

	public int DefaultLevel = 1;

	public float DefaultExperience;

	public float KnowledgeBonusPerLevel = 0.25f;

	[Header("Notifications")]
	[SettingItemReference(typeof(Notifications), "AllNotifications", true)]
	public ulong SkillLevelUpNotification;

	[SettingItemReference(typeof(Notifications), "AllNotifications", true)]
	public ulong SkinLearnedNotification;

	[Header("Dev")]
	public bool SetupHighSkillPortraits;

	private Dictionary<ulong, Skill> _skillDictionary = new Dictionary<ulong, Skill>();

	public override void Start()
	{
		RefreshDictionary();
	}

	public override void UpdateWhenDirty()
	{
		RefreshDictionary();
	}

	private void RefreshDictionary()
	{
		if (AllSkills == null)
		{
			return;
		}
		_skillDictionary.Clear();
		Skill[] allSkills = AllSkills;
		foreach (Skill skill in allSkills)
		{
			if (!_skillDictionary.ContainsKey(skill.GUID))
			{
				_skillDictionary.Add(skill.GUID, skill);
			}
		}
	}

	public Skill GetSkillByGUID(ulong guid)
	{
		if (_skillDictionary.ContainsKey(guid))
		{
			return _skillDictionary[guid];
		}
		return null;
	}
}
