using System.Collections.Generic;
using Setting;
using UnityEngine;

public class GenerateRequests : ParaSystemBase
{
	public override void Update()
	{
		if (!HouseholdManager.Instance.HasCurrentHousehold)
		{
			return;
		}
		Goals goals = Settings.Get<Goals>();
		if (ParaTime.Day <= ParaTime.LastDay && GoalsManager.Instance.RequestsGeneratedOnce)
		{
			return;
		}
		GoalsManager.Instance.CurrentRequests.Clear();
		List<ulong> list = new List<ulong>();
		Goal[] allGoals = goals.AllGoals;
		foreach (Goal goal in allGoals)
		{
			if (goal.GoalType != GoalType.LifeGoal && goal.RarityTier != 0L && GoalsManager.Instance.CheckCooldownForRequest(goal.GUID, goals.Cooldown))
			{
				int goalRarityByGUID = goals.GetGoalRarityByGUID(goal.RarityTier);
				for (int j = 0; j < goalRarityByGUID; j++)
				{
					list.Add(goal.GUID);
				}
			}
		}
		if (list.Count == 0)
		{
			GoalsManager.Instance.RequestsGeneratedOnce = true;
			return;
		}
		int num = (int)((ulong)((long)ParaTime.Day + (long)SavedGameManager.Instance.CurrentSavedGameGUID) % 2147483647uL);
		Random.InitState(num);
		int num2 = Random.Range(goals.MinimumDailyRequests, goals.MaximumDailyRequests);
		for (int k = 0; k < num2; k++)
		{
			Random.InitState(num);
			ulong randomRequest = list[Random.Range(0, list.Count)];
			list.RemoveAll((ulong item) => item == randomRequest);
			Random.InitState((int)((ulong)((long)randomRequest + (long)num) % 2147483647uL));
			ulong requesterGUID = (ulong)Random.Range(0f, 9.2E+18f);
			Random.InitState(ParaTime.DateTimeNowTicks);
			AssetCharacter requesterFromGUID = GoalsManager.Instance.GetRequesterFromGUID(requesterGUID);
			if (requesterFromGUID != null)
			{
				GoalsManager.Instance.CurrentRequests.Add((randomRequest, requesterFromGUID.GUID));
			}
		}
		GoalsManager.Instance.RequestsGeneratedOnce = true;
	}
}
