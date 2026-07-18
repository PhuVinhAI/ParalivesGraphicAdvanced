using System;
using UnityEngine;

namespace Setting;

public class Personalities : SettingBase
{
	public PersonalityTrait[] PersonalityTraits;

	public PersonalityTraitCategory[] PersonalityTraitCategory;

	public string MaximumNumberOfCharactersInBio;

	[Header("Experience and leveling up")]
	public int BaseExperience = 5;

	public int ExperiencePerLevel = 10;

	[SettingItemReference(typeof(Notifications), "AllNotifications", true)]
	public ulong PersonalityLevelUpNotification;

	[Header("Level unlocks")]
	public LevelUpTrait[] LevelUnlocks;

	[Header("UI icons")]
	[AssetInspector(AssetType.Texture)]
	public ulong LockedIcon;

	[AssetInspector(AssetType.Texture)]
	public ulong DefaultTraitIcon;

	[Header("Premades for randomization")]
	public Personality[] PersonalityPremades;

	public Action SavePersonalityAsNewPremade;

	[Header("References to personalities")]
	[SettingItemReference(typeof(Personalities), "PersonalityTraits", true)]
	public ulong TraitUsedToHaveEmotionsInControl;

	[SettingItemReference(typeof(Personalities), "PersonalityTraitCategory", true)]
	public ulong VibeGetToKnow;

	[SettingItemReference(typeof(Personalities), "PersonalityTraitCategory", true)]
	public ulong TalentGetToKnow;

	[SettingItemReference(typeof(Personalities), "PersonalityTraitCategory", true)]
	public ulong SocialSkillGetToKnow;

	[SettingItemReference(typeof(Personalities), "PersonalityTraitCategory", true)]
	public ulong AdvancedPersonality;

	[SettingItemReference(typeof(Personalities), "PersonalityTraits", true)]
	public ulong PronounsTrait;

	[SettingItemReference(typeof(Personalities), "PersonalityTraits", true)]
	public ulong CanGetPregnantTrait;

	[SettingItemReference(typeof(Personalities), "PersonalityTraits", true)]
	public ulong CanGetOthersPregnantTrait;

	private void FillManagerDictionary()
	{
		PersonalityManager.Instance.AdvancedPersonalityCategory = AdvancedPersonality;
		PersonalityManager.Instance.Traits.Clear();
		if (PersonalityTraits != null)
		{
			PersonalityTrait[] personalityTraits = PersonalityTraits;
			foreach (PersonalityTrait personalityTrait in personalityTraits)
			{
				PersonalityManager.Instance.Traits.Add(personalityTrait.GUID, personalityTrait);
			}
		}
	}

	public override void UpdateWhenDirty()
	{
		FillManagerDictionary();
	}

	public override void Start()
	{
		FillManagerDictionary();
	}

	public override void OnCompiled()
	{
		FillManagerDictionary();
	}

	public PersonalityTrait GetPersonalityTraitByGUID(ulong GUID)
	{
		PersonalityTrait[] personalityTraits = PersonalityTraits;
		foreach (PersonalityTrait personalityTrait in personalityTraits)
		{
			if (personalityTrait.GUID == GUID)
			{
				return personalityTrait;
			}
		}
		return null;
	}

	public PersonalityTraitCategory GetPersonalityTraitCategoryByGUID(ulong GUID)
	{
		PersonalityTraitCategory[] personalityTraitCategory = PersonalityTraitCategory;
		foreach (PersonalityTraitCategory personalityTraitCategory2 in personalityTraitCategory)
		{
			if (personalityTraitCategory2.GUID == GUID)
			{
				return personalityTraitCategory2;
			}
		}
		return null;
	}

	public int GetAdvancedPersonalityCount()
	{
		int num = 0;
		PersonalityTrait[] personalityTraits = PersonalityTraits;
		for (int i = 0; i < personalityTraits.Length; i++)
		{
			if (personalityTraits[i].PersonalityTraitCategory == AdvancedPersonality)
			{
				num++;
			}
		}
		return num;
	}
}
