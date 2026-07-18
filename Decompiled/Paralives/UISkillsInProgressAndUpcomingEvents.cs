using System.Collections.Generic;
using Setting;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class UISkillsInProgressAndUpcomingEvents : UIWindow
{
	[Header("References")]
	public GameObject SkillList;

	public UIList SkillItemList;

	public GameObject UpcomingEventsList;

	public UIList UpcomingEventsItemList;

	public UIContainer UITutorialOverlayStorycard;

	public UIContainer UITutorialOverlayFirstBill;

	public UIGoalItem UIGoalItem;

	[Header("Extra Buttons")]
	public UIContainer ButtonDailyStoryCards;

	public GameObject ButtonNewspaper;

	public TextMeshProUGUI LabelNewspaperNotificationCount;

	public GameObject ButtonMailbox;

	public TextMeshProUGUI LabelMailboxNotificationCount;

	private int _lastFrameSkills;

	private int _lastFrameBars;

	private void Start()
	{
		UITutorialOverlayStorycard.IsVisible = false;
		UITutorialOverlayStorycard.gameObject.SetActive(value: true);
		UITutorialOverlayFirstBill.IsVisible = false;
		UITutorialOverlayFirstBill.gameObject.SetActive(value: true);
		UIGoalItem.gameObject.SetActive(value: false);
	}

	private void Update()
	{
		if (!base.IsVisible || GameLoadingManager.State != State.Game)
		{
			return;
		}
		ButtonDailyStoryCards.IsVisible = Settings.Get<StoryCards>().EnableStoryCards && HouseholdManager.Instance.CurrentHousehold.Data.StoryCardsReady;
		ButtonDailyStoryCards.gameObject.SetActive(ButtonDailyStoryCards.IsVisible);
		Newspapers newspapers = Settings.Get<Newspapers>();
		int numberOfUnreadNewspaper = NewspaperManager.Instance.GetNumberOfUnreadNewspaper();
		ButtonNewspaper.SetActive(newspapers.EnableNewspapers && numberOfUnreadNewspaper > 0);
		if (ButtonNewspaper.activeInHierarchy)
		{
			LabelNewspaperNotificationCount.text = numberOfUnreadNewspaper.ToString();
		}
		int num = (Settings.Get<Mailbox>().EnableMailbox ? MailboxManager.Instance.GetNumberOfUnreadLetters() : 0);
		ButtonMailbox.SetActive(num > 0);
		if (ButtonMailbox.activeInHierarchy)
		{
			LabelMailboxNotificationCount.text = num.ToString();
		}
		List<ulong> selectedCharactersGUID = PlayerManager.Instance.Players[0].SelectedCharactersGUID;
		if (selectedCharactersGUID.Count == 0)
		{
			SkillList.SetActive(value: false);
			return;
		}
		Skills setting = Settings.Get<Skills>();
		Occupations occupations = Settings.Get<Occupations>();
		int num2 = 0;
		int num3 = 0;
		Dictionary<ulong, List<AssetCharacter>> dictionary = new Dictionary<ulong, List<AssetCharacter>>();
		int num4 = 0;
		int num5 = 0;
		foreach (ulong item in selectedCharactersGUID)
		{
			AssetCharacter character = AssetManager.Instance.GetCharacter(item);
			if (character == null)
			{
				continue;
			}
			List<ulong> currentlyLevelingSkills = SkillManager.Instance.GetCurrentlyLevelingSkills(character);
			List<ulong> currentlyBurstSkills = SkillManager.Instance.GetCurrentlyBurstSkills(character);
			currentlyLevelingSkills.AddRange(currentlyBurstSkills);
			foreach (ulong item2 in currentlyLevelingSkills)
			{
				if (!dictionary.ContainsKey(item2))
				{
					dictionary.Add(item2, new List<AssetCharacter>());
					num4++;
				}
				num5++;
				if (!dictionary[item2].Contains(character))
				{
					dictionary[item2].Add(character);
				}
			}
			if (character.Data.Occupations != null && character.IsInHousehold)
			{
				for (int i = 0; i < character.Data.Occupations.Count; i++)
				{
					AssetCharacterOccupationData assetCharacterOccupationData = character.Data.Occupations[i];
					if (!assetCharacterOccupationData.IsActive)
					{
						continue;
					}
					Occupation occupationByGUID = occupations.GetOccupationByGUID(assetCharacterOccupationData.Occupation);
					if (occupationByGUID == null)
					{
						continue;
					}
					int minutesUntilStart = OccupationsManager.Instance.GetMinutesUntilStart(character, i);
					if (minutesUntilStart <= 120)
					{
						(ScheduleDaysOfWeek, OccupiedHours) scheduleModifiedWithExtras = OccupationsManager.Instance.GetScheduleModifiedWithExtras(character, i);
						float num6 = scheduleModifiedWithExtras.Item2.StartTime + scheduleModifiedWithExtras.Item2.Duration;
						if (!(ParaTime.MinutesOfDay > num6))
						{
							num5++;
							UpcomingEventsItemList.GetItemAtIndex<UIUpcomingEventsItem>(num3++).Refresh(character, minutesUntilStart, num6, occupationByGUID.Type, character.Data.CurrentOccupationIndex == i, OccupationsManager.Instance.IsOccupationRabbitHole(character, character.Data.CurrentOccupationIndex));
						}
					}
				}
			}
			if (character.Data.IsAtDaycare)
			{
				num5++;
				UpcomingEventsItemList.GetItemAtIndex<UIUpcomingEventsItem>(num3++).RefreshDaycare(character);
			}
		}
		UpcomingEventsItemList.DeactivateAndPoolAllItemsAtIndexAndAfter(num3);
		UpcomingEventsList.SetActive(num3 > 0);
		foreach (KeyValuePair<ulong, List<AssetCharacter>> item3 in dictionary)
		{
			SkillItemList.GetItemAtIndex<UISkillsInProgressItem>(num2).UpdateSkillItem(setting, item3.Key, item3.Value);
			num2++;
		}
		SkillItemList.DeactivateAndPoolAllItemsAtIndexAndAfter(num2);
		SkillList.SetActive(num2 > 0);
		bool num7 = base.PlayerOwner.Player.SelectedCharactersGUID.Count == 1;
		AssetCharacter characterByGUID = CharacterManager.Instance.GetCharacterByGUID(base.PlayerOwner.Player.GetSelectedCharacterGUID());
		ulong num8 = characterByGUID?.Data.TrackedGoal ?? 0;
		bool flag = false;
		if (num7 && num8 != 0L)
		{
			AssetCharacterGoalData goalDataFromGoalGUID = GoalsManager.Instance.GetGoalDataFromGoalGUID(characterByGUID, characterByGUID.Data.TrackedGoal);
			if (goalDataFromGoalGUID != null)
			{
				if (goalDataFromGoalGUID.IsCompletedAndAllRewardsClaimed)
				{
					characterByGUID.Data.TrackedGoal = 0uL;
				}
				else
				{
					flag = true;
					UIGoalItem.InitGoal(goalDataFromGoalGUID.GoalGUID, characterByGUID, null, this, goalDataFromGoalGUID.OfferedBy);
				}
			}
		}
		UIGoalItem.gameObject.SetActive(flag);
		if (num5 != _lastFrameBars || num4 != _lastFrameSkills || (flag && (UIGoalItem.HasJustToggled || UIGoalItem.ShouldForceRefresh)))
		{
			if (flag)
			{
				UIGoalItem.HasJustToggled = false;
			}
			if (UIGoalItem.ShouldForceRefresh)
			{
				UIGoalItem.ShouldForceRefresh = false;
			}
			if (num5 != _lastFrameBars)
			{
				_lastFrameBars = num5;
			}
			if (num4 != _lastFrameSkills)
			{
				_lastFrameSkills = num4;
			}
			RectTransform[] componentsInChildren = GetComponentsInChildren<RectTransform>();
			for (int num9 = componentsInChildren.Length - 1; num9 >= 0; num9--)
			{
				LayoutRebuilder.ForceRebuildLayoutImmediate(componentsInChildren[num9]);
			}
		}
	}

	public void ShowTutorialStorycardOverlay(bool show)
	{
		UITutorialOverlayStorycard.IsVisible = show;
	}

	public void ShowTutorialFirstBillOverlay(bool show)
	{
		UITutorialOverlayFirstBill.IsVisible = show;
	}
}
