using System.Collections.Generic;
using Setting;

public class ReliefNeedProcessor : OutcomeProcessor
{
	public override OutcomeResult Process(Outcome outcome, OutcomeData data)
	{
		if (outcome.NeedToAffect == 0L || data.CharacterGUID == 0L)
		{
			return _errorResult;
		}
		float amount = outcome.NeedReliefValue;
		if (outcome.BasedOnVariable)
		{
			amount = ContextEvaluationManager.Instance.EvaluateFloat(outcome.VariableRequirement, new ContextData
			{
				CharacterGUID = data.CharacterGUID
			}) * outcome.Multiplier;
		}
		AssetCharacter character = AssetManager.Instance.GetCharacter(data.CharacterGUID);
		NeedManager.Instance.ChangeNeedByValue(outcome.NeedToAffect, character, amount);
		if (ReturnOutcomeResults && NeedManager.Instance.IsNeedActive(outcome.NeedToAffect, character))
		{
			return new OutcomeResult
			{
				ResultType = OutcomeResultTypes.Normal,
				ResultData = new List<OutcomeResultData>
				{
					new OutcomeResultData
					{
						ResultType = OutcomeResultDataTypes.NeedRelieved,
						CharacterGUID = data.CharacterGUID,
						NeedGUID = outcome.NeedToAffect
					}
				}
			};
		}
		return _normalResult;
	}

	public override string GetControlPanelDisplayName(Outcome outcome)
	{
		if (outcome.NeedToAffect == 0L)
		{
			return $"Relieve [No Need Set] by {outcome.NeedReliefValue}";
		}
		Need needByGUID = Settings.Get<Needs>().GetNeedByGUID(outcome.NeedToAffect);
		if (needByGUID == null)
		{
			return $"Relieve [null need] by {outcome.NeedReliefValue}";
		}
		return $"Relieve [{needByGUID.DisplayName} need] by {outcome.NeedReliefValue}";
	}
}
