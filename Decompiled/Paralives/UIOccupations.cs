using System.Collections.Generic;
using Paralives.UIAnimations;
using Setting;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class UIOccupations : UIWindow
{
	[Header("References")]
	public UIList UIListOccupations;

	public GameObject PanelHasOccupations;

	public GameObject PanelNoOccupation;

	public TranslatedText LabelNoOccupation;

	public UIOccupationsSchedule UIOccupationsSchedule;

	public AnimationPulseScale RankAnimation;

	public AnimationPulseScale SalaryAnimation;

	public AnimationPulseScale WorkingHoursAnimation;

	public RectTransform RectToRebuild;

	[Header("Selected Occupation")]
	public TranslatedText LabelPositionName;

	public TranslatedText LabelRank;

	public TranslatedText LabelCompanyName;

	public TooltipOpenerCompanyInfo TooltipOpenerCompanyInfo;

	public TranslatedText LabelSalary;

	public TextMeshProUGUI LabelVacationDays;

	public TooltipOpenerSimple TooltipVacationDays;

	public GameObject ButtonRequestVacationDay;

	public GameObject PanelFooter;

	[Header("Upgrades")]
	public GameObject PanelUpgradeAvailable;

	public GameObject RedNotificationNumber;

	public TextMeshProUGUI LabelRedNotificationNumberOnUpgradeButton;

	public UIContainer PanelUpgradeSelection;

	public TextMeshProUGUI LabelUpgradeAvailableCount;

	public UIList UIListCurrentlyOfferedUpgrades;

	public UIList UIListTasks;

	[Header("Expertises and Extras")]
	public TranslatedText LabelExpertise;

	public UIList UIListExpertises;

	public UIList UIListExtras;

	public GameObject HeaderExpertises;

	public GameObject ContainerExpertises;

	public GameObject NoExpertiseYet;

	public GameObject NoExtraYet;

	[Header("Job Performance and Strikes")]
	public UIList UIListStrikes;

	public UIList UIListPerformanceDataItems;

	public TranslatedText LabelJobPerformance;

	public GameObject PanelJobPerformance;

	public Transform JobPerformanceArrow;

	public Image ImageJobPerformanceFailTresholdFilling;

	public TextMeshProUGUI LabelJobPerformanceAmount;

	public TooltipOpenerSimple TooltipStrikes;

	public TextMeshProUGUI LabelStrikeCount;

	public TooltipOpenerNumericBreakdown TooltipJobPerformanceNumericBreakdown;

	public TooltipOpenerSimple TooltipPerformance;

	private ulong _lastSelectedCharacter;

	public int SelectedOccupationIndex { get; private set; }

	public ulong UnlockableToAnimateAfterUpgrade { get; private set; }

	public ulong OccupationWantToAnimateAfterGettingNewTask { get; set; }

	private void Update()
	{
		if (!base.IsVisible)
		{
			if (PanelUpgradeSelection.IsVisible)
			{
				PanelUpgradeSelection.Hide();
			}
			return;
		}
		ulong selectedCharacterGUID = PlayerManager.Instance.Players[base.PlayerOwnerIndex].GetSelectedCharacterGUID();
		if (_lastSelectedCharacter != selectedCharacterGUID && PanelUpgradeSelection.IsVisible)
		{
			PanelUpgradeSelection.Hide();
		}
		_lastSelectedCharacter = selectedCharacterGUID;
		AssetCharacter character = AssetManager.Instance.GetCharacter(selectedCharacterGUID);
		List<AssetCharacterOccupationData> occupations = character.Data.Occupations;
		Occupations occupations2 = Settings.Get<Occupations>();
		bool flag = occupations != null && occupations.Count >= 1;
		if (flag && !occupations2.ShowPastOccupations)
		{
			bool flag2 = false;
			foreach (AssetCharacterOccupationData item in occupations)
			{
				if (item.IsActive)
				{
					flag2 = true;
					break;
				}
			}
			flag = flag2;
		}
		PanelHasOccupations.SetActive(flag);
		LifeStage currentLifeStageOfCharacter = LifeStageManager.Instance.GetCurrentLifeStageOfCharacter(character.GUID);
		LifeStage lifeStageByGUID = Settings.Get<LifeStages>().GetLifeStageByGUID(occupations2.MinimumLifestageForOccupation);
		if (lifeStageByGUID != null && currentLifeStageOfCharacter.StartAge < lifeStageByGUID.StartAge)
		{
			LabelNoOccupation.Key = "UIOccupations_BabiesToddlers";
		}
		else
		{
			LabelNoOccupation.Key = "UIOccupations_Occupationless";
		}
		PanelNoOccupation.SetActive(!flag);
		if (!flag)
		{
			return;
		}
		int num = 0;
		for (int i = 0; i < occupations.Count; i++)
		{
			if (occupations[i].IsActive || occupations2.ShowPastOccupations)
			{
				UIOccupationItem itemAtIndex = UIListOccupations.GetItemAtIndex<UIOccupationItem>(num);
				itemAtIndex.Refresh(character, i);
				itemAtIndex.IsOn = itemAtIndex.IndexInCharacterData == SelectedOccupationIndex;
				num++;
			}
		}
		UIListOccupations.DeactivateAndPoolAllItemsAtIndexAndAfter(num);
		UpdateSelectedOccupation();
	}

	private bool SelectFirstPossibleOccupation(AssetCharacter character)
	{
		Occupations occupations = Settings.Get<Occupations>();
		for (int i = 0; i < character.Data.Occupations.Count; i++)
		{
			AssetCharacterOccupationData assetCharacterOccupationData = character.Data.Occupations[i];
			if (occupations.ShowPastOccupations || (!occupations.ShowPastOccupations && assetCharacterOccupationData.IsActive))
			{
				SetSelectedOccupation(i);
				return true;
			}
		}
		return false;
	}

	private void UpdateSelectedOccupation()
	{
		ulong selectedCharacterGUID = PlayerManager.Instance.Players[base.PlayerOwnerIndex].GetSelectedCharacterGUID();
		AssetCharacter character = AssetManager.Instance.GetCharacter(selectedCharacterGUID);
		Occupations occupations = Settings.Get<Occupations>();
		bool flag = true;
		if (SelectedOccupationIndex == -1 || SelectedOccupationIndex >= character.Data.Occupations.Count)
		{
			flag = SelectFirstPossibleOccupation(character);
		}
		AssetCharacterOccupationData assetCharacterOccupationData = character.Data.Occupations[SelectedOccupationIndex];
		if (!occupations.ShowPastOccupations && !assetCharacterOccupationData.IsActive)
		{
			flag = SelectFirstPossibleOccupation(character);
		}
		if (!flag)
		{
			SelectedOccupationIndex = -1;
			return;
		}
		Occupation occupationByGUID = occupations.GetOccupationByGUID(assetCharacterOccupationData.Occupation);
		LabelPositionName.SetGenderGUID(PersonalityManager.Instance.GetGenderFromPronouns(character));
		LabelPositionName.Key = "OccupationName_" + occupationByGUID.DisplayName;
		if (occupationByGUID.Type == SchoolJobTypes.Job)
		{
			LabelExpertise.Key = "UIOccupations_LabelExpertises";
			LabelRank.Key = "UIOccupations_Rank";
			LabelRank.SetParameters(assetCharacterOccupationData.Level.ToString());
		}
		else if (occupationByGUID.Type == SchoolJobTypes.School)
		{
			LabelExpertise.Key = "UIOccupations_LabelSubjects";
			LabelRank.Key = "UIOccupations_Grade";
			LabelRank.SetParameters(TranslationManager.Get("UIOccupations_GradeLevel" + OccupationsManager.Instance.GetAverageGrade(character, occupationByGUID)) ?? "");
		}
		Company companyByGUID = occupations.GetCompanyByGUID(occupationByGUID.Company);
		if (companyByGUID != null)
		{
			LabelCompanyName.Key = "CompanyName_" + companyByGUID.DisplayName;
		}
		TooltipOpenerCompanyInfo.CompanyGUID = occupationByGUID.Company;
		LabelSalary.SetParameters(OccupationsManager.Instance.GetTotalSalaryForOccupation(character, SelectedOccupationIndex).ToString() ?? "");
		LabelSalary.gameObject.SetActive(occupationByGUID.Type == SchoolJobTypes.Job);
		UIOccupationsSchedule.Refresh(character, SelectedOccupationIndex);
		string text = assetCharacterOccupationData.NumberOfVacationDaysAvailable.ToString();
		TooltipVacationDays.SetTranslationParameters(text);
		LabelVacationDays.text = text;
		ButtonRequestVacationDay.SetActive(occupationByGUID.Type == SchoolJobTypes.Job || (occupationByGUID.Type == SchoolJobTypes.School && character.Data.Occupations[SelectedOccupationIndex].NumberOfVacationDaysAvailable > 0));
		bool flag2 = assetCharacterOccupationData.PendingUpgradeCount > 0;
		PanelUpgradeAvailable.SetActive(flag2);
		LabelRedNotificationNumberOnUpgradeButton.text = assetCharacterOccupationData.PendingUpgradeCount.ToString() ?? "";
		if (flag2)
		{
			LabelUpgradeAvailableCount.text = assetCharacterOccupationData.PendingUpgradeCount.ToString();
		}
		TooltipPerformance.TranslationKeyOfTextToShow = ((occupationByGUID.Type == SchoolJobTypes.Job) ? "UIOccupations_TooltipJobPerformance" : "UIOccupations_TooltipAcademicPerformance");
		TooltipStrikes.TranslationKeyOfTextToShow = ((occupationByGUID.Type == SchoolJobTypes.Job) ? "UIOccupations_TooltipJobPerformanceStrikes" : "UIOccupations_TooltipAcademicPerformanceStrikes");
		float jobPerformanceThresholdForStrike = OccupationsManager.Instance.GetJobPerformanceThresholdForStrike(character.GUID, SelectedOccupationIndex);
		ImageJobPerformanceFailTresholdFilling.fillAmount = jobPerformanceThresholdForStrike * 0.01f;
		JobPerformanceArrow.localEulerAngles = new Vector3(0f, 0f, (float)assetCharacterOccupationData.JobPerformance * -1.8f);
		LabelJobPerformanceAmount.text = assetCharacterOccupationData.JobPerformance + "%";
		int index = 0;
		foreach (AssetCharacterStatusEffectSaveData statusEffectSaveDatum in character.Data.StatusEffectSaveData)
		{
			if (statusEffectSaveDatum.OccupationIndex != SelectedOccupationIndex)
			{
				continue;
			}
			StatusEffect statusEffectByGUID = Settings.Get<StatusEffects>().GetStatusEffectByGUID(statusEffectSaveDatum.StatusEffectGUID);
			if (statusEffectByGUID == null || statusEffectByGUID.Effects == null)
			{
				continue;
			}
			StatusEffectEffect[] effects = statusEffectByGUID.Effects;
			foreach (StatusEffectEffect statusEffectEffect in effects)
			{
				if (statusEffectEffect.EffectType == StatusEffectEffectTypes.ChangeJobPerformance && statusEffectEffect.ContextVariable != null && statusEffectEffect.ContextVariable.Type == ContextRequirementType.EmotionsForJobPerformance)
				{
					int num = Mathf.RoundToInt(statusEffectEffect.Multiplier * ContextEvaluationManager.Instance.EvaluateFloat(statusEffectEffect.ContextVariable, new ContextData
					{
						CharacterGUID = character.GUID,
						OccupationIndex = SelectedOccupationIndex
					}));
					if (num > 0)
					{
						UIListPerformanceDataItems.GetItemAtIndex<UIOccupationsJobPerformanceDataItem>(index++).Refresh("UIOccupations_JobPerformanceDataItem_Mood", "UIOccupations_JobPerformanceDataItem_MoodGreat", isGood: true);
					}
					else if (num == 0)
					{
						UIListPerformanceDataItems.GetItemAtIndex<UIOccupationsJobPerformanceDataItem>(index++).Refresh("UIOccupations_JobPerformanceDataItem_Mood", "UIOccupations_JobPerformanceDataItem_MoodOkay", isGood: true);
					}
					else
					{
						UIListPerformanceDataItems.GetItemAtIndex<UIOccupationsJobPerformanceDataItem>(index++).Refresh("UIOccupations_JobPerformanceDataItem_Mood", "UIOccupations_JobPerformanceDataItem_MoodBad", isGood: false);
					}
				}
			}
		}
		if (occupationByGUID.UsefulSkills != null && occupationByGUID.UsefulSkills.Length != 0)
		{
			UsefulSkill[] usefulSkills = occupationByGUID.UsefulSkills;
			foreach (UsefulSkill usefulSkill in usefulSkills)
			{
				Skill skillByGUID = Settings.Get<Skills>().GetSkillByGUID(usefulSkill.Skill);
				if (skillByGUID != null)
				{
					int appropriateLevelForSkill = OccupationsManager.Instance.GetAppropriateLevelForSkill(character, SelectedOccupationIndex, skillByGUID.GUID);
					int characterSkillLevel = SkillManager.Instance.GetCharacterSkillLevel(character, usefulSkill.Skill);
					string labelKey = "SkillName_" + skillByGUID.DisplayName;
					UIListPerformanceDataItems.GetItemAtIndex<UIOccupationsJobPerformanceDataItem>(index++).Refresh(labelKey, "UIOccupations_JobPerformanceDataItem_Skill", characterSkillLevel >= appropriateLevelForSkill, new string[2]
					{
						characterSkillLevel.ToString() ?? "",
						appropriateLevelForSkill.ToString() ?? ""
					});
				}
			}
		}
		UIListPerformanceDataItems.DeactivateAndPoolAllItemsAtIndexAndAfter(index);
		int maxNumberOfStrikesToGetFired = occupations.GetMaxNumberOfStrikesToGetFired(character, SelectedOccupationIndex);
		TooltipStrikes.SetTranslationParameters(maxNumberOfStrikesToGetFired.ToString() ?? "");
		LabelStrikeCount.text = $"{assetCharacterOccupationData.NumberOfStrikes} / {maxNumberOfStrikesToGetFired}";
		if (assetCharacterOccupationData.NumberOfStrikes == 0)
		{
			UIListStrikes.DeactivateAndPoolAllItems();
		}
		else
		{
			int index2 = 0;
			for (int j = 0; j < maxNumberOfStrikesToGetFired; j++)
			{
				bool activeStrike = false;
				float expiresIn = 0f;
				if (j < assetCharacterOccupationData.TimestampsOfStrikes.Count)
				{
					expiresIn = assetCharacterOccupationData.TimestampsOfStrikes[j] + occupations.CleanStrikesAfter - ParaTime.TotalMinutes;
					activeStrike = true;
				}
				UIListStrikes.GetItemAtIndex<UIOccupationsStrike>(index2++).Refresh(activeStrike, expiresIn);
			}
			UIListStrikes.DeactivateAndPoolAllItemsAtIndexAndAfter(index2);
		}
		UpdateJobPerformanceBreakdownTooltip(character, assetCharacterOccupationData, SelectedOccupationIndex);
		int index3 = 0;
		foreach (AssetCharacterWantData want in character.Data.Wants)
		{
			if (want.OccupationGUID == occupationByGUID.GUID)
			{
				UIListTasks.GetItemAtIndex<UIOccupationsTaskItem>(index3++).Refresh(want, occupations.TimeToFinishTasks);
			}
		}
		UIListTasks.DeactivateAndPoolAllItemsAtIndexAndAfter(index3);
		index3 = 0;
		if (PanelUpgradeSelection.IsVisible)
		{
			if (occupations.ShowAllAvailableExtras)
			{
				foreach (ulong allOccupationUpgrade in OccupationsManager.Instance.GetAllOccupationUpgrades(character, SelectedOccupationIndex))
				{
					UIListCurrentlyOfferedUpgrades.GetItemAtIndex<UIOccupationUnlockableItem>(index3++).InitForUIOccupations(this, inUpgradeSelectionMode: true, allOccupationUpgrade);
				}
			}
			else
			{
				var (num2, num3, num4, num5) = OccupationsManager.Instance.GetGeneratedRandomExpertiseAndExtraForOccupationUpgrade(character, SelectedOccupationIndex);
				if (occupationByGUID.Type == SchoolJobTypes.Job)
				{
					UIListCurrentlyOfferedUpgrades.GetItemAtIndex<UIOccupationUnlockableItem>(index3++).InitForUIOccupations(this, inUpgradeSelectionMode: true, 0uL);
				}
				if (num2 != 0)
				{
					UIListCurrentlyOfferedUpgrades.GetItemAtIndex<UIOccupationUnlockableItem>(index3++).InitForUIOccupations(this, inUpgradeSelectionMode: true, num2);
				}
				if (occupationByGUID.Type == SchoolJobTypes.School && num3 != 0)
				{
					UIListCurrentlyOfferedUpgrades.GetItemAtIndex<UIOccupationUnlockableItem>(index3++).InitForUIOccupations(this, inUpgradeSelectionMode: true, num3);
				}
				if (num4 != 0)
				{
					UIListCurrentlyOfferedUpgrades.GetItemAtIndex<UIOccupationUnlockableItem>(index3++).InitForUIOccupations(this, inUpgradeSelectionMode: true, num4);
				}
				if (occupationByGUID.Type == SchoolJobTypes.Job && num5 != 0)
				{
					UIListCurrentlyOfferedUpgrades.GetItemAtIndex<UIOccupationUnlockableItem>(index3++).InitForUIOccupations(this, inUpgradeSelectionMode: true, num5);
				}
			}
		}
		UIListCurrentlyOfferedUpgrades.DeactivateAndPoolAllItemsAtIndexAndAfter(index3);
		HeaderExpertises.SetActive(occupationByGUID.Type == SchoolJobTypes.School);
		ContainerExpertises.SetActive(occupationByGUID.Type == SchoolJobTypes.School);
		NoExpertiseYet.SetActive(occupationByGUID.Type == SchoolJobTypes.School);
		if (occupationByGUID.Type == SchoolJobTypes.School)
		{
			index3 = 0;
			foreach (AssetCharacterOccupationUnlockableData occupationExpertise in character.Data.OccupationExpertises)
			{
				if (occupationByGUID.Unlockables == null)
				{
					continue;
				}
				PossibleUnlockable[] unlockables = occupationByGUID.Unlockables;
				foreach (PossibleUnlockable possibleUnlockable in unlockables)
				{
					if (occupationExpertise.OccupationUnlockable == possibleUnlockable.Unlockable)
					{
						UIListExpertises.GetItemAtIndex<UIOccupationUnlockableItem>(index3++).InitForUIOccupations(this, inUpgradeSelectionMode: false, occupationExpertise.OccupationUnlockable);
					}
				}
			}
			UIListExpertises.DeactivateAndPoolAllItemsAtIndexAndAfter(index3);
			NoExpertiseYet.SetActive(index3 == 0);
		}
		int maxNumberOfExtraSlots = occupations.GetMaxNumberOfExtraSlots(character, SelectedOccupationIndex);
		for (int k = 0; k < maxNumberOfExtraSlots; k++)
		{
			if (assetCharacterOccupationData.Extras.Count > k)
			{
				AssetCharacterOccupationUnlockableData assetCharacterOccupationUnlockableData = assetCharacterOccupationData.Extras[k];
				UIOccupationUnlockableItem orReplaceItemAtIndex = UIListExtras.GetOrReplaceItemAtIndex<UIOccupationUnlockableItem>(k);
				orReplaceItemAtIndex.InitForUIOccupations(this, inUpgradeSelectionMode: false, assetCharacterOccupationUnlockableData.OccupationUnlockable);
				orReplaceItemAtIndex.transform.SetSiblingIndex(k);
			}
			else
			{
				UIListExtras.GetOrReplaceItemAtIndex<UIOccupationUnlockableItemEmpty>(k).transform.SetSiblingIndex(k);
			}
		}
		index3 = maxNumberOfExtraSlots;
		UIListExtras.DeactivateAndPoolAllItemsAtIndexAndAfter(index3);
		NoExtraYet.SetActive(index3 == 0);
		if (UnlockableToAnimateAfterUpgrade != 0L)
		{
			for (int l = 0; l < UIListExpertises.CurrentItems.Count; l++)
			{
				UIOccupationUnlockableItem itemAtIndex = UIListExpertises.GetItemAtIndex<UIOccupationUnlockableItem>(l);
				if (itemAtIndex.OccupationUnlockable.GUID == UnlockableToAnimateAfterUpgrade)
				{
					itemAtIndex.GetComponent<AnimationPulseScale>().Play();
					UnlockableToAnimateAfterUpgrade = 0uL;
					break;
				}
			}
			for (int m = 0; m < UIListExtras.CurrentItems.Count; m++)
			{
				UIOccupationUnlockableItem itemAtIndex2 = UIListExtras.GetItemAtIndex<UIOccupationUnlockableItem>(m);
				if (itemAtIndex2 != null && itemAtIndex2.OccupationUnlockable.GUID == UnlockableToAnimateAfterUpgrade)
				{
					itemAtIndex2.GetComponent<AnimationPulseScale>().Play();
					UnlockableToAnimateAfterUpgrade = 0uL;
					break;
				}
			}
		}
		if (OccupationWantToAnimateAfterGettingNewTask != 0L)
		{
			for (int n = 0; n < UIListTasks.CurrentItems.Count; n++)
			{
				UIOccupationsTaskItem itemAtIndex3 = UIListTasks.GetItemAtIndex<UIOccupationsTaskItem>(n);
				if (itemAtIndex3.WantGUID == OccupationWantToAnimateAfterGettingNewTask)
				{
					itemAtIndex3.GetComponent<AnimationPulseScale>().Play();
					OccupationWantToAnimateAfterGettingNewTask = 0uL;
				}
			}
		}
		PanelFooter.SetActive(occupationByGUID.Type == SchoolJobTypes.Job);
		LayoutRebuilder.MarkLayoutForRebuild(RectToRebuild);
	}

	private void UpdateJobPerformanceBreakdownTooltip(AssetCharacter character, AssetCharacterOccupationData occupationData, int occupationIndex)
	{
		if (!TooltipJobPerformanceNumericBreakdown.IsTooltipVisible)
		{
			return;
		}
		Occupations occupations = Settings.Get<Occupations>();
		UITooltipNumericBreakdown uITooltipNumericBreakdown = TooltipJobPerformanceNumericBreakdown.UITooltipNumericBreakdown;
		Occupation occupationByGUID = occupations.GetOccupationByGUID(occupationData.Occupation);
		uITooltipNumericBreakdown.TranslatedTextTitle.Key = ((occupationByGUID.Type == SchoolJobTypes.Job) ? "UIOccupationsJobPerformanceTooltip_Title" : "UIOccupationsJobPerformanceTooltip_TitleForSchool");
		int index = 0;
		ulong selectedCharacterGUID = PlayerManager.Instance.Players[base.PlayerOwnerIndex].GetSelectedCharacterGUID();
		ContextData data = new ContextData
		{
			CharacterGUID = selectedCharacterGUID,
			OccupationIndex = SelectedOccupationIndex
		};
		uITooltipNumericBreakdown.UIListBreakdownItems.GetItemAtIndex<UITooltipNumericBreakdownItem>(index++).Init(uITooltipNumericBreakdown, occupations.BaseJobPerformance, TranslationManager.Get("UIOccupationsJobPerformanceTooltip_BaseRate"), UITooltipNumericBreakdownColorThemeType.Neutral);
		int num = occupations.BaseJobPerformance;
		foreach (AssetCharacterStatusEffectSaveData statusEffectSaveDatum in character.Data.StatusEffectSaveData)
		{
			if (statusEffectSaveDatum.OccupationIndex != -1 && statusEffectSaveDatum.OccupationIndex != occupationIndex)
			{
				continue;
			}
			BrainTriggerAndLogic brainTriggerAndLogicByGUID = Settings.Get<BrainLogic>().GetBrainTriggerAndLogicByGUID(statusEffectSaveDatum.BrainLogicWhoGaveIt);
			TogetherCard cardByGUID = Settings.Get<Together>().GetCardByGUID(statusEffectSaveDatum.TogetherCardWhoGaveIt);
			StatusEffect statusEffectByGUID = Settings.Get<StatusEffects>().GetStatusEffectByGUID(statusEffectSaveDatum.StatusEffectGUID);
			StoryCard storyCardByGUID = Settings.Get<StoryCards>().GetStoryCardByGUID(statusEffectSaveDatum.StorycardWhoGaveIt);
			OccupationUnlockable occupationUnlockableByGUID = occupations.GetOccupationUnlockableByGUID(statusEffectSaveDatum.OccupationUnlockableWhoGaveIt);
			if (statusEffectByGUID == null || statusEffectByGUID.Effects == null)
			{
				continue;
			}
			StatusEffectEffect[] effects = statusEffectByGUID.Effects;
			foreach (StatusEffectEffect statusEffectEffect in effects)
			{
				if (statusEffectEffect.EffectType != StatusEffectEffectTypes.ChangeJobPerformance)
				{
					continue;
				}
				string translationKey = TranslationManager.Get("StatusEffect_" + statusEffectByGUID.DisplayName);
				if (cardByGUID != null)
				{
					translationKey = TranslationManager.Get("TogetherCard_" + cardByGUID.DisplayName);
				}
				else if (brainTriggerAndLogicByGUID != null)
				{
					translationKey = TranslationManager.Get("BrainLogic_" + brainTriggerAndLogicByGUID.DisplayName);
				}
				else if (occupationUnlockableByGUID != null)
				{
					translationKey = TranslationManager.Get("OccupationUnlockableName_" + occupationUnlockableByGUID.DisplayName);
				}
				else if (storyCardByGUID != null)
				{
					translationKey = TranslationManager.Get("TooltipBreakdown_FromStorycard") + TranslationManager.Get("StoryCard_" + storyCardByGUID.DisplayName);
				}
				if (statusEffectEffect.BasedOnVariable)
				{
					int num2 = Mathf.RoundToInt(statusEffectEffect.Multiplier * ContextEvaluationManager.Instance.EvaluateFloat(statusEffectEffect.ContextVariable, data));
					if (num2 != 0)
					{
						num += num2;
						UITooltipNumericBreakdownColorThemeType amountTheme = ((num2 > 0) ? UITooltipNumericBreakdownColorThemeType.Green : ((num2 != 0) ? UITooltipNumericBreakdownColorThemeType.Red : UITooltipNumericBreakdownColorThemeType.Neutral));
						uITooltipNumericBreakdown.UIListBreakdownItems.GetItemAtIndex<UITooltipNumericBreakdownItem>(index++).Init(uITooltipNumericBreakdown, num2, translationKey, amountTheme);
					}
				}
				else if (Mathf.RoundToInt(statusEffectEffect.Value) != 0)
				{
					int num3 = Mathf.RoundToInt(statusEffectEffect.Value);
					num += num3;
					UITooltipNumericBreakdownColorThemeType amountTheme2 = ((num3 > 0) ? UITooltipNumericBreakdownColorThemeType.Green : ((num3 != 0) ? UITooltipNumericBreakdownColorThemeType.Red : UITooltipNumericBreakdownColorThemeType.Neutral));
					uITooltipNumericBreakdown.UIListBreakdownItems.GetItemAtIndex<UITooltipNumericBreakdownItem>(index++).Init(uITooltipNumericBreakdown, num3, translationKey, amountTheme2);
				}
			}
		}
		uITooltipNumericBreakdown.RefreshHeader($"{num}%", UITooltipNumericBreakdownColorThemeType.Blue);
		uITooltipNumericBreakdown.UIListBreakdownItems.DeactivateAndPoolAllItemsAtIndexAndAfter(index);
		uITooltipNumericBreakdown.TooltipPlacement.Place(TooltipJobPerformanceNumericBreakdown.RectTransform);
	}

	public void SetSelectedOccupation(int indexInCharacterData)
	{
		PanelUpgradeSelection.IsVisible = false;
		SelectedOccupationIndex = indexInCharacterData;
	}

	public void OnClickRequestVacationDay()
	{
		ulong selectedCharacterGUID = PlayerManager.Instance.Players[base.PlayerOwnerIndex].GetSelectedCharacterGUID();
		AssetCharacter character = AssetManager.Instance.GetCharacter(selectedCharacterGUID);
		if (character.Data.Occupations[SelectedOccupationIndex].NumberOfVacationDaysAvailable > 0)
		{
			UI.Get<UIPrompt>(base.PlayerOwnerIndex).ShowYesNo("", "UIPrompt_TakeVacationDayQuestion", delegate
			{
				OccupationsManager.Instance.RequestVacationDay(character, SelectedOccupationIndex);
			}, defaultIsYes: true, null, 0uL, 0uL);
		}
		else
		{
			UI.Get<UIPrompt>(base.PlayerOwnerIndex).ShowYesNo("", "UIPrompt_TakeUnpaidVacationDayQuestion", delegate
			{
				OccupationsManager.Instance.RequestVacationDay(character, SelectedOccupationIndex, isPaid: false);
			}, defaultIsYes: true, null, 0uL, 0uL);
		}
	}

	public void AnimateNewTask(ulong wantGUID)
	{
		OccupationWantToAnimateAfterGettingNewTask = wantGUID;
	}

	public void AnimateUnlockableUpgrade(OccupationUnlockable unlockable)
	{
		if (unlockable == null)
		{
			RankAnimation.Play();
			ulong selectedCharacterGUID = PlayerManager.Instance.Players[base.PlayerOwnerIndex].GetSelectedCharacterGUID();
			AssetCharacterOccupationData assetCharacterOccupationData = AssetManager.Instance.GetCharacter(selectedCharacterGUID).Data.Occupations[SelectedOccupationIndex];
			if (Settings.Get<Occupations>().GetOccupationByGUID(assetCharacterOccupationData.Occupation).Type == SchoolJobTypes.Job)
			{
				SalaryAnimation.Play();
			}
		}
		else if (unlockable.Type == OccupationUnlockableTypes.Expertise)
		{
			SalaryAnimation.Play();
			UnlockableToAnimateAfterUpgrade = unlockable.GUID;
		}
		else if (unlockable.Type == OccupationUnlockableTypes.Extra)
		{
			if (unlockable.TimeDifferenceType != OccupationUnlockableScheduleExtra.None && unlockable.TimeDifference > 0f)
			{
				WorkingHoursAnimation.Play();
			}
			UnlockableToAnimateAfterUpgrade = unlockable.GUID;
		}
	}

	public void OnQuitOccupation()
	{
		Settings.Get<Audio>().LiveMode.AudioOccupationQuitPopup.Play();
		UI.Get<UIPrompt>(base.PlayerOwnerIndex).ShowYesNo("UIOccupations_QuitJobPromptTitle", "UIOccupations_QuitJobPromptText", delegate
		{
			ulong selectedCharacterGUID = PlayerManager.Instance.Players[base.PlayerOwnerIndex].GetSelectedCharacterGUID();
			AssetCharacter character = AssetManager.Instance.GetCharacter(selectedCharacterGUID);
			OccupationsManager.Instance.UnenrollToOccupation(character, SelectedOccupationIndex, wasFired: false);
			Settings.Get<Audio>().LiveMode.AudioOccupationQuitPopupConfirm.Play();
		}, defaultIsYes: true, null, 0uL, 0uL);
	}

	public void OnChangeScheduleClick()
	{
		ulong selectedCharacterGUID = PlayerManager.Instance.Players[base.PlayerOwnerIndex].GetSelectedCharacterGUID();
		AssetCharacter character = AssetManager.Instance.GetCharacter(selectedCharacterGUID);
		AssetCharacterOccupationData assetCharacterOccupationData = character.Data.Occupations[SelectedOccupationIndex];
		float cooldownTimeToChangeSchedule = Settings.Get<Occupations>().CooldownTimeToChangeSchedule;
		if (assetCharacterOccupationData.TimeLastChangedSchedule != 0f && ParaTime.TotalMinutes - assetCharacterOccupationData.TimeLastChangedSchedule < cooldownTimeToChangeSchedule)
		{
			string elapsedTimeFromMinutes = FormatService.GetElapsedTimeFromMinutes(assetCharacterOccupationData.TimeLastChangedSchedule + cooldownTimeToChangeSchedule - ParaTime.TotalMinutes);
			UIPrompt uIPrompt = UI.Get<UIPrompt>(0);
			uIPrompt.ShowOk("", "UIPrompt_ScheduleChangeCooldown", null, 0uL);
			uIPrompt.AddMessageParameters(new string[1] { elapsedTimeFromMinutes });
		}
		else
		{
			UIOccupationsChangeSchedule uIOccupationsChangeSchedule = UI.Get<UIOccupationsChangeSchedule>(base.PlayerOwnerIndex);
			uIOccupationsChangeSchedule.InitFromChangeSchedule(this, assetCharacterOccupationData, character);
			uIOccupationsChangeSchedule.Show();
			Settings.Get<Audio>().LiveMode.AudioOccupationScheduleChange.Play();
		}
	}

	public void OnClickPinCompany()
	{
		ulong selectedCharacterGUID = PlayerManager.Instance.Players[base.PlayerOwnerIndex].GetSelectedCharacterGUID();
		AssetCharacter character = AssetManager.Instance.GetCharacter(selectedCharacterGUID);
		Occupation occupationByIndex = OccupationsManager.Instance.GetOccupationByIndex(character, SelectedOccupationIndex);
		AssetLot lotFromCompany = LotManager.Instance.GetLotFromCompany(occupationByIndex.Company);
		if (lotFromCompany != null)
		{
			LotManager.Instance.ZoomToMiddleOfLot(lotFromCompany, base.PlayerOwnerIndex);
		}
	}

	public override void Back()
	{
		Hide();
	}
}
