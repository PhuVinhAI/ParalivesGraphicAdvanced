using System.Collections.Generic;

public class ChangeMoneyProcessor : OutcomeProcessor
{
	public override OutcomeResult Process(Outcome outcome, OutcomeData data)
	{
		AssetCharacter characterByGUID = CharacterManager.Instance.GetCharacterByGUID(data.CharacterGUID);
		if (characterByGUID == null)
		{
			return _errorResult;
		}
		if (characterByGUID.IsInHousehold)
		{
			MoneyManager.Instance.ChangeMoney(outcome.MoneyAmount, 0, "Process", "C:\\Users\\poik0\\Documents\\paralives\\paralives\\Assets\\Scripts\\OutcomeManager.cs", 1915);
		}
		if (ReturnOutcomeResults)
		{
			return new OutcomeResult
			{
				ResultType = OutcomeResultTypes.Normal,
				ResultData = new List<OutcomeResultData>
				{
					new OutcomeResultData
					{
						ResultType = OutcomeResultDataTypes.MoneyChanged,
						CharacterGUID = data.CharacterGUID,
						MoneyAmount = outcome.MoneyAmount
					}
				}
			};
		}
		return _normalResult;
	}

	public override string GetControlPanelDisplayName(Outcome outcome)
	{
		return $"Change money by {outcome.MoneyAmount}";
	}
}
