using System.Collections.Generic;

public class SelectedCharacterCountOnlyHouseholdEvaluator : ContextEvaluator
{
	public override bool Evaluate(ContextRequirement requirement, ContextData data)
	{
		AssetHousehold currentHousehold = HouseholdManager.Instance.CurrentHousehold;
		List<ulong> selectedCharactersGUID = PlayerManager.Instance.Players[data.PlayerIndex].SelectedCharactersGUID;
		int num = 0;
		foreach (ulong item in selectedCharactersGUID)
		{
			if (currentHousehold.Data.Characters.Contains(item))
			{
				num++;
			}
		}
		return ComparaisonService.Compare(requirement.Rule, num, requirement.Value);
	}
}
