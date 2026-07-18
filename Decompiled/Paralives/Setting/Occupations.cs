using System.Collections.Generic;
using UnityEngine;

namespace Setting;

[GenerateSettingAPI]
public class Occupations : SettingBase
{
	[Header("Occupations")]
	public Occupation[] AllOccupations;

	public OccupationDomain[] AllDomains;

	public OccupationProgressionLevel[] AllLevels;

	public OccupationScheduleType[] AllScheduleTypes;

	public Company[] AllCompanies;

	public CompanyTag[] AllCompanyTags;

	[SettingItemReference(typeof(LifeStages), "AllLifeStages", true)]
	public ulong MinimumLifestageForOccupation;

	[Slider(0f, 100f)]
	[Round(0)]
	public float PourcentageOfApplicationPointsGivenForInternApplication;

	[Header("Unlockables (Expertises and Extras")]
	public OccupationUnlockable[] AllUnlockables;

	[Header("Extra upgrade point")]
	public ContextRequirement[] ExtraOccupationUpgradePointOdds;

	[SettingItemReference(typeof(Occupations), "AllUnlockables", true)]
	public UlongAndGuid[] ExtrasThatAllowUpgradePointsWhenOnVacation;

	[Header("Job performance")]
	public int BaseJobPerformance;

	public ContextRequirement[] JobPerformanceThresholdForStrikeModifiers;

	public int MaxNumberOfStrikesToGetFired;

	[Minutes(true)]
	public float CleanStrikesAfter;

	[SettingItemReference(typeof(Notifications), "AllNotifications", true)]
	public ulong NotificationFiredFromStrikes;

	[Header("Job Performance: Appropriate skill level ")]
	public int NumberOfAdditionalSkillLevelRequiredPerSpentUpgradePoint = 1;

	public int NumberOfAdditionalSkillLevelRequiredPerSpentUpgradePointWhenOverQualified = 2;

	public int DifferenceBetweenSkillLevelAndJobRankToBeConsideredOverQualified = 10;

	public int BonusSkillAppropriateSuperior;

	public int BonusSkillAppropriateEqual;

	public int BonusSkillAppropriateTwoLevelsInferior;

	public int BonusSkillReallyInferior;

	[Header("Job Performance: Emotion scores ")]
	public int BonusForOnePointPositiveEmotion;

	public int BonusCapPositiveEmotion;

	public int BonusForOnePointNegativeEmotion;

	public int BonusCapNegativeEmotion;

	[Header("Schedule")]
	[Minutes(true)]
	public float CooldownTimeToChangeSchedule;

	[Header("School")]
	[SettingItemReference(typeof(LifeStages), "AllLifeStages", true)]
	public UlongAndGuid[] SchoolIsMandatoryForLifestages;

	[SettingItemReference(typeof(LifeStages), "AllLifeStages", true)]
	public UlongAndGuid[] GraduatedLifestages;

	[Header("Homework")]
	[Minutes(true)]
	public float TimeToFinishTasks = 4320f;

	public OccupationWant[] AllOccupationsWants;

	[Slider(0f, 100f)]
	[Round(0)]
	public float ChanceOfGettingATaskPerDay;

	public ContextRequirement[] ChanceOfGettingATaskPerDayModifiers;

	public ContextRequirement[] ChanceOfGettingASecondTaskPerDayModifiers;

	public ContextRequirement[] ChanceOfFulfillingTaskDuringOccupationModifiers;

	[Header("Offers")]
	public OccupationOffer[] AllOccupationOffers;

	[Header("Go To Work interactions")]
	[SettingItemReference(typeof(Interactions), "AllInteractions", true)]
	public ulong GoToWorkRabbitholeInteraction;

	[SettingItemReference(typeof(Interactions), "AllInteractions", true)]
	public ulong GoToWorkActiveInteraction;

	[SettingItemReference(typeof(Interactions), "AllInteractions", true)]
	public ulong GoToSchoolRabbitholeInteraction;

	[Header("UI")]
	[AssetInspector(AssetType.Texture)]
	public ulong IconWork;

	[AssetInspector(AssetType.Texture)]
	public ulong IconSchool;

	public Color UITextColorDayWorked;

	public Color UITextColorDayFree;

	public Color UITextColorScheduleConflict;

	[Header("Mails")]
	[SettingItemReference(typeof(Mailbox), "Letters", true)]
	public ulong LetterWarningFired;

	[SettingItemReference(typeof(Mailbox), "Letters", true)]
	public ulong LetterWarningSchoolTwoSubjects;

	public int NumberOfSubjectsInDangerToSendMail = 2;

	[Header("Notifications")]
	[SettingItemReference(typeof(Notifications), "AllNotifications", true)]
	public ulong NotificationEnrollJob;

	[SettingItemReference(typeof(Notifications), "AllNotifications", true)]
	public ulong NotificationEnrollSchool;

	[SettingItemReference(typeof(Notifications), "AllNotifications", true)]
	public ulong NotificationEndWorkDay;

	[SettingItemReference(typeof(Notifications), "AllNotifications", true)]
	public ulong NotificationEndWorkDayWithUpgradePoints;

	[SettingItemReference(typeof(Notifications), "AllNotifications", true)]
	public ulong NotificationEndSchoolDay;

	[SettingItemReference(typeof(Notifications), "AllNotifications", true)]
	public ulong NotificationEndSchoolDayWithUpgradePoints;

	[SettingItemReference(typeof(Notifications), "AllNotifications", true)]
	public ulong NotificationGradeDecrease;

	[SettingItemReference(typeof(Notifications), "AllNotifications", true)]
	public ulong NotificationHomeworkGained;

	[SettingItemReference(typeof(Notifications), "AllNotifications", true)]
	public ulong WorkTaskCompletedNotification;

	[SettingItemReference(typeof(Notifications), "AllNotifications", true)]
	public ulong HomeworkCompletedNotification;

	[SettingItemReference(typeof(Notifications), "AllNotifications", true)]
	public ulong NotificationEndVacationDayWithPay;

	[SettingItemReference(typeof(Notifications), "AllNotifications", true)]
	public ulong NotificationGotAStrikeAtWork;

	[SettingItemReference(typeof(Notifications), "AllNotifications", true)]
	public ulong NotificationSkippingWork;

	[SettingItemReference(typeof(Notifications), "AllNotifications", true)]
	public ulong NotificationAccruedANewVacationDay;

	[Header("Relationship Labels")]
	[SettingItemReference(typeof(RelationshipLabels), "AllLabels", true)]
	public ulong CoworkerLabel;

	[SettingItemReference(typeof(RelationshipLabels), "AllLabels", true)]
	public ulong SchoolmateLabel;

	[Header("Debug")]
	[Dangerous(true, 0f)]
	public bool ShowPastOccupations;

	[SettingItemReference(typeof(Occupations), "AllUnlockables", true)]
	[Dangerous(true, 0f)]
	public ulong ForcedOfferedExtra;

	[Tooltip("If checked, all available extras for an upgrade will be shown, you can right click on extras to hide them")]
	[Dangerous(true, 0f)]
	public bool ShowAllAvailableExtras;

	public Dictionary<ulong, Occupation> Schools { get; set; } = new Dictionary<ulong, Occupation>();

	public Dictionary<ulong, Occupation> Jobs { get; set; } = new Dictionary<ulong, Occupation>();

	public Occupation GetOccupationByGUID(ulong guid)
	{
		Occupation[] allOccupations = AllOccupations;
		foreach (Occupation occupation in allOccupations)
		{
			if (occupation.GUID == guid)
			{
				return occupation;
			}
		}
		return null;
	}

	public OccupationWant GetOccupationWantByGUID(ulong guid)
	{
		OccupationWant[] allOccupationsWants = AllOccupationsWants;
		foreach (OccupationWant occupationWant in allOccupationsWants)
		{
			if (occupationWant.GUID == guid)
			{
				return occupationWant;
			}
		}
		return null;
	}

	public Company GetCompanyByGUID(ulong guid)
	{
		Company[] allCompanies = AllCompanies;
		foreach (Company company in allCompanies)
		{
			if (company.GUID == guid)
			{
				return company;
			}
		}
		return null;
	}

	public CompanyTag GetCompanyTagByGUID(ulong guid)
	{
		CompanyTag[] allCompanyTags = AllCompanyTags;
		foreach (CompanyTag companyTag in allCompanyTags)
		{
			if (companyTag.GUID == guid)
			{
				return companyTag;
			}
		}
		return null;
	}

	public OccupationOffer GetOccupationOfferByGUID(ulong guid)
	{
		OccupationOffer[] allOccupationOffers = AllOccupationOffers;
		foreach (OccupationOffer occupationOffer in allOccupationOffers)
		{
			if (occupationOffer.GUID == guid)
			{
				return occupationOffer;
			}
		}
		return null;
	}

	public OccupationProgressionLevel GetOccupationProgressionLevelByGUID(ulong guid)
	{
		OccupationProgressionLevel[] allLevels = AllLevels;
		foreach (OccupationProgressionLevel occupationProgressionLevel in allLevels)
		{
			if (occupationProgressionLevel.GUID == guid)
			{
				return occupationProgressionLevel;
			}
		}
		return null;
	}

	public OccupationScheduleType GetScheduleTypeByGUID(ulong guid)
	{
		OccupationScheduleType[] allScheduleTypes = AllScheduleTypes;
		foreach (OccupationScheduleType occupationScheduleType in allScheduleTypes)
		{
			if (occupationScheduleType.GUID == guid)
			{
				return occupationScheduleType;
			}
		}
		return null;
	}

	public OccupationUnlockable GetOccupationUnlockableByGUID(ulong guid)
	{
		OccupationUnlockable[] allUnlockables = AllUnlockables;
		foreach (OccupationUnlockable occupationUnlockable in allUnlockables)
		{
			if (occupationUnlockable.GUID == guid)
			{
				return occupationUnlockable;
			}
		}
		return null;
	}

	public OccupationDomain GetDomainByGUID(ulong guid)
	{
		OccupationDomain[] allDomains = AllDomains;
		foreach (OccupationDomain occupationDomain in allDomains)
		{
			if (occupationDomain.GUID == guid)
			{
				return occupationDomain;
			}
		}
		return null;
	}

	public Occupation GetDefaultSchoolForLifeStage(ulong lifeStage)
	{
		foreach (KeyValuePair<ulong, Occupation> school in Schools)
		{
			UlongAndGuid[] appropriateLifestages = school.Value.AppropriateLifestages;
			for (int i = 0; i < appropriateLifestages.Length; i++)
			{
				if (appropriateLifestages[i] == lifeStage)
				{
					return school.Value;
				}
			}
		}
		return null;
	}

	public int GetMaxNumberOfExtraSlots(AssetCharacter character, int occupationIndex)
	{
		Occupation occupationByGUID = GetOccupationByGUID(character.Data.Occupations[occupationIndex].Occupation);
		OccupationProgressionLevel occupationProgressionLevelByGUID = GetOccupationProgressionLevelByGUID(occupationByGUID.ProgressionLevel);
		int num = ((occupationByGUID.Type == SchoolJobTypes.Job) ? occupationProgressionLevelByGUID.MaxNumberOfExtraSlots : occupationByGUID.MaxNumberOfExtraSlots);
		foreach (AssetCharacterStatusEffectSaveData statusEffectSaveDatum in character.Data.StatusEffectSaveData)
		{
			if (statusEffectSaveDatum.OccupationIndex != -1 && statusEffectSaveDatum.OccupationIndex != occupationIndex)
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
				if (statusEffectEffect.EffectType == StatusEffectEffectTypes.MoreOccupationExtraSlots)
				{
					num += Mathf.RoundToInt(statusEffectEffect.Value);
				}
			}
		}
		return num;
	}

	public int GetMaxNumberOfStrikesToGetFired(AssetCharacter character, int occupationIndex)
	{
		GetOccupationByGUID(character.Data.Occupations[occupationIndex].Occupation);
		int num = MaxNumberOfStrikesToGetFired;
		foreach (AssetCharacterStatusEffectSaveData statusEffectSaveDatum in character.Data.StatusEffectSaveData)
		{
			if (statusEffectSaveDatum.OccupationIndex != -1 && statusEffectSaveDatum.OccupationIndex != occupationIndex)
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
				if (statusEffectEffect.EffectType == StatusEffectEffectTypes.MoreStrikesOccupation)
				{
					num += Mathf.RoundToInt(statusEffectEffect.Value);
				}
			}
		}
		return num;
	}

	public override void Start()
	{
		RefreshDictionaries();
		SetupTestAction();
	}

	public override void UpdateWhenDirty()
	{
		RefreshDictionaries();
		SetupTestAction();
	}

	private void RefreshDictionaries()
	{
		if (AllOccupations == null)
		{
			return;
		}
		Schools.Clear();
		Jobs.Clear();
		Occupation[] allOccupations = AllOccupations;
		foreach (Occupation occupation in allOccupations)
		{
			if (occupation.Type == SchoolJobTypes.Job)
			{
				Jobs.Add(occupation.GUID, occupation);
			}
			else
			{
				Schools.Add(occupation.GUID, occupation);
			}
			occupation.EnrollSelectedCharacterToOccupation = delegate
			{
				OccupationsManager.Instance.EnrollToOccupation(AssetManager.Instance.GetCharacter(PlayerManager.Instance.Players[0].GetSelectedCharacterGUID()), occupation.GUID);
			};
			occupation.SetWorkOutfitToSelectedCharacter = delegate
			{
				AssetCharacter characterByGUID = CharacterManager.Instance.GetCharacterByGUID(PlayerManager.Instance.Players[0].GetSelectedCharacterGUID());
				if (occupation.OutfitType != 0L)
				{
					LifeStage currentLifeStageOfCharacter = LifeStageManager.Instance.GetCurrentLifeStageOfCharacter(characterByGUID);
					OutfitLifeStage outfitLigeStageByLifeStage = Settings.Get<CharacterOutfits>().GetOutfitLigeStageByLifeStage(currentLifeStageOfCharacter.GUID);
					SaveDataCharacterOutfit saveDataCharacterOutfit = OutfitManager.Instance.GetRandomOutfitOfType(characterByGUID, outfitLigeStageByLifeStage.GUID, occupation.OutfitType);
					if (saveDataCharacterOutfit == null)
					{
						Debug.LogError("Outfit for type was null");
						saveDataCharacterOutfit = OutfitManager.Instance.GetRandomOutfitOfTypeFromPremadeOutfits(characterByGUID, outfitLigeStageByLifeStage.GUID, occupation.OutfitType, 0uL);
					}
					OutfitManager.Instance.ChangeCurrentOutfit(characterByGUID, saveDataCharacterOutfit.GUID);
				}
				else if (occupation.WorkOutfit != 0L)
				{
					AssetOutfit assetOfType = AssetManager.Instance.GetAssetOfType<AssetOutfit>(occupation.WorkOutfit);
					OutfitManager.Instance.EquipPremadeOutfitTemporary(characterByGUID, assetOfType);
				}
			};
		}
	}

	private void SetupTestAction()
	{
		ulong selectedCharacterGUID = PlayerManager.Instance.Players[0].GetSelectedCharacterGUID();
		AssetCharacter character = AssetManager.Instance.GetCharacter(selectedCharacterGUID);
		if (character == null || character.Data.Occupations == null)
		{
			return;
		}
		OccupationUnlockable[] allUnlockables = AllUnlockables;
		foreach (OccupationUnlockable unlockable in allUnlockables)
		{
			unlockable.AddExtraToCharacter = delegate
			{
				int num = -1;
				foreach (AssetCharacterOccupationData occupation in character.Data.Occupations)
				{
					num++;
					if (occupation.IsActive)
					{
						if (unlockable.Type == OccupationUnlockableTypes.Instant)
						{
							Outcome[] instantExtraEffects = unlockable.InstantExtraEffects;
							foreach (Outcome outcome in instantExtraEffects)
							{
								OutcomeManager.Instance.ProcessOutcome(outcome, new OutcomeData
								{
									CharacterGUID = character.GUID,
									OccupationIndex = num
								});
							}
						}
						else
						{
							bool flag = false;
							foreach (AssetCharacterOccupationUnlockableData extra in occupation.Extras)
							{
								if (extra.OccupationUnlockable == unlockable.GUID)
								{
									flag = true;
									break;
								}
							}
							if (!flag || unlockable.Type == OccupationUnlockableTypes.Instant)
							{
								OccupationsManager.Instance.AddOrLevelUpUnlockable(character, occupation.Extras, unlockable.GUID, num);
							}
						}
					}
				}
			};
		}
	}
}
