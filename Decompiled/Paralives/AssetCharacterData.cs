using System;
using System.Collections.Generic;
using Setting;
using UnityEngine;

[Serializable]
public class AssetCharacterData
{
	public string FirstName = "";

	public string MiddleName = "";

	public string LastName = "";

	public string NickName = "";

	public bool HasNickName;

	public bool HasFirstName = true;

	public bool HasMiddleName;

	public bool HasLastName = true;

	public bool InvertFirstAndLastName;

	public float Age;

	public float LastGrowthSpurtHad;

	public List<AssetCharacterDataLifestageUnlocks> LifestagePersonalityUnlocksAvailable = new List<AssetCharacterDataLifestageUnlocks>();

	public ulong CurrentSpeciesGUID;

	public ulong CurrentCharacterModelGUID;

	public ulong Gender;

	public ulong VoiceActor;

	public bool IsDead;

	public float TimeOfDeath;

	public bool TakenAwayBySocialServices;

	public ulong HouseholdLastIn;

	public float TimeCreated;

	public int CurrentOccupationIndex = -1;

	public int CurrentlyAffectedOccupationIndex = -1;

	public float TimeLeftCurrentlyAffectedOccupation;

	public int OccupationIndexToGoTo = -1;

	public float IdleAutonomyCooldown;

	public float TimeLastTriedAutonomy;

	public bool IsUnselectable;

	public ulong CurrentRabbitHole;

	public Vector3 Position = Vector3.zero;

	public Vector3 PositionBeforeSpecialLot;

	public Quaternion Rotation = Quaternion.identity;

	public ulong CarryingCharacterGUID;

	public ulong CarriedByCharacterGUID;

	public CharacterCarriedStates CarriedState;

	public int CarriedItemInstanceID = -1;

	public ItemCarryingStates ItemCarryingState;

	public float CarriedLocatorStateStartTime;

	public ItemIDAndSlotOption RestrictedOnItem = ItemIDAndSlotOption.None;

	public int SerializedSelectedByPlayerAtIndexDoNotUseForGameplay = -1;

	public List<AssetCharacterDataInteraction> CurrentInteractionsInQueue = new List<AssetCharacterDataInteraction>();

	public bool WaitForNextToBeDeletedBeforeCancellableByPending;

	public ulong CurrentPosture;

	public int ItemInstanceIDOfPreviousInteraction = -1;

	public ulong TargetCharacterGUIDOfPreviousInteraction;

	public AnimationContainerPlayingData AnimationContainerNotTiedToAnAction;

	public AnimationContainerPlayingData AnimationContainerEmotion;

	public AnimationContainerPlayingData AnimationContainerCarryingCharacter;

	public AnimationContainerPlayingData AnimationContainerCarryingItem;

	public int FrameSinceNoAnimationPlayingOnCharacter;

	public ItemIDAndSlotOption UsedItemSlotGUIDsOfPreviousInteraction = ItemIDAndSlotOption.None;

	public ItemIDAndSlotOption TargetedSlotsGUIDForPreviousInteraction = ItemIDAndSlotOption.None;

	public int PersonalityLevel = 1;

	public int PersonalityLevelPlayerCanCurrentlyLevelTo = 1;

	public int PersonalityExperiencePoints;

	public Personality Personality;

	public List<AssetCharacterRelationshipData> Relationships = new List<AssetCharacterRelationshipData>();

	public List<AssetCharacterSkillData> Skills = new List<AssetCharacterSkillData>();

	public List<AssetCharacterOccupationData> Occupations = new List<AssetCharacterOccupationData>();

	public List<AssetCharacterOccupationUnlockableData> OccupationExpertises = new List<AssetCharacterOccupationUnlockableData>();

	public AssetCharacterPregnancyData Pregnancy = new AssetCharacterPregnancyData();

	public List<MailboxLetterData> MailboxLetters = new List<MailboxLetterData>();

	public List<AssetCharacterWantData> Wants = new List<AssetCharacterWantData>();

	public List<AssetCharacterAbilityCardDailyUse> AbilityCardDailyUse = new List<AssetCharacterAbilityCardDailyUse>();

	public List<AssetCharacterSecretData> Secrets = new List<AssetCharacterSecretData>();

	public List<AssetCharacterStatusEffectSaveData> StatusEffectSaveData = new List<AssetCharacterStatusEffectSaveData>();

	public List<AssetCharacterMemoryLogSaveData> MemoryLogSaveData = new List<AssetCharacterMemoryLogSaveData>();

	public List<AssetCharacterNeedSaveData> NeedSaveData = new List<AssetCharacterNeedSaveData>();

	public List<AssetCharacterOfferedWant> OfferedWants = new List<AssetCharacterOfferedWant>();

	public List<ulong> BrainLogicForWantsUsedToday = new List<ulong>();

	public List<LastTimePickedWantForEmotion> LastTimePickedWantForEmotions = new List<LastTimePickedWantForEmotion>();

	public List<AssetCharacterWantCooldowns> WantCooldowns = new List<AssetCharacterWantCooldowns>();

	public int DailyFixedRandomSeed = -1;

	public List<AssetCharacterGoalData> GoalsSaveData = new List<AssetCharacterGoalData>();

	public ulong TrackedGoal;

	public List<ulong> KnownSkins = new List<ulong>();

	public bool IsAtDaycare;

	public bool IsNearCamera;

	public float LastUpdatedTownAutonomy;

	public float CurrentTownAutonomyDuration;

	public bool CurrentTownAutonomyDurationBasedOnWorkSchedule;

	public bool CurrentTownAutonomyDurationIsWhileLotLoadedAndOpen;

	public bool CurrentTownAutonomyDurationIsBasedOnRequirement;

	public ContextRequirement RequirementForCurrentTownAutonomyDuration;

	public float EndOfCurrentTownAutonomyAction;

	public ulong CurrentTownAutonomyTargetLot;

	public ulong CurrentTownAutonomyRule;

	public TownAutonomyDestinationState TownAutonomyDestinationState;

	public List<AssetCharacterTownAutonomyWalkPaths> CurrentTownAutonomyWalkPath = new List<AssetCharacterTownAutonomyWalkPaths>();

	public List<AssetCharacterTownAutonomyCooldowns> TownAutonomyCooldowns = new List<AssetCharacterTownAutonomyCooldowns>();

	public int TownAutonomyForcedOccupation;

	public int TownAutonomyWalkStuckTries;

	public bool CurrentTownAutonomyTargetsAnImpostor;

	public bool IsDeadOrTakenAway
	{
		get
		{
			if (!IsDead)
			{
				return TakenAwayBySocialServices;
			}
			return true;
		}
	}

	public bool IsOnTerrain { get; set; }

	public ItemObjectRoot OnItemRoot { get; set; }

	public LotPerimeterZoneObject OnLotPerimeterZone { get; set; }

	public ZoneWallObject OnZoneWallObject { get; set; }

	public ZoneWallPlatformObject OnZoneWallPlatformObject { get; set; }

	public Terrain3DMeshItem OnTerrain3DMesh { get; set; }

	public Vector3 LastPositionUsedForZoneObject { get; set; }

	public ulong LastFrequentedLotGUID { get; set; }

	public int PersonalityLevelBeforeAnimation { get; set; }

	public int PersonalityLevelAfterAnimation { get; set; }

	public int PersonalityExperiencePointsBeforeAnimation { get; set; }

	public int PersonalityLevelPlayerCanLevelToBeforeAnimation { get; set; }

	public int PersonalityExperienceGainedDuringAnimation { get; set; }

	public CharacterPathfindingData PathfindingData { get; set; }

	public List<(ulong autonomyRule, float timestampOfLastInjected)> AutonomyRulesTimestamps { get; set; } = new List<(ulong, float)>();

	public string FullName
	{
		get
		{
			if (!HasFirstName && !HasLastName && !HasMiddleName && !HasNickName)
			{
				return TranslationManager.Get("CharacterName_Nameless");
			}
			string text = (HasFirstName ? FirstName : "");
			string text2 = (HasLastName ? LastName : "");
			string text3 = ((HasNickName && NickName != "") ? ("\"" + NickName + "\"") : "");
			string text4 = ((HasMiddleName && MiddleName != "") ? MiddleName : "");
			string obj = (InvertFirstAndLastName ? text2 : text);
			string text5 = (InvertFirstAndLastName ? text : text2);
			string text6 = obj;
			if (text6.Length == 0 || text6[text6.Length - 1] != ' ')
			{
				text6 += " ";
			}
			text6 += text3;
			if (text6.Length == 0 || text6[text6.Length - 1] != ' ')
			{
				text6 += " ";
			}
			text6 += text4;
			if (text6.Length == 0 || text6[text6.Length - 1] != ' ')
			{
				text6 += " ";
			}
			return text6 + text5;
		}
	}

	public string ShortName
	{
		get
		{
			if (HasFirstName)
			{
				return FirstName;
			}
			if (HasNickName)
			{
				return NickName;
			}
			if (HasLastName)
			{
				return LastName;
			}
			return TranslationManager.Get("CharacterName_Nameless");
		}
	}

	public int LastItemCreatedInstanceID { get; set; } = -1;

	public Dictionary<ulong, (StatusEffectMaskingTypes, ulong)> MaskedFromStatusEffects { get; set; } = new Dictionary<ulong, (StatusEffectMaskingTypes, ulong)>();

	public float IsNearCameraLastTimeChanged { get; set; }

	public bool WasLoadedLastFrame { get; set; }

	public void TransferPreviousCharacterData(AssetCharacterData prevData)
	{
		FirstName = prevData.FirstName;
		MiddleName = prevData.MiddleName;
		LastName = prevData.LastName;
		HasNickName = prevData.HasNickName;
		NickName = prevData.NickName;
		HasFirstName = prevData.HasFirstName;
		HasMiddleName = prevData.HasMiddleName;
		HasLastName = prevData.HasLastName;
		InvertFirstAndLastName = prevData.InvertFirstAndLastName;
		Age = prevData.Age;
		Gender = prevData.Gender;
		VoiceActor = prevData.VoiceActor;
		CurrentSpeciesGUID = prevData.CurrentSpeciesGUID;
		CurrentCharacterModelGUID = prevData.CurrentCharacterModelGUID;
	}

	public AssetCharacterData GetDataForPremade()
	{
		return new AssetCharacterData
		{
			FirstName = FirstName,
			MiddleName = MiddleName,
			LastName = LastName,
			HasNickName = HasNickName,
			NickName = NickName,
			HasFirstName = HasFirstName,
			HasMiddleName = HasMiddleName,
			HasLastName = HasLastName,
			InvertFirstAndLastName = InvertFirstAndLastName,
			Age = Age,
			Gender = Gender,
			VoiceActor = VoiceActor,
			CurrentSpeciesGUID = CurrentSpeciesGUID,
			CurrentCharacterModelGUID = CurrentCharacterModelGUID
		};
	}

	public int GetRandomSeed(PickSeedType seedType)
	{
		int num = UnityEngine.Random.Range(0, int.MaxValue);
		if (seedType == PickSeedType.DailyFixedCharacterBasedSeed)
		{
			if (DailyFixedRandomSeed == 0)
			{
				DailyFixedRandomSeed = num;
			}
			num = DailyFixedRandomSeed;
		}
		if (seedType == PickSeedType.DayIndexSeed)
		{
			num = ParaTime.Day;
		}
		if (seedType == PickSeedType.TogetherCardSeed)
		{
			num = TogetherManager.Instance.TogetherCardSeed;
		}
		return num;
	}

	public void ResetRandomSeed()
	{
		DailyFixedRandomSeed = UnityEngine.Random.Range(0, int.MaxValue);
	}
}
