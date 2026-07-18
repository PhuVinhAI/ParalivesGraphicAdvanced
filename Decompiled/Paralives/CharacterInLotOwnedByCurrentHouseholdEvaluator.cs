public class CharacterInLotOwnedByCurrentHouseholdEvaluator : ContextEvaluator
{
	public override bool Evaluate(ContextRequirement requirement, ContextData data)
	{
		AssetCharacter character = _assetManager.GetCharacter(data.CharacterGUID);
		if (character == null)
		{
			return false;
		}
		if (character.Data.OnLotPerimeterZone == null || character.Data.OnLotPerimeterZone == null)
		{
			return false;
		}
		foreach (ulong ownedLot in HouseholdManager.Instance.CurrentHousehold.Data.OwnedLots)
		{
			if (character.Data.OnLotPerimeterZone.RealLotGUID == ownedLot)
			{
				return true;
			}
		}
		return false;
	}
}
