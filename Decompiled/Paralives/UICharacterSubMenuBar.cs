using Paralives.UIAnimations;
using Setting;
using TMPro;
using UnityEngine;

public class UICharacterSubMenuBar : UIWindow
{
	[Header("References")]
	public ParaToggle ButtonThoughts;

	public ParaToggle ButtonProfile;

	public ParaToggle ButtonSkills;

	public ParaToggle ButtonSocial;

	public ParaToggle ButtonOccupation;

	public ParaToggle ButtonInventory;

	public ParaToggle ButtonMemories;

	public ParaToggle ButtonGoals;

	[Header("Notification - Occupations")]
	public GameObject OccupationsRedNotificationNumber;

	public TextMeshProUGUI OccupationsRedNotificationNumberLabel;

	[Header("Notification - Profile")]
	public GameObject ProfileRedNotificationNumber;

	public TextMeshProUGUI ProfileRedNotificationNumberLabel;

	[Header("Notification - Goals")]
	public GameObject GoalsRedNotificationNumber;

	public TextMeshProUGUI GoalsRedNotificationNumberLabel;

	[Header("Profile")]
	public Paralives.UIAnimations.AnimationUnit AnimationWantRewardReachedProfileTab;

	public UIProfilePersonalityLevel PersonalityLevelWidget;

	private void Update()
	{
		if (!base.IsVisible)
		{
			return;
		}
		ButtonMemories.gameObject.SetActive(Settings.Get<BrainLogic>().EnableMemoryUIForPlayers);
		ManageTutorialButtonVisibility();
		ButtonProfile.IsOn = base.UIManager.IsWindowVisible(UI.GetOrNull<UICharacterProfile>(base.PlayerOwnerIndex));
		ButtonSkills.IsOn = base.UIManager.IsWindowVisible(UI.GetOrNull<UISkills>(base.PlayerOwnerIndex));
		ButtonSocial.IsOn = base.UIManager.IsWindowVisible(UI.GetOrNull<UIRelationships>(base.PlayerOwnerIndex));
		ButtonOccupation.IsOn = base.UIManager.IsWindowVisible(UI.GetOrNull<UIOccupations>(base.PlayerOwnerIndex));
		ButtonInventory.IsOn = base.UIManager.IsWindowVisible(UI.GetOrNull<UIInventory>(base.PlayerOwnerIndex));
		ButtonMemories.IsOn = base.UIManager.IsWindowVisible(UI.GetOrNull<UIMemories>(base.PlayerOwnerIndex));
		ButtonThoughts.IsOn = base.UIManager.IsWindowVisible(UI.GetOrNull<UIThoughts>(base.PlayerOwnerIndex));
		ButtonGoals.IsOn = base.UIManager.IsWindowVisible(UI.GetOrNull<UIGoals>(base.PlayerOwnerIndex));
		if (!ButtonThoughts.IsOn)
		{
			ButtonThoughts.IsOn = !ButtonProfile.IsOn && !ButtonSkills.IsOn && !ButtonSocial.IsOn && !ButtonOccupation.IsOn && !ButtonInventory.IsOn && !ButtonGoals.IsOn && !ButtonMemories.IsOn;
			if (ButtonThoughts.IsOn)
			{
				UI.Get<UIThoughts>(base.PlayerOwnerIndex).Show();
			}
		}
		ulong selectedCharacterGUID = PlayerManager.Instance.Players[base.PlayerOwnerIndex].GetSelectedCharacterGUID();
		AssetCharacter character = AssetManager.Instance.GetCharacter(selectedCharacterGUID);
		if (character == null)
		{
			return;
		}
		int num = 0;
		if (character != null)
		{
			foreach (AssetCharacterOccupationData occupation in character.Data.Occupations)
			{
				if (occupation.IsActive)
				{
					num += occupation.PendingUpgradeCount;
				}
			}
		}
		OccupationsRedNotificationNumberLabel.text = num.ToString() ?? "";
		OccupationsRedNotificationNumber.SetActive(num > 0);
		int num2 = PersonalityManager.Instance.CharacterCanLevelUpPersonalityHowManyTimes(character);
		int num3 = PersonalityManager.Instance.CharacterCanGainHowManyLifestageUnlocks(character);
		ProfileRedNotificationNumberLabel.text = $"{num2 + num3}";
		ProfileRedNotificationNumber.SetActive(num2 + num3 > 0);
		int numberOfGoalNotifications = GoalsManager.Instance.GetNumberOfGoalNotifications(character);
		GoalsRedNotificationNumberLabel.text = numberOfGoalNotifications.ToString() ?? "";
		GoalsRedNotificationNumber.SetActive(numberOfGoalNotifications > 0);
	}

	private void ManageTutorialButtonVisibility()
	{
		if (base.PlayerOwner.Player.IsInIntro && ButtonSkills.gameObject.activeInHierarchy)
		{
			ButtonSkills.gameObject.SetActive(value: false);
			ButtonSocial.gameObject.SetActive(value: false);
			ButtonOccupation.gameObject.SetActive(value: false);
			ButtonInventory.gameObject.SetActive(value: false);
			ButtonMemories.gameObject.SetActive(value: false);
			ButtonGoals.gameObject.SetActive(value: false);
		}
		if (!base.PlayerOwner.Player.IsInIntro && !ButtonSkills.gameObject.activeInHierarchy)
		{
			ButtonSkills.gameObject.SetActive(value: true);
			ButtonSocial.gameObject.SetActive(value: true);
			ButtonOccupation.gameObject.SetActive(value: true);
			ButtonInventory.gameObject.SetActive(value: true);
			ButtonMemories.gameObject.SetActive(Settings.Get<BrainLogic>().EnableMemoryUIForPlayers);
			ButtonGoals.gameObject.SetActive(value: true);
		}
	}

	protected override void OnHide()
	{
		HideAllUIs();
	}

	public void HideAllUIs()
	{
		UI.GetOrNull<UICharacterProfile>(base.PlayerOwnerIndex)?.Hide();
		UI.GetOrNull<UISkills>(base.PlayerOwnerIndex)?.Hide();
		UI.GetOrNull<UIRelationships>(base.PlayerOwnerIndex)?.Hide();
		UI.GetOrNull<UIOccupations>(base.PlayerOwnerIndex)?.Hide();
		UI.GetOrNull<UIInventory>(base.PlayerOwnerIndex)?.Hide();
		UI.GetOrNull<UIMemories>(base.PlayerOwnerIndex)?.Hide();
		UI.GetOrNull<UIThoughts>(base.PlayerOwnerIndex)?.Hide();
		UI.GetOrNull<UIGoals>(base.PlayerOwnerIndex)?.Hide();
	}
}
