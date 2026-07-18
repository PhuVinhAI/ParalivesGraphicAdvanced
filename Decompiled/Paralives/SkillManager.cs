using System;
using System.Collections.Generic;
using Setting;
using UnityEngine;

public sealed class SkillManager
{
	private static readonly Lazy<SkillManager> lazy = new Lazy<SkillManager>(() => new SkillManager());

	private Skills _setting;

	public static SkillManager Instance => lazy.Value;

	private SkillManager()
	{
		_setting = Settings.Get<Skills>();
	}

	public int GetMaxLevel(ulong skillGUID)
	{
		return _setting.GetSkillByGUID(skillGUID)?.MaxLevel ?? 0;
	}

	public bool HasSkill(AssetCharacter characterAsset, ulong skillGUID)
	{
		if (characterAsset == null)
		{
			return false;
		}
		if (!IsSkillAppropriateForCharacter(characterAsset, skillGUID))
		{
			return false;
		}
		AssetCharacterSkillData orCreateSkillsInSaveData = GetOrCreateSkillsInSaveData(characterAsset, skillGUID);
		if (orCreateSkillsInSaveData.Level <= _setting.DefaultLevel)
		{
			return orCreateSkillsInSaveData.TotalExperience > 0f;
		}
		return true;
	}

	public bool IsSkillAppropriateForCharacter(AssetCharacter characterAsset, ulong skillGUID)
	{
		Skill skillByGUID = _setting.GetSkillByGUID(skillGUID);
		if (skillByGUID == null)
		{
			return false;
		}
		if (!skillByGUID.Enabled)
		{
			return false;
		}
		if (skillByGUID.RestrictedToRequirements != 0L)
		{
			return CharacterManager.Instance.CharacterHasCharacterRequirement(characterAsset.GUID, skillByGUID.RestrictedToRequirements);
		}
		return true;
	}

	public int GetCharacterSkillLevel(AssetCharacter characterAsset, ulong skillGUID)
	{
		if (characterAsset == null)
		{
			return 0;
		}
		if (!IsSkillAppropriateForCharacter(characterAsset, skillGUID))
		{
			return 0;
		}
		int num = (int)StatusEffectManager.Instance.GetStatusEffectValueForEffectType(StatusEffectEffectTypes.CurrentSkillLevelModifier, skillGUID, characterAsset).value;
		return Mathf.Min(GetOrCreateSkillsInSaveData(characterAsset, skillGUID).Level + num, GetMaxLevel(skillGUID));
	}

	public int GetCharacterLastLevelSkinSetForSkill(AssetCharacter characterAsset, ulong skillGUID)
	{
		return GetOrCreateSkillsInSaveData(characterAsset, skillGUID).LastLearnedSkinPackLevel;
	}

	public (bool IsLevelingSkill, float SkillLevelingSpeed, bool isSlowLearning) GetCharacterIsLevelingSkillAndSpeed(AssetCharacter characterAsset, ulong skillGUID)
	{
		if (characterAsset == null)
		{
			return (IsLevelingSkill: false, SkillLevelingSpeed: 0f, isSlowLearning: false);
		}
		if (!IsSkillAppropriateForCharacter(characterAsset, skillGUID))
		{
			return (IsLevelingSkill: false, SkillLevelingSpeed: 0f, isSlowLearning: false);
		}
		AssetCharacterSkillData orCreateSkillsInSaveData = GetOrCreateSkillsInSaveData(characterAsset, skillGUID);
		if (orCreateSkillsInSaveData.Level >= GetMaxLevel(skillGUID))
		{
			return (IsLevelingSkill: false, SkillLevelingSpeed: 0f, isSlowLearning: false);
		}
		bool item = orCreateSkillsInSaveData.LevelArrowsTimer > 0f;
		float levelingSpeed = orCreateSkillsInSaveData.LevelingSpeed;
		bool isSlowLearning = orCreateSkillsInSaveData.IsSlowLearning;
		return (IsLevelingSkill: item, SkillLevelingSpeed: levelingSpeed, isSlowLearning: isSlowLearning);
	}

	public (bool isBurstingSkill, float burstExperience, float burstBegin, int burstLevel) GetCharacterIsBurstingSkill(AssetCharacter characterAsset, ulong skillGUID)
	{
		if (characterAsset == null)
		{
			return (isBurstingSkill: false, burstExperience: 0f, burstBegin: 0f, burstLevel: 0);
		}
		if (!IsSkillAppropriateForCharacter(characterAsset, skillGUID))
		{
			return (isBurstingSkill: false, burstExperience: 0f, burstBegin: 0f, burstLevel: 0);
		}
		AssetCharacterSkillData orCreateSkillsInSaveData = GetOrCreateSkillsInSaveData(characterAsset, skillGUID);
		if (orCreateSkillsInSaveData.Level >= GetMaxLevel(skillGUID))
		{
			return (isBurstingSkill: false, burstExperience: 0f, burstBegin: 0f, burstLevel: 0);
		}
		bool item = orCreateSkillsInSaveData.BurstExperience > 0f;
		float burstExperience = orCreateSkillsInSaveData.BurstExperience;
		float burstStart = orCreateSkillsInSaveData.BurstStart;
		int burstLevel = orCreateSkillsInSaveData.BurstLevel;
		return (isBurstingSkill: item, burstExperience: burstExperience, burstBegin: burstStart, burstLevel: burstLevel);
	}

	public List<ulong> GetCurrentlyLevelingSkills(AssetCharacter characterAsset)
	{
		List<ulong> list = new List<ulong>();
		if (characterAsset == null)
		{
			return list;
		}
		foreach (AssetCharacterSkillData skill in characterAsset.Data.Skills)
		{
			if (IsSkillAppropriateForCharacter(characterAsset, skill.Skill) && skill.Level < GetMaxLevel(skill.Skill) && skill.LevelArrowsTimer > 0f)
			{
				list.Add(skill.Skill);
			}
		}
		return list;
	}

	public List<ulong> GetCurrentlyBurstSkills(AssetCharacter characterAsset)
	{
		List<ulong> list = new List<ulong>();
		if (characterAsset == null)
		{
			return list;
		}
		foreach (AssetCharacterSkillData skill in characterAsset.Data.Skills)
		{
			if (IsSkillAppropriateForCharacter(characterAsset, skill.Skill) && skill.Level < GetMaxLevel(skill.Skill) && skill.BurstExperience > 0f)
			{
				list.Add(skill.Skill);
			}
		}
		return list;
	}

	public float GetCharacterExperienceInCurrentLevel(AssetCharacter characterAsset, ulong skillGUID)
	{
		if (characterAsset == null)
		{
			return 0f;
		}
		return GetOrCreateSkillsInSaveData(characterAsset, skillGUID).CurrentLevelExperience;
	}

	public void SetCharacterSkillLevel(AssetCharacter characterAsset, ulong skillGUID, int level)
	{
		AssetCharacterSkillData orCreateSkillsInSaveData = GetOrCreateSkillsInSaveData(characterAsset, skillGUID);
		float num = 0f;
		for (int i = 1; i < level; i++)
		{
			num += GetExperienceNeededToLevelUp(i);
		}
		orCreateSkillsInSaveData.Level = Mathf.Min(level, GetMaxLevel(skillGUID));
		orCreateSkillsInSaveData.CurrentLevelExperience = 0f;
		orCreateSkillsInSaveData.TotalExperience = num;
		characterAsset.IsSaveDirty = true;
	}

	public float GetExperienceNeededToLevelUp(int currentLevel)
	{
		return _setting.ExperiencePointsNeededFromLevel1To2 + _setting.ExtraExperiencePointsNeededForSubsequentLevels * (float)(currentLevel - 1);
	}

	public (int, float, float) IncrementCharacterSkillOverTime(AssetCharacter characterAsset, ulong skillGUID, bool isSlowLearning)
	{
		AssetCharacterSkillData orCreateSkillsInSaveData = GetOrCreateSkillsInSaveData(characterAsset, skillGUID);
		if (orCreateSkillsInSaveData.Level >= GetMaxLevel(skillGUID))
		{
			return (0, 0f, 0f);
		}
		if (isSlowLearning && orCreateSkillsInSaveData.LevelingSpeed > 0f && !orCreateSkillsInSaveData.IsSlowLearning)
		{
			return (0, 0f, 0f);
		}
		Skill skillByGUID = _setting.GetSkillByGUID(skillGUID);
		if (skillByGUID == null || !skillByGUID.Enabled)
		{
			return (0, 0f, 0f);
		}
		bool flag = skillByGUID.ParentKnowledgeSkill == 0;
		if (flag && GetCurrentlyLevelingSkills(characterAsset).Count > 1)
		{
			isSlowLearning = true;
		}
		int level = orCreateSkillsInSaveData.Level;
		float currentLevelExperience = orCreateSkillsInSaveData.CurrentLevelExperience;
		float num = (isSlowLearning ? _setting.SkillExperienceUnitsSlowGainedPerHour : _setting.SkillExperienceUnitsGainedPerHour);
		float num2 = num;
		if (!isSlowLearning && !flag)
		{
			int characterSkillLevel = GetCharacterSkillLevel(characterAsset, skillByGUID.ParentKnowledgeSkill);
			int num3 = Mathf.FloorToInt(_setting.KnowledgeBonusPerLevel * (float)(characterSkillLevel - 1));
			num2 += (float)num3;
			num += (float)num3;
		}
		bool flag2 = OccupationsManager.Instance.IsSkillUsefulForAnyActiveJobOfCharacter(characterAsset, skillGUID);
		float num4 = StatusEffectManager.Instance.GetStatusEffectValueForEffectType((!isSlowLearning) ? StatusEffectEffectTypes.SkillLearningSpeed : StatusEffectEffectTypes.SkillSlowLearningSpeed, skillByGUID.GUID, characterAsset).value;
		if (flag2)
		{
			num4 += StatusEffectManager.Instance.GetStatusEffectValueForEffectType(StatusEffectEffectTypes.OccupationUsefulSkillLearningSpeed, 0uL, characterAsset).value;
		}
		(bool, float) statusEffectValueForEffectType = StatusEffectManager.Instance.GetStatusEffectValueForEffectType(StatusEffectEffectTypes.SkillLearningSpeedMultiplier, skillByGUID.GUID, characterAsset);
		if (statusEffectValueForEffectType.Item1 && !isSlowLearning)
		{
			num4 *= statusEffectValueForEffectType.Item2;
			num *= statusEffectValueForEffectType.Item2;
			if (flag2)
			{
				(bool, float) statusEffectValueForEffectType2 = StatusEffectManager.Instance.GetStatusEffectValueForEffectType(StatusEffectEffectTypes.OccupationUsefulSkillLearningSpeedMultiplier, 0uL, characterAsset);
				if (statusEffectValueForEffectType2.Item1)
				{
					num4 *= statusEffectValueForEffectType2.Item2;
					num *= statusEffectValueForEffectType.Item2;
				}
			}
		}
		(bool, float) statusEffectValueForEffectType3 = StatusEffectManager.Instance.GetStatusEffectValueForEffectType(isSlowLearning ? StatusEffectEffectTypes.SkillSlowLearningSpeedOverride : StatusEffectEffectTypes.SkillLearningSpeedOverride, skillByGUID.GUID, characterAsset);
		num2 += num4;
		num += num4;
		if (statusEffectValueForEffectType3.Item1)
		{
			num2 = statusEffectValueForEffectType3.Item2;
			num = statusEffectValueForEffectType3.Item2;
		}
		num2 = num2 / 60f * ParaTime.DeltaMinute;
		num2 = Mathf.Max(0f, num2);
		num = Mathf.Max(0f, num);
		orCreateSkillsInSaveData.CurrentLevelExperience += num2;
		orCreateSkillsInSaveData.TotalExperience += num2;
		orCreateSkillsInSaveData.LevelingSpeed = num;
		orCreateSkillsInSaveData.LevelArrowsTimer = 0.5f;
		orCreateSkillsInSaveData.IsSlowLearning = isSlowLearning;
		CheckForLevelUp(orCreateSkillsInSaveData, characterAsset, skillGUID);
		characterAsset.IsSaveDirty = true;
		return (level, currentLevelExperience, num2);
	}

	public (int, float, float) IncrementCharacterSkillBurst(AssetCharacter characterAsset, ulong skillGUID, float increment)
	{
		AssetCharacterSkillData orCreateSkillsInSaveData = GetOrCreateSkillsInSaveData(characterAsset, skillGUID);
		if (orCreateSkillsInSaveData.Level >= GetMaxLevel(skillGUID))
		{
			return (0, 0f, 0f);
		}
		Skill skillByGUID = _setting.GetSkillByGUID(skillGUID);
		if (skillByGUID == null || !skillByGUID.Enabled)
		{
			Debug.LogError($"Could not find skill with GUID {skillGUID} in the skill setting.");
			return (0, 0f, 0f);
		}
		int level = orCreateSkillsInSaveData.Level;
		float currentLevelExperience = orCreateSkillsInSaveData.CurrentLevelExperience;
		orCreateSkillsInSaveData.BurstExperience = increment;
		orCreateSkillsInSaveData.BurstLevel = level;
		orCreateSkillsInSaveData.BurstStart = currentLevelExperience;
		orCreateSkillsInSaveData.BurstValue = increment;
		increment = Mathf.Max(0f, increment);
		orCreateSkillsInSaveData.CurrentLevelExperience += increment;
		orCreateSkillsInSaveData.TotalExperience += increment;
		CheckForLevelUp(orCreateSkillsInSaveData, characterAsset, skillGUID);
		characterAsset.IsSaveDirty = true;
		return (level, currentLevelExperience, increment);
	}

	private void CheckForLevelUp(AssetCharacterSkillData skillSaveData, AssetCharacter characterAsset, ulong skillGUID)
	{
		Skills skills = Settings.Get<Skills>();
		while (skillSaveData.CurrentLevelExperience >= GetExperienceNeededToLevelUp(skillSaveData.Level))
		{
			skillSaveData.CurrentLevelExperience = Mathf.Max(0f, skillSaveData.CurrentLevelExperience - GetExperienceNeededToLevelUp(skillSaveData.Level));
			skillSaveData.Level++;
			NotificationData notificationData = new NotificationData
			{
				NotificationGUID = skills.SkillLevelUpNotification
			};
			notificationData.CharacterGUIDs = new ulong[1] { characterAsset.GUID };
			notificationData.SkillGUID = skillSaveData.Skill;
			NotificationManager.Instance.ShowNotification(notificationData);
			MemoryManager.Instance.WriteMemory(characterAsset, MemoryLogType.SkillLevelUp, new MemoryData
			{
				SkillGUID = skillGUID,
				Value = skillSaveData.Level
			});
			if (skillSaveData.Level >= GetMaxLevel(skillGUID))
			{
				skillSaveData.CurrentLevelExperience = GetExperienceNeededToLevelUp(skillSaveData.Level);
				break;
			}
		}
	}

	public AssetCharacterSkillData GetOrCreateSkillsInSaveData(AssetCharacter characterAsset, ulong skillGUID)
	{
		foreach (AssetCharacterSkillData skill in characterAsset.Data.Skills)
		{
			if (skill.Skill == skillGUID)
			{
				return skill;
			}
		}
		AssetCharacterSkillData assetCharacterSkillData = new AssetCharacterSkillData
		{
			Skill = skillGUID,
			Level = _setting.DefaultLevel,
			TotalExperience = _setting.DefaultExperience,
			CurrentLevelExperience = _setting.DefaultExperience
		};
		characterAsset.Data.Skills.Add(assetCharacterSkillData);
		characterAsset.IsSaveDirty = true;
		return assetCharacterSkillData;
	}

	public (string simpleTooltipText, string headerText, (int, string, UITooltipNumericBreakdownColorThemeType)[] effects) GetBreakdownTooltipData(Skill skill, AssetCharacter character)
	{
		Skills skills = Settings.Get<Skills>();
		BrainLogic brainLogic = Settings.Get<BrainLogic>();
		StoryCards storyCards = Settings.Get<StoryCards>();
		(bool IsLevelingSkill, float SkillLevelingSpeed, bool isSlowLearning) characterIsLevelingSkillAndSpeed = GetCharacterIsLevelingSkillAndSpeed(character, skill.GUID);
		bool item = characterIsLevelingSkillAndSpeed.IsLevelingSkill;
		float item2 = characterIsLevelingSkillAndSpeed.SkillLevelingSpeed;
		bool item3 = characterIsLevelingSkillAndSpeed.isSlowLearning;
		string text = TranslationManager.Get(skill.Description);
		if (skill.HowToImprove != 0L)
		{
			text = text + " " + TranslationManager.Get(skill.HowToImprove);
		}
		bool flag = false;
		if (skill.ParentKnowledgeSkill == 0L)
		{
			Skill[] allSkills = skills.AllSkills;
			for (int i = 0; i < allSkills.Length; i++)
			{
				if (allSkills[i].ParentKnowledgeSkill == skill.GUID)
				{
					flag = true;
					break;
				}
			}
		}
		if (flag)
		{
			text = text + "\n" + TranslationManager.Get("UISkills_KnowledgeTooltipDescription");
		}
		string item4 = "";
		List<(int, string, UITooltipNumericBreakdownColorThemeType)> list = new List<(int, string, UITooltipNumericBreakdownColorThemeType)>();
		if (item)
		{
			item4 = ((!(item2 > 0f)) ? TranslationManager.Get("UISkillItemProgressBar_NotProgressing") : (item3 ? TranslationManager.Get("SkillCurrentSlowLearningSpeed") : TranslationManager.Get("SkillCurrentLearningSpeed")));
			List<StatusEffectReturnValues> statusEffectLogicsAndDurationsByEffectType = StatusEffectManager.Instance.GetStatusEffectLogicsAndDurationsByEffectType(item3 ? StatusEffectEffectTypes.SkillSlowLearningSpeedOverride : StatusEffectEffectTypes.SkillLearningSpeedOverride, skill.GUID, character);
			if (statusEffectLogicsAndDurationsByEffectType.Count > 0)
			{
				list.Clear();
				int num = 0;
				foreach (StatusEffectReturnValues item7 in statusEffectLogicsAndDurationsByEffectType)
				{
					BrainTriggerAndLogic brainTriggerAndLogicByGUID = brainLogic.GetBrainTriggerAndLogicByGUID(item7.BrainLogic);
					string text2 = "";
					list.Add(new ValueTuple<int, string, UITooltipNumericBreakdownColorThemeType>(item2: (brainTriggerAndLogicByGUID == null) ? TranslationManager.Get("UISkillItemProgressBar_OverriddenToNoLogic", item7.Value.ToString()) : TranslationManager.Get("UISkillItemProgressBar_OverriddenTo", item7.Value.ToString(), TranslationManager.Get("BrainLogic_" + brainTriggerAndLogicByGUID.DisplayName)), item1: Mathf.RoundToInt(item7.Value), item3: (item7.Value > 0f) ? UITooltipNumericBreakdownColorThemeType.Green : ((item7.Value != 0f) ? UITooltipNumericBreakdownColorThemeType.Red : UITooltipNumericBreakdownColorThemeType.Neutral)));
					num++;
				}
			}
			else
			{
				List<StatusEffectReturnValues> statusEffectLogicsAndDurationsByEffectType2 = StatusEffectManager.Instance.GetStatusEffectLogicsAndDurationsByEffectType((!item3) ? StatusEffectEffectTypes.SkillLearningSpeed : StatusEffectEffectTypes.SkillSlowLearningSpeed, skill.GUID, character);
				if (!item3 && OccupationsManager.Instance.IsSkillUsefulForAnyActiveJobOfCharacter(character, skill.GUID))
				{
					statusEffectLogicsAndDurationsByEffectType2.AddRange(StatusEffectManager.Instance.GetStatusEffectLogicsAndDurationsByEffectType(StatusEffectEffectTypes.OccupationUsefulSkillLearningSpeed, 0uL, character));
				}
				int count = statusEffectLogicsAndDurationsByEffectType2.Count;
				List<StatusEffectReturnValues> statusEffectLogicsAndDurationsByEffectType3 = StatusEffectManager.Instance.GetStatusEffectLogicsAndDurationsByEffectType(StatusEffectEffectTypes.SkillLearningSpeedMultiplier, skill.GUID, character);
				bool flag2 = statusEffectLogicsAndDurationsByEffectType3.Count > 0;
				statusEffectLogicsAndDurationsByEffectType2.AddRange(statusEffectLogicsAndDurationsByEffectType3);
				int num2 = 0;
				if (skill.ParentKnowledgeSkill != 0L)
				{
					num2 = Mathf.FloorToInt((float)(GetCharacterSkillLevel(character, skill.ParentKnowledgeSkill) - 1) * skills.KnowledgeBonusPerLevel);
				}
				list.Clear();
				int num3 = Mathf.RoundToInt(item3 ? skills.SkillExperienceUnitsSlowGainedPerHour : skills.SkillExperienceUnitsGainedPerHour);
				list.Add((num3, "SkillBaseLearningSpeed", (num3 > 0) ? UITooltipNumericBreakdownColorThemeType.Green : ((num3 != 0) ? UITooltipNumericBreakdownColorThemeType.Red : UITooltipNumericBreakdownColorThemeType.Neutral)));
				int num4 = 1;
				if (num2 > 0)
				{
					list.Add((num2, TranslationManager.Get("UISkill_KnowledgeBonus"), UITooltipNumericBreakdownColorThemeType.Green));
					num4++;
				}
				for (int j = 0; j < statusEffectLogicsAndDurationsByEffectType2.Count; j++)
				{
					StatusEffectReturnValues statusEffectReturnValues = statusEffectLogicsAndDurationsByEffectType2[j];
					if (Mathf.RoundToInt(statusEffectReturnValues.Value) != 0)
					{
						BrainTriggerAndLogic brainTriggerAndLogicByGUID2 = brainLogic.GetBrainTriggerAndLogicByGUID(statusEffectReturnValues.BrainLogic);
						StoryCard storyCardByGUID = storyCards.GetStoryCardByGUID(statusEffectReturnValues.StoryCard);
						string item5 = "---";
						if (brainTriggerAndLogicByGUID2 != null)
						{
							item5 = TranslationManager.Get("BrainLogic_" + brainTriggerAndLogicByGUID2.DisplayName);
						}
						else if (storyCardByGUID != null)
						{
							item5 = TranslationManager.Get("StoryCard_" + storyCardByGUID.DisplayName);
						}
						UITooltipNumericBreakdownColorThemeType item6 = UITooltipNumericBreakdownColorThemeType.Neutral;
						if (flag2 && j >= count)
						{
							item6 = UITooltipNumericBreakdownColorThemeType.GreenMultiplier;
						}
						else if (statusEffectReturnValues.Value > 0f)
						{
							item6 = UITooltipNumericBreakdownColorThemeType.Green;
						}
						else if (statusEffectReturnValues.Value < 0f)
						{
							item6 = UITooltipNumericBreakdownColorThemeType.Red;
						}
						list.Add((Mathf.RoundToInt(statusEffectReturnValues.Value), item5, item6));
						num4++;
					}
				}
			}
		}
		if (GetOrCreateSkillsInSaveData(character, skill.GUID).Level >= GetMaxLevel(skill.GUID))
		{
			text = text + "\n\n" + TranslationManager.Get("SkillMaxLevel");
		}
		else
		{
			int num5 = Mathf.FloorToInt(GetCharacterExperienceInCurrentLevel(character, skill.GUID));
			int num6 = Mathf.CeilToInt(GetExperienceNeededToLevelUp(GetCharacterSkillLevel(character, skill.GUID)));
			text = text + "\n\n" + TranslationManager.Get("UISkill_ExperienceToLevelUp", num5.ToString(), num6.ToString());
		}
		return (simpleTooltipText: text, headerText: item4, effects: list.ToArray());
	}

	public ulong GetLastSkillPracticed(AssetCharacter character, bool checkSkillCharacterRequirement = false)
	{
		Skills skills = null;
		if (checkSkillCharacterRequirement)
		{
			skills = Settings.Get<Skills>();
		}
		List<ulong> list = new List<ulong>();
		float num = 0f;
		for (int num2 = character.Data.MemoryLogSaveData.Count - 1; num2 >= 0; num2--)
		{
			AssetCharacterMemoryLogSaveData assetCharacterMemoryLogSaveData = character.Data.MemoryLogSaveData[num2];
			if (assetCharacterMemoryLogSaveData.EndTime < num)
			{
				break;
			}
			if (assetCharacterMemoryLogSaveData.MemoryLogType != MemoryLogType.IsLearningSkill)
			{
				continue;
			}
			if (checkSkillCharacterRequirement)
			{
				Skill skillByGUID = skills.GetSkillByGUID(assetCharacterMemoryLogSaveData.Data.SkillGUID);
				if (!CharacterManager.Instance.CharacterHasCharacterRequirement(character.GUID, skillByGUID.RestrictedToRequirements))
				{
					continue;
				}
			}
			list.Add(assetCharacterMemoryLogSaveData.Data.SkillGUID);
			num = assetCharacterMemoryLogSaveData.EndTime;
		}
		if (list.Count == 0)
		{
			return 0uL;
		}
		ulong num3 = 0uL;
		if (list.Count == 1)
		{
			num3 = list[0];
		}
		else
		{
			Skills skills2 = Settings.Get<Skills>();
			foreach (ulong item in list)
			{
				Skill skillByGUID2 = skills2.GetSkillByGUID(item);
				if (skillByGUID2 != null && skillByGUID2.Enabled && skillByGUID2.ParentKnowledgeSkill != 0L)
				{
					num3 = item;
					break;
				}
			}
			if (num3 == 0L)
			{
				num3 = list[0];
			}
		}
		return num3;
	}

	private void AddSkinPackFromList(SkillSkinPack[] skinPacks, AssetCharacter character)
	{
		List<SkillSkinPack> list = new List<SkillSkinPack>();
		ContextData data = new ContextData
		{
			CharacterGUID = character.GUID
		};
		foreach (SkillSkinPack skillSkinPack in skinPacks)
		{
			bool flag = true;
			if (skillSkinPack.Requirements != null)
			{
				ContextRequirement[] requirements = skillSkinPack.Requirements;
				foreach (ContextRequirement requirement in requirements)
				{
					if (!ContextEvaluationManager.Instance.Evaluate(requirement, data))
					{
						flag = false;
						break;
					}
				}
			}
			if (flag)
			{
				list.Add(skillSkinPack);
			}
		}
		if (list.Count != 0)
		{
			SkillSkinPack skillSkinPack2 = list[UnityEngine.Random.Range(0, list.Count)];
			character.Data.KnownSkins.AddRange(skillSkinPack2.SkinList.GetEnumerable());
		}
	}

	public void AddNewSkins(AssetCharacter character, Skill skill, int lastLevelLearned, int currentLevel)
	{
		Skins skins = Settings.Get<Skins>();
		Skills skills = Settings.Get<Skills>();
		AssetCharacterSkillData orCreateSkillsInSaveData = GetOrCreateSkillsInSaveData(character, skill.GUID);
		for (int i = lastLevelLearned; i < currentLevel; i++)
		{
			if (i == 0)
			{
				if (skill.InitialSkinsPacks != null)
				{
					AddSkinPackFromList(skill.InitialSkinsPacks, character);
				}
				if (skill.ExtraInitialSkinsPacks != null)
				{
					AddSkinPackFromList(skill.ExtraInitialSkinsPacks, character);
				}
				continue;
			}
			int num = i + 1;
			ulong levelUpSkinTypes = skill.LevelUpSkinTypes;
			List<Skin> skinsByType = skins.GetSkinsByType(levelUpSkinTypes);
			for (int num2 = skinsByType.Count - 1; num2 >= 0; num2--)
			{
				if (character.Data.KnownSkins.Contains(skinsByType[num2].GUID) || !skinsByType[num2].IsVisibleInSkinSelectionMenu)
				{
					skinsByType.RemoveAt(num2);
				}
				else
				{
					SkinProperty property = skinsByType[num2].GetProperty(skill.LevelUpSkinProperty);
					if (property == null || property.SkillRequirement != skill.GUID)
					{
						skinsByType.RemoveAt(num2);
					}
					else if (property.SkillLevelRequirement < num || property.SkillLevelRequirement > num + skill.SkinLevelDifference)
					{
						skinsByType.RemoveAt(num2);
					}
				}
			}
			if (skinsByType.Count != 0)
			{
				Skin skin = skinsByType[UnityEngine.Random.Range(0, skinsByType.Count)];
				NotificationData notificationData = new NotificationData
				{
					NotificationGUID = skills.SkinLearnedNotification
				};
				notificationData.CharacterGUIDs = new ulong[1] { character.GUID };
				notificationData.SkinGUID = skin.GUID;
				notificationData.SkinTypeGUID = skin.SkinType;
				NotificationManager.Instance.ShowNotification(notificationData);
				character.Data.KnownSkins.Add(skin.GUID);
			}
		}
		orCreateSkillsInSaveData.LastLearnedSkinPackLevel = currentLevel;
		character.IsSaveDirty = true;
	}
}
