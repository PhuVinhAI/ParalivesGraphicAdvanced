using System.Collections.Generic;

public class PerformOutcomeOnAllCharactersInGroupProcessor : OutcomeProcessor
{
	public override OutcomeResult Process(Outcome outcome, OutcomeData data)
	{
		if (outcome.OutcomesToPerform == null || outcome.OutcomesToPerform.Length == 0)
		{
			return _errorResult;
		}
		SocialGroup socialGroupByGUID = SocialGroupManager.Instance.GetSocialGroupByGUID(data.SocialGroupGUID);
		if (socialGroupByGUID == null)
		{
			socialGroupByGUID = SocialGroupManager.Instance.GetSocialGroupByGUID(SocialGroupManager.Instance.GetCurrentSocialGroup(AssetManager.Instance.GetCharacter(data.CharacterGUID)));
		}
		List<ulong> list = new List<ulong>();
		if (socialGroupByGUID == null)
		{
			if (outcome.IgnoringSelf)
			{
				return _errorResult;
			}
			list.Add(data.CharacterGUID);
		}
		else
		{
			list = socialGroupByGUID.CharactersInGroup;
		}
		OutcomeResult result = new OutcomeResult
		{
			SubResults = new List<OutcomeResult>()
		};
		ulong characterGUID = data.CharacterGUID;
		foreach (ulong item2 in list)
		{
			if (outcome.IgnoringSelf && item2 == characterGUID)
			{
				continue;
			}
			if (outcome.TargettedCharacterRequirement != null)
			{
				ContextData data2 = new ContextData
				{
					CharacterGUID = item2,
					SocialGroupGUID = data.SocialGroupGUID
				};
				if (!ContextEvaluationManager.Instance.Evaluate(outcome.TargettedCharacterRequirement, data2))
				{
					continue;
				}
			}
			data.CharacterGUID = item2;
			Outcome[] outcomesToPerform = outcome.OutcomesToPerform;
			foreach (Outcome outcome2 in outcomesToPerform)
			{
				OutcomeResult item = OutcomeManager.Instance.ProcessOutcome(outcome2, data, ReturnOutcomeResults);
				if (ReturnOutcomeResults)
				{
					result.SubResults.Add(item);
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
		string text = (outcome.IgnoringSelf ? " (ignoring self)" : "");
		string text2 = ((outcome.TargettedCharacterRequirement == null) ? "" : " (meeting requirements)");
		return "Perform outcomes on all characters in group" + text + text2;
	}
}
