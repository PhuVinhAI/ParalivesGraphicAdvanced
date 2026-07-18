using System.Collections.Generic;
using Setting;

public class TurnInRequestProcessor : OutcomeProcessor
{
	public override OutcomeResult Process(Outcome outcome, OutcomeData data)
	{
		if (data.CharacterGUID == 0L || data.RequestGUID == 0L)
		{
			return _errorResult;
		}
		Goal goalByGUID = Settings.Get<Goals>().GetGoalByGUID(data.RequestGUID);
		if (goalByGUID == null)
		{
			return _errorResult;
		}
		OutcomeResult result = new OutcomeResult
		{
			ResultType = OutcomeResultTypes.Normal,
			ResultData = new List<OutcomeResultData>()
		};
		GoalObjective[] objectives = goalByGUID.Objectives;
		foreach (GoalObjective goalObjective in objectives)
		{
			if (goalObjective.ObjectiveType == GoalObjectiveType.Want)
			{
				continue;
			}
			if (goalObjective.ObjectiveType == GoalObjectiveType.Money)
			{
				result.ResultData.Add(new OutcomeResultData
				{
					CharacterGUID = data.CharacterGUID,
					ResultType = OutcomeResultDataTypes.MoneyChanged,
					MoneyAmount = -goalObjective.MoneyAmount
				});
				MoneyManager.Instance.ChangeMoney(-goalObjective.MoneyAmount, 0, "Process", "C:\\Users\\poik0\\Documents\\paralives\\paralives\\Assets\\Scripts\\OutcomeManager.cs", 7355);
			}
			if (goalObjective.ObjectiveType == GoalObjectiveType.Item || goalObjective.ObjectiveType == GoalObjectiveType.SkinnedItem)
			{
				for (int j = 0; j < goalObjective.ItemAmount; j++)
				{
					result.ResultData.Add(new OutcomeResultData
					{
						CharacterGUID = data.CharacterGUID,
						ResultType = OutcomeResultDataTypes.ItemRemoved,
						ItemGUID = goalObjective.ItemGUID,
						ItemSkinGUID = goalObjective.SkinGUID
					});
					InventoryManager.Instance.RemoveFromInventory(goalObjective.ItemGUID, goalObjective.SkinGUID);
				}
			}
		}
		foreach (GoalReward reward in goalByGUID.GetRewards())
		{
			if (reward.RewardType == GoalRewardType.Item)
			{
				result.ResultData.Add(new OutcomeResultData
				{
					CharacterGUID = data.CharacterGUID,
					ResultType = OutcomeResultDataTypes.ItemAdded,
					ItemGUID = reward.ItemRewarded
				});
				InventoryManager.Instance.AddToInventory(reward.ItemRewarded, 0uL);
			}
			if (reward.RewardType == GoalRewardType.Money)
			{
				result.ResultData.Add(new OutcomeResultData
				{
					CharacterGUID = data.CharacterGUID,
					ResultType = OutcomeResultDataTypes.MoneyChanged,
					MoneyAmount = reward.MoneyAmountRewarded
				});
				MoneyManager.Instance.ChangeMoney(reward.MoneyAmountRewarded, 0, "Process", "C:\\Users\\poik0\\Documents\\paralives\\paralives\\Assets\\Scripts\\OutcomeManager.cs", 7379);
			}
			if (reward.RewardType == GoalRewardType.RelationshipLabelLevel)
			{
				result.ResultData.Add(new OutcomeResultData
				{
					CharacterGUID = data.CharacterGUID,
					ResultType = OutcomeResultDataTypes.RelationshipLabel,
					RelationshipLabelGUID = reward.RelationshipLabel,
					RelationshipLabelLevels = 1f
				});
				RelationshipManager.Instance.IncrementLabelLevel(data.CharacterGUID, data.TogetherCardTargetGUID, reward.RelationshipLabel, 1, canLevelSymmetricalRelationship: true);
			}
		}
		GoalsManager.Instance.TurnInRequest(CharacterManager.Instance.GetCharacterByGUID(data.CharacterGUID), data.RequestGUID, data.TogetherCardTargetGUID);
		return result;
	}

	public override string GetControlPanelDisplayName(Outcome outcome)
	{
		return "Turn in request";
	}
}
