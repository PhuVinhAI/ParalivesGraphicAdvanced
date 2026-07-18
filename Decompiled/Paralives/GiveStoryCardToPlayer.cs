using Setting;

public class GiveStoryCardToPlayer : ParaSystemBase
{
	public override void Update()
	{
		if (!SavedGameManager.Instance.HasLoadedSavedGame || PlayerManager.Instance.HybridPlayer1.Player.IsInIntro)
		{
			return;
		}
		StoryCards storyCards = Settings.Get<StoryCards>();
		if (!storyCards.EnableStoryCards || !HouseholdManager.Instance.HasCurrentHousehold || PlayerManager.Instance.HybridPlayer1.Player.State != GameStates.LiveMode || PlayerManager.Instance.HybridPlayer1.IsInTownMap())
		{
			return;
		}
		int day = ParaTime.Day;
		bool flag = day != 0 && day > SavedGameManager.Instance.CurrentSavedGame.Data.DayOfLastStoryCardGiven;
		bool flag2 = false;
		bool flag3 = false;
		bool flag4 = false;
		if (storyCards.StartOfTimeToGiveDailyStoryCard <= storyCards.EndOfTimeToGiveDailyStoryCard)
		{
			flag2 = ParaTime.MinutesOfDay > storyCards.StartOfTimeToGiveDailyStoryCard && ParaTime.MinutesOfDay < storyCards.EndOfTimeToGiveDailyStoryCard;
			flag3 = storyCards.GiveStoryCardAutomaticallyAfterTimePeriod && ParaTime.MinutesOfDay > storyCards.EndOfTimeToGiveDailyStoryCard;
		}
		else
		{
			flag4 = day == SavedGameManager.Instance.CurrentSavedGame.Data.DayOfLastStoryCardGiven && ParaTime.MinutesOfDay > storyCards.StartOfTimeToGiveDailyStoryCard;
			flag = flag || flag4;
			flag2 = ParaTime.MinutesOfDay > storyCards.StartOfTimeToGiveDailyStoryCard || ParaTime.MinutesOfDay < storyCards.EndOfTimeToGiveDailyStoryCard;
			flag3 = storyCards.GiveStoryCardAutomaticallyAfterTimePeriod && ParaTime.MinutesOfDay > storyCards.EndOfTimeToGiveDailyStoryCard && ParaTime.MinutesOfDay < storyCards.StartOfTimeToGiveDailyStoryCard;
		}
		if (!flag || !(flag2 || flag3))
		{
			return;
		}
		bool flag5 = true;
		if (!flag3)
		{
			ContextRequirement[] requirementsToGetDailyStoryCards = storyCards.RequirementsToGetDailyStoryCards;
			if (requirementsToGetDailyStoryCards != null)
			{
				ContextData data = default(ContextData);
				for (int i = 0; i < requirementsToGetDailyStoryCards.Length; i++)
				{
					if (!ContextEvaluationManager.Instance.Evaluate(requirementsToGetDailyStoryCards[i], data))
					{
						flag5 = false;
						break;
					}
				}
			}
		}
		if (flag5)
		{
			StoryCardManager.Instance.GiveStoryCard();
			if (SavedGameManager.Instance.CurrentSavedGame.Data.DayOfLastStoryCardGiven <= 0)
			{
				UI.Get<UISkillsInProgressAndUpcomingEvents>(0).ShowTutorialStorycardOverlay(show: true);
			}
			else
			{
				NotificationManager.Instance.ShowNotification(new NotificationData
				{
					NotificationGUID = (flag3 ? storyCards.StoryCardNotificationWhen5am : storyCards.StoryCardNotificationWhenAsleep)
				});
			}
			SavedGameManager.Instance.CurrentSavedGame.Data.DayOfLastStoryCardGiven = (flag4 ? (ParaTime.Day + 1) : ParaTime.Day);
		}
	}
}
