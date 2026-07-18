public class CharactersInLotWithOccupationUnlockableScoreEvaluator : ContextEvaluator
{
	public override float EvaluateFloat(ContextRequirement requirement, ContextData data)
	{
		int num = 0;
		AssetHousehold householdOwnerOfLot = HouseholdManager.Instance.GetHouseholdOwnerOfLot(data.LotGUID);
		if (householdOwnerOfLot == null)
		{
			return 0f;
		}
		foreach (ulong character2 in householdOwnerOfLot.Data.Characters)
		{
			AssetCharacter character = _assetManager.GetCharacter(character2);
			if (character.Data.IsDeadOrTakenAway || character.IsDummy || character.DoNotLoadVisual)
			{
				continue;
			}
			data.CharacterGUID = character2;
			bool flag = false;
			foreach (AssetCharacterOccupationData occupation in character.Data.Occupations)
			{
				if (!occupation.IsActive || occupation.Extras == null)
				{
					continue;
				}
				foreach (AssetCharacterOccupationUnlockableData extra in occupation.Extras)
				{
					if (extra.OccupationUnlockable == requirement.OccupationUnlockable)
					{
						num++;
						flag = true;
						break;
					}
				}
				if (flag)
				{
					break;
				}
			}
			if (flag)
			{
				continue;
			}
			foreach (AssetCharacterOccupationUnlockableData occupationExpertise in character.Data.OccupationExpertises)
			{
				if (occupationExpertise.OccupationUnlockable == requirement.OccupationUnlockable)
				{
					num++;
					flag = true;
					break;
				}
			}
		}
		return (float)num * requirement.Score;
	}
}
