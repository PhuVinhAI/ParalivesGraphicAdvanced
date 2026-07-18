public class MoneyBalanceEvaluator : ContextEvaluator
{
	public override bool Evaluate(ContextRequirement requirement, ContextData data)
	{
		if (!HouseholdManager.Instance.HasCurrentHousehold)
		{
			return false;
		}
		AssetCharacter characterByGUID = CharacterManager.Instance.GetCharacterByGUID(data.CharacterGUID);
		int num = ((characterByGUID != null && !characterByGUID.IsInHousehold) ? int.MaxValue : MoneyManager.Instance.Money);
		return ComparaisonService.Compare(requirement.Rule, num, requirement.Value);
	}

	public override (bool evaluatesTrue, float progress) EvaluateSince(ContextRequirement requirement, ContextData data)
	{
		if (!HouseholdManager.Instance.HasCurrentHousehold)
		{
			return (evaluatesTrue: false, progress: 0f);
		}
		AssetCharacter characterByGUID = CharacterManager.Instance.GetCharacterByGUID(data.CharacterGUID);
		int num = ((characterByGUID != null && !characterByGUID.IsInHousehold) ? int.MaxValue : MoneyManager.Instance.Money);
		float item = 0f;
		if (requirement.Rule == ComparaisonOperator.GreaterOrEqualThan)
		{
			item = (float)num / requirement.Value;
		}
		return (evaluatesTrue: ComparaisonService.Compare(requirement.Rule, num, requirement.Value), progress: item);
	}
}
