using System.Collections.Generic;
using Setting;

public class UpdateCharacterGoals : ParaSystemBase
{
	public override void Update()
	{
		if (!SavedGameManager.Instance.HasLoadedSavedGame || !HouseholdManager.Instance.HasCurrentHousehold)
		{
			return;
		}
		Goals goals = Settings.Get<Goals>();
		List<ulong> list = new List<ulong>();
		foreach (ulong character in HouseholdManager.Instance.CurrentHousehold.Data.Characters)
		{
			AssetCharacter characterByGUID = CharacterManager.Instance.GetCharacterByGUID(character);
			if (characterByGUID.Data.IsDeadOrTakenAway || characterByGUID.IsDummy || characterByGUID.Data.GoalsSaveData == null)
			{
				continue;
			}
			List<AssetCharacterGoalData> list2 = new List<AssetCharacterGoalData>();
			foreach (AssetCharacterGoalData goalsSaveDatum in characterByGUID.Data.GoalsSaveData)
			{
				if (goalsSaveDatum.IsCompletedAndAllRewardsClaimed)
				{
					continue;
				}
				Goal goalByGUID = goals.GetGoalByGUID(goalsSaveDatum.GoalGUID);
				if (goalByGUID.GoalType == GoalType.Request)
				{
					AssetCharacter characterByGUID2 = CharacterManager.Instance.GetCharacterByGUID(goalsSaveDatum.OfferedBy);
					if (characterByGUID2 == null || characterByGUID2.Data.IsDead)
					{
						list2.Add(goalsSaveDatum);
						continue;
					}
				}
				bool flag = GoalsManager.Instance.IsGoalCompleted(characterByGUID, goalsSaveDatum.GoalGUID);
				if (!goalsSaveDatum.HasBeenCompleted && flag)
				{
					if (!list.Contains(goalsSaveDatum.GoalGUID))
					{
						ulong notificationGUID = ((goalByGUID.GoalType == GoalType.LifeGoal) ? goals.NotificationGoalCompleted : goals.NotificationRequestCompleted);
						NotificationManager.Instance.ShowNotification(new NotificationData
						{
							NotificationGUID = notificationGUID,
							CharacterGUIDs = new ulong[1] { characterByGUID.GUID },
							Requester = goalsSaveDatum.OfferedBy
						});
					}
					if (goalByGUID.IsHouseholdGoal && !list.Contains(goalsSaveDatum.GoalGUID))
					{
						list.Add(goalsSaveDatum.GoalGUID);
					}
					MemoryManager.Instance.WriteMemory(characterByGUID, MemoryLogType.GoalCompleted, new MemoryData
					{
						GoalGUID = goalsSaveDatum.GoalGUID
					}, forceEvenPaused: true);
				}
				goalsSaveDatum.HasBeenCompleted = flag;
				if (flag && GoalsManager.Instance.AreAllRewardsCollectedFromGoal(characterByGUID, goalsSaveDatum.GoalGUID))
				{
					goalsSaveDatum.IsCompletedAndAllRewardsClaimed = true;
				}
			}
			foreach (AssetCharacterGoalData item in list2)
			{
				characterByGUID.Data.GoalsSaveData.Remove(item);
			}
			characterByGUID.IsSaveDirty = true;
		}
	}
}
