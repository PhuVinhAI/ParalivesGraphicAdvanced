using System.Collections.Generic;
using Setting;
using UnityEngine;

public class SuccessChanceOutcomeContainerProcessor : OutcomeProcessor
{
	public override OutcomeResult Process(Outcome outcome, OutcomeData data)
	{
		if (outcome.RandomSeedType != PickSeedType.PureRandom)
		{
			Random.InitState(AssetManager.Instance.GetCharacter(data.CharacterGUID).Data.GetRandomSeed(outcome.RandomSeedType));
		}
		float successRateBaseLevel = outcome.SuccessRateBaseLevel;
		List<ulong> list = new List<ulong>();
		if (outcome.SuccessRateModifiers != null)
		{
			list.AddRange(outcome.SuccessRateModifiers.GetEnumerable());
		}
		if (!outcome.UsesStaticSuccessRate)
		{
			SuccessRateBases successRateByGUID = Settings.Get<SuccessRates>().GetSuccessRateByGUID(outcome.SuccessRate);
			if (successRateByGUID != null)
			{
				successRateBaseLevel = successRateByGUID.SuccessRate;
				list.AddRange(successRateByGUID.SuccessModifierGroups.GetEnumerable());
			}
		}
		ulong skinGUID = 0uL;
		if (data.Interaction != null)
		{
			skinGUID = data.Interaction.SkinGUID;
		}
		bool flag = SuccessRateManager.Instance.IsSuccess(successRateBaseLevel, list.ToArray(), new SuccessRateData
		{
			CharacterGUID = data.CharacterGUID,
			OtherCharacterGUID = data.OtherCharacterGUID,
			SocialGroupGUID = data.SocialGroupGUID,
			SkinGUID = skinGUID
		}, outcome.IgnoreGlobalModifiers);
		Random.InitState(ParaTime.DateTimeNowTicks);
		OutcomeResult result = new OutcomeResult
		{
			ResultType = OutcomeResultTypes.Normal,
			SubResults = new List<OutcomeResult>(),
			ResultData = new List<OutcomeResultData>()
		};
		Outcome[] array = (flag ? outcome.OutcomesSuccess : outcome.OutcomesFailure);
		if (array != null)
		{
			result.ResultData.Add(new OutcomeResultData
			{
				ResultType = OutcomeResultDataTypes.SuccessChance,
				IsSuccess = flag,
				CharacterGUID = data.CharacterGUID
			});
			Outcome[] array2 = array;
			foreach (Outcome outcome2 in array2)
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
		string text = "";
		string text2 = "";
		if (outcome.OutcomesSuccess != null)
		{
			Outcome[] outcomesSuccess = outcome.OutcomesSuccess;
			foreach (Outcome outcome2 in outcomesSuccess)
			{
				text = text + OutcomeManager.Instance.GetControlPanelDisplayName(outcome2) + " ";
			}
		}
		if (outcome.OutcomesFailure != null)
		{
			Outcome[] outcomesSuccess = outcome.OutcomesFailure;
			foreach (Outcome outcome3 in outcomesSuccess)
			{
				text2 = text2 + OutcomeManager.Instance.GetControlPanelDisplayName(outcome3) + " ";
			}
		}
		string text3 = "...";
		if (outcome.SuccessRate != 0L)
		{
			SuccessRateBases successRateByGUID = Settings.Get<SuccessRates>().GetSuccessRateByGUID(outcome.SuccessRate);
			text3 = ((successRateByGUID != null) ? successRateByGUID.DisplayName : "NULL");
		}
		string text4 = (outcome.UsesStaticSuccessRate ? $"{outcome.SuccessRateBaseLevel}%" : ("Referenced rate: " + text3));
		return text4 + " (" + ((text.Length > 0) ? "Success: " : "") + text + ") (" + ((text2.Length > 0) ? "Failure: " : "") + text2 + ")";
	}
}
