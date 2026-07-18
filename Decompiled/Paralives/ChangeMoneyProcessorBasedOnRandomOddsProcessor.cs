using System.Collections.Generic;
using UnityEngine;

public class ChangeMoneyProcessorBasedOnRandomOddsProcessor : OutcomeProcessor
{
	public override OutcomeResult Process(Outcome outcome, OutcomeData data)
	{
		if (outcome.MoneyAmounts == null || outcome.MoneyOdds == null || outcome.MoneyAmounts.Length == 0 || outcome.MoneyAmounts.Length != outcome.MoneyOdds.Length)
		{
			return _errorResult;
		}
		List<int> list = new List<int>();
		for (int i = 0; i < outcome.MoneyAmounts.Length; i++)
		{
			IntAndGuid intAndGuid = outcome.MoneyAmounts[i];
			IntAndGuid intAndGuid2 = outcome.MoneyOdds[i];
			for (int j = 0; j < (int)intAndGuid2; j++)
			{
				list.Add(intAndGuid);
			}
		}
		int index = Random.Range(0, list.Count - 1);
		int amount = list[index];
		MoneyManager.Instance.ChangeMoney(amount, 0, "Process", "C:\\Users\\poik0\\Documents\\paralives\\paralives\\Assets\\Scripts\\OutcomeManager.cs", 1895);
		return _normalResult;
	}

	public override string GetControlPanelDisplayName(Outcome outcome)
	{
		return "Change money by random amount";
	}
}
