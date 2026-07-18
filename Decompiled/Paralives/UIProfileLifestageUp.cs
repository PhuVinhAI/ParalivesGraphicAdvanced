using Setting;
using TMPro;
using UnityEngine;

public class UIProfileLifestageUp : UIListItemBase
{
	[Header("References")]
	public GameObject ButtonLevelUp;

	public TranslatedText ButtonLevelLabel;

	public TextMeshProUGUI RedNotificationText;

	public UIProfile UIProfile { get; set; }

	public void Refresh(UIProfile uiProfile)
	{
		UIProfile = uiProfile;
		int num = PersonalityManager.Instance.CharacterCanGainHowManyLifestageUnlocks(UIProfile.Character);
		RedNotificationText.text = $"{num}";
		ButtonLevelLabel.Key = "UIProfile_LifeStageUp";
		ButtonLevelUp.SetActive(num >= 1);
	}

	public void OnButtonLevelUpClicked()
	{
		Personalities setting = Settings.Get<Personalities>();
		var (fromLifeStage, levelUpTrait) = LifeStageManager.Instance.GetNextLifestageUnlock(UIProfile.Character);
		if (levelUpTrait.LevelUpTraitType == LevelUpTraitType.Add)
		{
			UICharacterPersonalityUpgrade uICharacterPersonalityUpgrade = UI.Get<UICharacterPersonalityUpgrade>(UIProfile.PlayerOwnerIndex);
			uICharacterPersonalityUpgrade.Init(levelUpTrait, fromLifeStage);
			uICharacterPersonalityUpgrade.Show();
			return;
		}
		UICharacterPersonalityTraitUpgrade uICharacterPersonalityTraitUpgrade = UI.Get<UICharacterPersonalityTraitUpgrade>(UIProfile.PlayerOwnerIndex);
		PersonalityTrait personalityTraitToEvolve = PersonalityManager.Instance.GetPersonalityTraitToEvolve(setting, UIProfile.Character, levelUpTrait);
		if (personalityTraitToEvolve == null || personalityTraitToEvolve.Evolutions == null || personalityTraitToEvolve.Evolutions.Length <= levelUpTrait.EvolutionIndex)
		{
			UIProfile.Character.Data.PersonalityLevel++;
			UIProfile.Character.IsSaveDirty = true;
		}
		else
		{
			uICharacterPersonalityTraitUpgrade.Init(setting, UIProfile.Character, levelUpTrait, personalityTraitToEvolve);
			uICharacterPersonalityTraitUpgrade.Show();
		}
	}
}
