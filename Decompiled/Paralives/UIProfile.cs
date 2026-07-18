using System.Collections.Generic;
using System.Linq;
using Setting;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class UIProfile : MonoBehaviour
{
	[Header("References")]
	public UIList UIList;

	public TextMeshProUGUI LabelName;

	public RectTransform RefreshRect;

	public UIWindow ParentWindow;

	public GameObject PersonalityLevel;

	[Header("Lifestage Progress")]
	public GameObject LifeStageProgressObject;

	public Image CurrentLifestageImage;

	public TooltipOpenerSimple CurrentLifestageTooltip;

	public Image LifestageProgressBarFill;

	public RectTransform LifestageProgressGrowthSpurthListRect;

	public UIList LifestageProgressGrowthSpurthList;

	public TooltipOpenerSimple LifestageProgressBarTooltip;

	public GameObject NextLifestageObject;

	public Image NextLifestageImage;

	public TooltipOpenerSimple NextLifestageTooltip;

	[Header("Parameters")]
	public bool AllowEditingPersonality;

	public bool ObscuredGetToKnowInformation;

	public bool ShowIdentity;

	public bool ShowOccupations;

	public bool ShowPersonality;

	public bool ShowPersonalityLevel;

	public bool ShowPersonalityHeader;

	public bool ShowFamilySituation;

	public bool ShowRomanticSituation;

	public bool IsFirstTimeInCharacterCreator;

	public bool ShowLifestageProgress;

	private LifeStage _currentLifestage;

	public int PlayerOwnerIndex { get; private set; }

	public AssetCharacter Character { get; private set; }

	public LevelUpTrait LevelUpTrait { get; set; }

	public void RefreshPersonalityLevelUp(int playerIndex, LevelUpTrait levelUpTrait)
	{
		LevelUpTrait = levelUpTrait;
		PlayerOwnerIndex = playerIndex;
		ulong selectedCharacterGUID = PlayerManager.Instance.GetHybridPlayer(playerIndex).Player.GetSelectedCharacterGUID();
		Character = AssetManager.Instance.GetCharacter(selectedCharacterGUID);
		PersonalityTraitCategory personalityTraitCategoryByGUID = Settings.Get<Personalities>().GetPersonalityTraitCategoryByGUID(levelUpTrait.PersonalityCategory);
		LabelName.text = TranslationManager.Get("UIPersonalityUpgrade_" + personalityTraitCategoryByGUID.DisplayName);
		if (RefreshRect != null)
		{
			LayoutRebuilder.ForceRebuildLayoutImmediate(RefreshRect);
		}
		if (personalityTraitCategoryByGUID.DisplayType == PersonalityTraitType.Simple)
		{
			UIProfileTraitSimple orReplaceItemAtIndex = UIList.GetOrReplaceItemAtIndex<UIProfileTraitSimple>(0);
			orReplaceItemAtIndex.HasEvolutions = false;
			if (levelUpTrait.LevelUpTraitType == LevelUpTraitType.Add)
			{
				orReplaceItemAtIndex.RefreshAddNewTrait(this, personalityTraitCategoryByGUID);
			}
			else if (levelUpTrait.LevelUpTraitType == LevelUpTraitType.Evolve)
			{
				orReplaceItemAtIndex.RefreshEvolveTrait(this, personalityTraitCategoryByGUID);
			}
		}
		else if (personalityTraitCategoryByGUID.DisplayType == PersonalityTraitType.Stat)
		{
			UIList.GetOrReplaceItemAtIndex<UIProfileTraitStats>(0).Refresh(this, personalityTraitCategoryByGUID, isBackgroundActive: false, isUpgrade: true);
		}
		else
		{
			UIProfileTraitMix orReplaceItemAtIndex2 = UIList.GetOrReplaceItemAtIndex<UIProfileTraitMix>(0);
			orReplaceItemAtIndex2.IsReadonly = false;
			orReplaceItemAtIndex2.Refresh(this, personalityTraitCategoryByGUID);
		}
		UIList.DeactivateAndPoolAllItemsAtIndexAndAfter(1);
	}

	public void Refresh(int playerIndex, KnownInformationOnCharacter knownInformation = (KnownInformationOnCharacter)0, AssetCharacter otherCharacterToDisplay = null)
	{
		PlayerOwnerIndex = playerIndex;
		Character = ((otherCharacterToDisplay == null) ? AssetManager.Instance.GetCharacter(PlayerManager.Instance.GetHybridPlayer(playerIndex).Player.GetSelectedCharacterGUID()) : otherCharacterToDisplay);
		Player player = PlayerManager.Instance.Players[playerIndex];
		int index = 0;
		if (LabelName != null)
		{
			LabelName.text = Character.Data.FullName;
		}
		if (ShowLifestageProgress && LifeStageProgressObject != null)
		{
			LifeStageProgressObject.SetActive(value: true);
			LifeStage currentLifeStageOfCharacter = LifeStageManager.Instance.GetCurrentLifeStageOfCharacter(Character);
			if (currentLifeStageOfCharacter != _currentLifestage)
			{
				int num = 0;
				_currentLifestage = currentLifeStageOfCharacter;
				if (currentLifeStageOfCharacter.GrowthSpurts != null)
				{
					FloatAndGuid[] growthSpurts = currentLifeStageOfCharacter.GrowthSpurts;
					foreach (FloatAndGuid floatAndGuid in growthSpurts)
					{
						LifestageProgressGrowthSpurthList.GetItemAtIndex<UICharacterProfileLifestageGrowthSpurtNotch>(num).Rect.anchoredPosition = new Vector2(LifestageProgressGrowthSpurthListRect.sizeDelta.x * (float)floatAndGuid, 0f);
						num++;
					}
				}
				LifestageProgressGrowthSpurthList.DeactivateAndPoolAllItemsAtIndexAndAfter(num);
			}
			LifeStage nextLifeStage = LifeStageManager.Instance.GetNextLifeStage(currentLifeStageOfCharacter);
			CurrentLifestageImage.sprite = AssetManager.Instance.GetSprite(currentLifeStageOfCharacter.Icon);
			string text = TranslationManager.Get("LifeStage_" + currentLifeStageOfCharacter.DisplayName, PersonalityManager.Instance.GetGenderFromPronouns(Character));
			CurrentLifestageTooltip.SetTranslationParameters(text);
			int startAge = currentLifeStageOfCharacter.StartAge;
			float lifeStageDurationInYears = LifeStageManager.Instance.GetLifeStageDurationInYears(currentLifeStageOfCharacter, Character.Data.CurrentSpeciesGUID);
			float num2 = (Character.Data.Age - (float)startAge) / lifeStageDurationInYears;
			string elapsedTimeFromMinutes = FormatService.GetElapsedTimeFromMinutes((1f - num2) * (currentLifeStageOfCharacter.StageDurationInMinutes * LifeStageManager.Instance.GetLifestageDurationMultiplier()));
			LifestageProgressBarFill.fillAmount = num2;
			if (nextLifeStage == null)
			{
				NextLifestageObject.SetActive(value: false);
				LifestageProgressBarTooltip.TranslationKeyOfTextToShow = "UICharacterProfile_LastLifestageProgress";
				LifestageProgressBarTooltip.SetTranslationParameters(elapsedTimeFromMinutes);
			}
			else
			{
				LifestageProgressBarTooltip.TranslationKeyOfTextToShow = "UICharacterProfile_CurrentLifestageProgress";
				LifestageProgressBarTooltip.SetTranslationParameters(elapsedTimeFromMinutes, text);
				NextLifestageObject.SetActive(value: true);
				NextLifestageImage.sprite = AssetManager.Instance.GetSprite(nextLifeStage.Icon);
				NextLifestageTooltip.SetTranslationParameters(TranslationManager.Get("LifeStage_" + nextLifeStage.DisplayName, PersonalityManager.Instance.GetGenderFromPronouns(Character)));
			}
		}
		if (ShowIdentity)
		{
			UIList.GetOrReplaceItemAtIndex<UIProfileCategoryHeader>(index++).Refresh("UIProfile_Identity");
			if ((ObscuredGetToKnowInformation && knownInformation.HasFlag(KnownInformationOnCharacter.Nickname)) || !ObscuredGetToKnowInformation)
			{
				GetToKnowData data = GetToKnowManager.Instance.GetData(Character, KnownInformationOnCharacter.Nickname);
				UIList.GetOrReplaceItemAtIndex<UIProfileSimpleTextItem>(index++).Refresh(data.TranslatedKey, data.Parameters);
			}
			else
			{
				UIList.GetOrReplaceItemAtIndex<UIProfileSimpleImageAndTextItem>(index++).Refresh("UIProfile_UnknownInformation", null, 0uL);
			}
			if ((ObscuredGetToKnowInformation && knownInformation.HasFlag(KnownInformationOnCharacter.Age)) || !ObscuredGetToKnowInformation)
			{
				GetToKnowData data2 = GetToKnowManager.Instance.GetData(Character, KnownInformationOnCharacter.Age);
				UIList.GetOrReplaceItemAtIndex<UIProfileSimpleImageAndTextItem>(index++).Refresh(data2.TranslatedKey, data2.Parameters, data2.SpriteGUID);
			}
			else
			{
				UIList.GetOrReplaceItemAtIndex<UIProfileSimpleImageAndTextItem>(index++).Refresh("UIProfile_UnknownInformation", null, 0uL);
			}
		}
		if (ShowOccupations)
		{
			UIList.GetOrReplaceItemAtIndex<UIProfileCategoryHeader>(index++).Refresh("UIProfile_Occupations");
			if ((ObscuredGetToKnowInformation && knownInformation.HasFlag(KnownInformationOnCharacter.Occupation)) || !ObscuredGetToKnowInformation)
			{
				GetToKnowData data3 = GetToKnowManager.Instance.GetData(Character, KnownInformationOnCharacter.Occupation);
				if (data3.MultipleData != null)
				{
					GetToKnowData[] multipleData = data3.MultipleData;
					for (int i = 0; i < multipleData.Length; i++)
					{
						GetToKnowData getToKnowData = multipleData[i];
						UIList.GetOrReplaceItemAtIndex<UIProfileSimpleImageAndTextItem>(index++).Refresh(getToKnowData.TranslatedKey, null, 0uL);
					}
				}
				else
				{
					UIList.GetOrReplaceItemAtIndex<UIProfileSimpleImageAndTextItem>(index++).Refresh(data3.TranslatedKey, null, 0uL);
				}
			}
			else
			{
				UIList.GetOrReplaceItemAtIndex<UIProfileSimpleImageAndTextItem>(index++).Refresh("UIProfile_UnknownInformation", null, 0uL);
			}
		}
		if (ShowFamilySituation)
		{
			UIList.GetOrReplaceItemAtIndex<UIProfileCategoryHeader>(index++).Refresh("UIProfile_FamilySituation");
			if ((ObscuredGetToKnowInformation && knownInformation.HasFlag(KnownInformationOnCharacter.FamilySituation)) || !ObscuredGetToKnowInformation)
			{
				GetToKnowData data4 = GetToKnowManager.Instance.GetData(Character, KnownInformationOnCharacter.FamilySituation);
				if (data4.Characters == null || data4.Characters.Length == 0)
				{
					UIList.GetOrReplaceItemAtIndex<UIProfileSimpleTextItem>(index++).Refresh(data4.TranslatedKey);
				}
				else
				{
					UIList.GetOrReplaceItemAtIndex<UIProfileCharacterGrid>(index++).Refresh(Character, data4.Characters);
				}
			}
			else
			{
				UIList.GetOrReplaceItemAtIndex<UIProfileSimpleImageAndTextItem>(index++).Refresh("UIProfile_UnknownInformation", null, 0uL);
			}
		}
		if (ShowRomanticSituation)
		{
			UIList.GetOrReplaceItemAtIndex<UIProfileCategoryHeader>(index++).Refresh("UIProfile_RomanticSituation");
			if ((ObscuredGetToKnowInformation && knownInformation.HasFlag(KnownInformationOnCharacter.FamilySituation)) || !ObscuredGetToKnowInformation)
			{
				GetToKnowData data5 = GetToKnowManager.Instance.GetData(Character, KnownInformationOnCharacter.RomanticSituation);
				if (data5.Characters == null || data5.Characters.Length == 0)
				{
					UIList.GetOrReplaceItemAtIndex<UIProfileSimpleTextItem>(index++).Refresh(data5.TranslatedKey);
				}
				else
				{
					UIList.GetOrReplaceItemAtIndex<UIProfileCharacterGrid>(index++).Refresh(Character, data5.Characters);
				}
			}
			else
			{
				UIList.GetOrReplaceItemAtIndex<UIProfileSimpleImageAndTextItem>(index++).Refresh("UIProfile_UnknownInformation", null, 0uL);
			}
		}
		PersonalityLevel.SetActive(ShowPersonalityLevel && PersonalityManager.Instance.GetMaxPersonalityLevel(Character) > 0);
		if (ShowPersonality)
		{
			if (ShowPersonalityHeader)
			{
				UIList.GetOrReplaceItemAtIndex<UIProfileCategoryHeader>(index++).Refresh("UIProfile_Personality");
			}
			if ((ObscuredGetToKnowInformation && knownInformation.HasFlag(KnownInformationOnCharacter.Vibe)) || !ObscuredGetToKnowInformation)
			{
				int num3 = PersonalityManager.Instance.CharacterCanGainHowManyLifestageUnlocks(Character);
				if (ShowPersonalityLevel && num3 > 0)
				{
					UIList.GetOrReplaceItemAtIndex<UIProfileLifestageUp>(index++).Refresh(this);
				}
				LimitedCreatorAccess limitedCreatorAccessByGUID = Settings.Get<CharacterCreatorAccess>().GetLimitedCreatorAccessByGUID(player.LimitedCharacterCreatorAccess);
				Personalities personalities = Settings.Get<Personalities>();
				bool flag = false;
				bool flag2 = false;
				PersonalityTraitCategory[] personalityTraitCategory = personalities.PersonalityTraitCategory;
				foreach (PersonalityTraitCategory personalityTraitCategory2 in personalityTraitCategory)
				{
					if (PersonalityManager.Instance.IsCategoryEnabledFromLifestage(personalityTraitCategory2, Character) && !personalityTraitCategory2.ShowInAdvancedPersonalityPanel && (limitedCreatorAccessByGUID == null || limitedCreatorAccessByGUID.PersonalityTraitCategories == null || limitedCreatorAccessByGUID.PersonalityTraitCategories.Contains(personalityTraitCategory2.GUID)))
					{
						flag2 = true;
						if (personalityTraitCategory2.DisplayType == PersonalityTraitType.Simple)
						{
							UIProfileTraitSimple orReplaceItemAtIndex = UIList.GetOrReplaceItemAtIndex<UIProfileTraitSimple>(index++);
							orReplaceItemAtIndex.HasEvolutions = !AllowEditingPersonality;
							orReplaceItemAtIndex.Refresh(this, personalityTraitCategory2, flag);
						}
						else if (personalityTraitCategory2.DisplayType == PersonalityTraitType.Stat)
						{
							UIList.GetOrReplaceItemAtIndex<UIProfileTraitStats>(index++).Refresh(this, personalityTraitCategory2, flag);
						}
						else
						{
							UIList.GetOrReplaceItemAtIndex<UIProfileTraitMix>(index++).Refresh(this, personalityTraitCategory2, flag);
						}
						flag = !flag;
					}
				}
				if (!flag2)
				{
					UIList.GetOrReplaceItemAtIndex<UIProfileSimpleImageAndTextItem>(index++).Refresh("UIProfile_ThisLifestageHasNoPersonality", null, 0uL);
				}
			}
			else
			{
				UIList.GetOrReplaceItemAtIndex<UIProfileSimpleImageAndTextItem>(index++).Refresh("UIProfile_UnknownInformation", null, 0uL);
			}
		}
		UIList.DeactivateAndPoolAllItemsAtIndexAndAfter(index);
	}

	public void ReinitTemporaryTraitAndPoints()
	{
		foreach (UIListItemBase currentItem in UIList.CurrentItems)
		{
			UIProfileTraitSimple uIProfileTraitSimple = currentItem as UIProfileTraitSimple;
			if (uIProfileTraitSimple != null)
			{
				uIProfileTraitSimple.ReinitTemporaryTraitAndPoints();
			}
			UIProfileTraitStats uIProfileTraitStats = currentItem as UIProfileTraitStats;
			if (uIProfileTraitStats != null)
			{
				uIProfileTraitStats.ReinitPoint();
			}
		}
	}

	public bool ApplyNewTraitPointOrEvolution()
	{
		foreach (UIListItemBase currentItem in UIList.CurrentItems)
		{
			UIProfileTraitSimple uIProfileTraitSimple = currentItem as UIProfileTraitSimple;
			if (uIProfileTraitSimple != null)
			{
				if (LevelUpTrait.LevelUpTraitType == LevelUpTraitType.Evolve)
				{
					return uIProfileTraitSimple.ApplyChosenEvolution();
				}
				if (LevelUpTrait.LevelUpTraitType == LevelUpTraitType.Add)
				{
					return uIProfileTraitSimple.ApplyChosenTrait();
				}
			}
			UIProfileTraitStats uIProfileTraitStats = currentItem as UIProfileTraitStats;
			if (uIProfileTraitStats != null)
			{
				return uIProfileTraitStats.ApplyPoint();
			}
			if (currentItem as UIProfileTraitMix != null)
			{
				return true;
			}
		}
		LayoutRebuilder.ForceRebuildLayoutImmediate(RefreshRect);
		return false;
	}

	public void RandomizePersonality()
	{
		PersonalityManager.Instance.RandomizePersonality(Character);
	}

	public void RandomizePersonalityStats(UIProfileTraitStats uiProfileTraitStats)
	{
		Personalities personalities = Settings.Get<Personalities>();
		List<ulong> list = new List<ulong>();
		PersonalityTrait[] personalityTraits = personalities.PersonalityTraits;
		foreach (PersonalityTrait personalityTrait in personalityTraits)
		{
			if (personalityTrait.Enabled && personalityTrait.PersonalityTraitCategory == uiProfileTraitStats.PersonalityTraitCategory.GUID)
			{
				list.Add(personalityTrait.GUID);
			}
		}
		PersonalityManager.Instance.RandomizePersonalityCategoryStat(Character, uiProfileTraitStats.PersonalityTraitCategory, list.ToArray());
	}

	public void RandomizePersonalitySimple(UIProfileTraitSimple uiProfileTraitSimple)
	{
		Personalities personalities = Settings.Get<Personalities>();
		List<ulong> list = new List<ulong>();
		PersonalityTrait[] personalityTraits = personalities.PersonalityTraits;
		foreach (PersonalityTrait personalityTrait in personalityTraits)
		{
			if (personalityTrait.Enabled && personalityTrait.PersonalityTraitCategory == uiProfileTraitSimple.PersonalityTraitCategory.GUID && !PersonalityManager.Instance.CharacterHasTrait(Character, personalityTrait.GUID))
			{
				list.Add(personalityTrait.GUID);
			}
		}
		PersonalityManager.Instance.RandomizePersonalityCategorySimple(Character, uiProfileTraitSimple.PersonalityTraitCategory, list.ToArray());
	}

	public void RandomizePersonalityMix(UIProfileTraitMix uiProfileTraitMix)
	{
		Personalities personalities = Settings.Get<Personalities>();
		List<ulong> list = new List<ulong>();
		PersonalityTrait[] personalityTraits = personalities.PersonalityTraits;
		foreach (PersonalityTrait personalityTrait in personalityTraits)
		{
			if (personalityTrait.Enabled && personalityTrait.PersonalityTraitCategory == uiProfileTraitMix.PersonalityCategory.GUID)
			{
				list.Add(personalityTrait.GUID);
			}
		}
		PersonalityManager.Instance.RandomizePersonalityCategoryMix(Character, list.ToArray());
	}
}
