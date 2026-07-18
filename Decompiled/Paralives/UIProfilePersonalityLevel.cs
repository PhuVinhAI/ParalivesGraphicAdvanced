using Setting;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class UIProfilePersonalityLevel : MonoBehaviour
{
	[Header("References")]
	public TextMeshProUGUI LabelCurrentLevel;

	public TooltipOpenerSimple LabelExperience;

	public Image ImageBarFilling;

	public GameObject ButtonLevelUp;

	public TranslatedText ButtonLevelLabel;

	public TextMeshProUGUI RedNotificationText;

	[Header("Max Level")]
	public Color MaxLevelColor;

	private bool _usePreviousData;

	private float _fakeExperienceToGive;

	private float _fakeExperienceGiven;

	private float _timerHide;

	private int _nbTicks;

	public void Update()
	{
		AssetCharacter character = AssetManager.Instance.GetCharacter(PlayerManager.Instance.HybridPlayer1.Player.GetSelectedCharacterGUID());
		int num = PersonalityManager.Instance.CharacterCanLevelUpPersonalityHowManyTimes(character);
		int num2 = PersonalityManager.Instance.CharacterCanGainHowManyLifestageUnlocks(character);
		int level = (_usePreviousData ? character.Data.PersonalityLevelBeforeAnimation : character.Data.PersonalityLevel);
		int level2 = (_usePreviousData ? character.Data.PersonalityLevelPlayerCanLevelToBeforeAnimation : character.Data.PersonalityLevelPlayerCanCurrentlyLevelTo);
		int num3 = (_usePreviousData ? character.Data.PersonalityExperiencePointsBeforeAnimation : character.Data.PersonalityExperiencePoints);
		LabelCurrentLevel.text = level.ToString();
		int experienceForLevel = PersonalityManager.Instance.GetExperienceForLevel(level2);
		int experienceForLevel2 = PersonalityManager.Instance.GetExperienceForLevel(level);
		if (PersonalityManager.Instance.CharacterReachedMaxPersonalityLevel(character))
		{
			ImageBarFilling.fillAmount = 0f;
			LabelCurrentLevel.color = MaxLevelColor;
			LabelExperience.TranslationKeyOfTextToShow = "UIProfile_PersonalityExperienceMaxLevel";
			LabelExperience.SetTranslationParameters(character.Data.FullName);
		}
		else
		{
			ImageBarFilling.fillAmount = ((float)num3 + _fakeExperienceGiven) / (float)experienceForLevel;
			LabelCurrentLevel.color = Color.white;
			LabelExperience.TranslationKeyOfTextToShow = "UIProfile_PersonalityExperience";
			LabelExperience.SetTranslationParameters(num3.ToString(), experienceForLevel2.ToString());
		}
		RedNotificationText.text = $"{num}";
		ButtonLevelLabel.Key = "UIProfile_LevelUp";
		ButtonLevelUp.SetActive(!_usePreviousData && num >= 1 && num2 == 0);
		if (_timerHide > 0f)
		{
			_timerHide -= Time.unscaledDeltaTime;
			if (_timerHide <= 0f)
			{
				base.gameObject.SetActive(value: false);
			}
		}
	}

	public void OnButtonLevelUpClicked()
	{
		AssetCharacter character = AssetManager.Instance.GetCharacter(PlayerManager.Instance.HybridPlayer1.Player.GetSelectedCharacterGUID());
		Personalities personalities = Settings.Get<Personalities>();
		bool num = PersonalityManager.Instance.CharacterCanLevelUpPersonality(character);
		ulong fromLifeStage = 0uL;
		LevelUpTrait levelUpTrait = null;
		if (num)
		{
			levelUpTrait = personalities.LevelUnlocks[character.Data.PersonalityLevel - 1];
		}
		if (levelUpTrait.LevelUpTraitType == LevelUpTraitType.Add)
		{
			UICharacterPersonalityUpgrade uICharacterPersonalityUpgrade = UI.Get<UICharacterPersonalityUpgrade>(0);
			uICharacterPersonalityUpgrade.Init(levelUpTrait, fromLifeStage);
			uICharacterPersonalityUpgrade.Show();
			return;
		}
		UICharacterPersonalityTraitUpgrade uICharacterPersonalityTraitUpgrade = UI.Get<UICharacterPersonalityTraitUpgrade>(0);
		PersonalityTrait personalityTraitToEvolve = PersonalityManager.Instance.GetPersonalityTraitToEvolve(personalities, character, levelUpTrait);
		if (personalityTraitToEvolve == null || personalityTraitToEvolve.Evolutions == null || personalityTraitToEvolve.Evolutions.Length <= levelUpTrait.EvolutionIndex)
		{
			character.Data.PersonalityLevel++;
			character.IsSaveDirty = true;
			UI.Get<UIPrompt>(0).ShowOk("UIBannerEarlyAccessWarning_EarlyAccess", "UIBannerEarlyAccessWarning_PersonalityUpgrades", null, 0uL);
		}
		else
		{
			uICharacterPersonalityTraitUpgrade.Init(personalities, character, levelUpTrait, personalityTraitToEvolve);
			uICharacterPersonalityTraitUpgrade.Show();
		}
	}

	public void StartAnimation()
	{
		_fakeExperienceToGive = AssetManager.Instance.GetCharacter(PlayerManager.Instance.HybridPlayer1.Player.GetSelectedCharacterGUID()).Data.PersonalityExperienceGainedDuringAnimation;
		_usePreviousData = true;
		_timerHide = 0f;
		_nbTicks = 0;
		_fakeExperienceGiven = 0f;
	}

	public void AnimationTick(float nbTicks)
	{
		_fakeExperienceGiven += _fakeExperienceToGive / nbTicks;
		_nbTicks++;
		if (!((float)_nbTicks < nbTicks))
		{
			AssetCharacter character = AssetManager.Instance.GetCharacter(PlayerManager.Instance.HybridPlayer1.Player.GetSelectedCharacterGUID());
			if (character.Data.PersonalityLevelPlayerCanLevelToBeforeAnimation < character.Data.PersonalityLevelAfterAnimation)
			{
				Vector3 vector = PlayerManager.Instance.HybridPlayer1.HybridCamera.UICamera.WorldToScreenPoint(GetComponent<RectTransform>().position);
				UI.Get<UIFloatingText>().ShowAtScreenPosition(Settings.Get<FloatingText>().ProfileWhiteTextFloatingUp, TranslationManager.Get("UIProfile_LevelUp") + "!", vector);
			}
			_timerHide = 1f;
		}
	}
}
