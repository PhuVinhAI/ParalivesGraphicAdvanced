using System.Collections.Generic;
using Setting;

public class PerformOutcomeOnPairsOfCharactersMeetingTogetherCardRequirementsProcessor : OutcomeProcessor
{
	public override OutcomeResult Process(Outcome outcome, OutcomeData data)
	{
		SocialGroup socialGroupByGUID = SocialGroupManager.Instance.GetSocialGroupByGUID(data.SocialGroupGUID);
		if (socialGroupByGUID == null)
		{
			return _errorResult;
		}
		TogetherCard cardByGUID = Settings.Get<Together>().GetCardByGUID(data.TogetherCardGUID);
		if (cardByGUID == null)
		{
			return _errorResult;
		}
		List<ulong> list = new List<ulong>();
		List<ContextRequirement> allCardRequirements = TogetherManager.Instance.GetAllCardRequirements(cardByGUID, onlyGetMultipleRequirements: true);
		ContextData data2 = new ContextData
		{
			SocialGroupGUID = data.SocialGroupGUID
		};
		foreach (ulong item3 in socialGroupByGUID.CharactersInGroup)
		{
			ulong item = (data2.CharacterGUID = item3);
			bool flag = true;
			foreach (ContextRequirement item4 in allCardRequirements)
			{
				if (!ContextEvaluationManager.Instance.Evaluate(item4, data2))
				{
					flag = false;
					break;
				}
			}
			if (flag)
			{
				list.Add(item);
			}
		}
		if (list.Count == 0)
		{
			return _errorResult;
		}
		OutcomeResult result = new OutcomeResult
		{
			SubResults = new List<OutcomeResult>()
		};
		Outcome[] outcomesToPerform = outcome.OutcomesToPerform;
		foreach (Outcome outcome2 in outcomesToPerform)
		{
			for (int j = 0; j < list.Count - 1; j++)
			{
				for (int k = j + 1; k < list.Count; k++)
				{
					data.CharacterGUID = list[j];
					data.OtherCharacterGUID = list[k];
					OutcomeResult item2 = OutcomeManager.Instance.ProcessOutcome(outcome2, data, ReturnOutcomeResults);
					if (ReturnOutcomeResults)
					{
						result.SubResults.Add(item2);
					}
				}
			}
		}
		if (ReturnOutcomeResults)
		{
			return result;
		}
		return _normalResult;
	}

	public override string GetControlPanelDisplayName(Outcome outcome)
	{
		string text = "";
		if (outcome.OutcomesToPerform != null)
		{
			Outcome[] outcomesToPerform = outcome.OutcomesToPerform;
			foreach (Outcome outcome2 in outcomesToPerform)
			{
				text = text + OutcomeManager.Instance.GetControlPanelDisplayName(outcome2) + " ";
			}
		}
		return "Perform outcome " + text + "on pairs of characters meeting together card requirements";
	}
}
