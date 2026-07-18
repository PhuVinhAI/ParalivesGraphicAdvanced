using Setting;
using UnityEngine;
using UnityEngine.UI;

public class UIProfileTraitStatsItemJauge : UIListItemBase
{
	public Image BackgroundImage;

	public Image BorderImage;

	public Button Button;

	public Color RealPointColor;

	public Color TemporaryPointColor;

	public Color BackgroundNormalColor;

	public Color BackgroundExtendedColor;

	public GameObject WarningImage;

	public UIProfileTraitStats UIProfileTraitStats { get; set; }

	public PersonalityTrait PersonalityTrait { get; set; }

	public int PointNumber { get; set; }

	public bool IsUpgrade { get; set; }

	public void Refresh(bool isOn, int pointNumber, UIProfileTraitStats uiProfileTraitStats, PersonalityTrait personalityTrait, bool isUpgrade = false)
	{
		UIProfileTraitStats = uiProfileTraitStats;
		PersonalityTrait = personalityTrait;
		PointNumber = pointNumber;
		int characterTraitPoints = PersonalityManager.Instance.GetCharacterTraitPoints(UIProfileTraitStats.UIProfile.Character, PersonalityTrait.GUID);
		bool flag = IsUpgrade && uiProfileTraitStats.TemporaryPointPersonalityTraitGUID == personalityTrait.GUID && PointNumber == characterTraitPoints + 1;
		BackgroundImage.color = (flag ? TemporaryPointColor : RealPointColor);
		bool active = (isUpgrade ? (isOn || flag) : isOn);
		BackgroundImage.gameObject.SetActive(active);
		IsUpgrade = isUpgrade;
		Button.enabled = UIProfileTraitStats.UIProfile.AllowEditingPersonality;
		bool flag2 = PointNumber == uiProfileTraitStats.PersonalityTraitCategory.MaxPointsPerStatExtended && characterTraitPoints == uiProfileTraitStats.PersonalityTraitCategory.MaxPointsPerStatExtended - 1;
		BorderImage.color = ((flag2 && isUpgrade) ? BackgroundExtendedColor : BackgroundNormalColor);
		BorderImage.enabled = !isUpgrade || PointNumber < uiProfileTraitStats.PersonalityTraitCategory.MaxPointsPerStatExtended || flag2;
		Player player = PlayerManager.Instance.GetHybridPlayer(UIProfileTraitStats.UIProfile.PlayerOwnerIndex).Player;
		WarningImage.SetActive(player.State == GameStates.CharacterCreator && pointNumber == 1 && !isOn);
	}

	public void OnClickJauge()
	{
		int characterTraitPoints = PersonalityManager.Instance.GetCharacterTraitPoints(UIProfileTraitStats.UIProfile.Character, PersonalityTrait.GUID);
		if (IsUpgrade)
		{
			if (PointNumber <= characterTraitPoints)
			{
				if (UIProfileTraitStats.TemporaryPointPersonalityTraitGUID == PersonalityTrait.GUID)
				{
					UIProfileTraitStats.TemporaryPointPersonalityTraitGUID = 0uL;
				}
			}
			else if (PointNumber == characterTraitPoints + 1)
			{
				ulong temporaryPointPersonalityTraitGUID = 0uL;
				if (UIProfileTraitStats.TemporaryPointPersonalityTraitGUID != PersonalityTrait.GUID)
				{
					temporaryPointPersonalityTraitGUID = PersonalityTrait.GUID;
					Settings.Get<Audio>().CharacterCreator.AudioPersonalityPointAdd.Play();
				}
				else
				{
					Settings.Get<Audio>().CharacterCreator.AudioPersonalityPointRemove.Play();
				}
				UIProfileTraitStats.TemporaryPointPersonalityTraitGUID = temporaryPointPersonalityTraitGUID;
			}
			else if (PointNumber > characterTraitPoints + 1)
			{
				UIProfileTraitStats.TemporaryPointPersonalityTraitGUID = PersonalityTrait.GUID;
				Settings.Get<Audio>().CharacterCreator.AudioPersonalityPointAdd.Play();
			}
			return;
		}
		if (characterTraitPoints == PointNumber)
		{
			PersonalityManager.Instance.IncrementCharacterTraitStatPoints(UIProfileTraitStats.UIProfile.Character, PersonalityTrait.GUID, -1, blockAtCap: true);
			Settings.Get<Audio>().CharacterCreator.AudioPersonalityPointRemove.Play();
			return;
		}
		Personalities personalities = Settings.Get<Personalities>();
		int num = 0;
		PersonalityTrait[] personalityTraits = personalities.PersonalityTraits;
		foreach (PersonalityTrait personalityTrait in personalityTraits)
		{
			if (personalityTrait.PersonalityTraitCategory == UIProfileTraitStats.PersonalityTraitCategory.GUID)
			{
				num += PersonalityManager.Instance.GetCharacterTraitPoints(UIProfileTraitStats.UIProfile.Character, personalityTrait.GUID);
			}
		}
		int num2 = PersonalityManager.Instance.GetNumberOfPointsInCategory(UIProfileTraitStats.PersonalityTraitCategory, UIProfileTraitStats.UIProfile.Character) - num;
		if (PointNumber > characterTraitPoints)
		{
			if (num2 <= 0)
			{
				UI.Get<UIFloatingText>(0).ShowAtCenterOfScreen(Settings.Get<FloatingText>().ProfileLoseMoney, TranslationManager.Get("UIProfileError_NoMorePoints"));
				Settings.Get<Audio>().General.AudioClickDenied.Play();
				return;
			}
			int num3 = PointNumber - characterTraitPoints;
			int num4 = ((num3 > num2) ? num2 : num3);
			num4 = ((num4 + characterTraitPoints > UIProfileTraitStats.PersonalityTraitCategory.MaxPointsPerStat) ? (characterTraitPoints - UIProfileTraitStats.PersonalityTraitCategory.MaxPointsPerStat) : num4);
			PersonalityManager.Instance.IncrementCharacterTraitStatPoints(UIProfileTraitStats.UIProfile.Character, PersonalityTrait.GUID, num4, blockAtCap: true);
			Settings.Get<Audio>().CharacterCreator.AudioPersonalityPointAdd.Play();
		}
		else
		{
			int increment = PointNumber - characterTraitPoints;
			PersonalityManager.Instance.IncrementCharacterTraitStatPoints(UIProfileTraitStats.UIProfile.Character, PersonalityTrait.GUID, increment, blockAtCap: true);
			Settings.Get<Audio>().CharacterCreator.AudioPersonalityPointRemove.Play();
		}
	}
}
