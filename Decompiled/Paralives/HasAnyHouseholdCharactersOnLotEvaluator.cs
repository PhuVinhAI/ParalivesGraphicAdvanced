public class HasAnyHouseholdCharactersOnLotEvaluator : ContextEvaluator
{
	public override bool Evaluate(ContextRequirement requirement, ContextData data)
	{
		if (data.LotGUID == 0L)
		{
			return false;
		}
		if (!HouseholdManager.Instance.HasCurrentHousehold)
		{
			return false;
		}
		foreach (ulong item in HouseholdManager.Instance.GetCharactersInCurrentHousehold())
		{
			AssetCharacter characterByGUID = CharacterManager.Instance.GetCharacterByGUID(item);
			if (characterByGUID != null && CharacterManager.Instance.GetLotForCharacter(characterByGUID) == data.LotGUID)
			{
				return true;
			}
		}
		return false;
	}
}
