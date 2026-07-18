using System.Collections.Generic;

public class TeleportToOwnedLotWithOtherHouseholdMemberPresent : OutcomeProcessor
{
	public override OutcomeResult Process(Outcome outcome, OutcomeData data)
	{
		if (!HouseholdManager.Instance.HasCurrentHousehold || !HouseholdManager.Instance.HasAtLeastOneLot)
		{
			return _errorResult;
		}
		AssetCharacter character = AssetManager.Instance.GetCharacter(data.CharacterGUID);
		List<ulong> ownedLotsOfCharacterHousehold = HouseholdManager.Instance.GetOwnedLotsOfCharacterHousehold(data.CharacterGUID);
		if (ownedLotsOfCharacterHousehold == null)
		{
			return _errorResult;
		}
		foreach (ulong character2 in HouseholdManager.Instance.CurrentHousehold.Data.Characters)
		{
			if (character2 == data.CharacterGUID)
			{
				continue;
			}
			AssetCharacterData data2 = AssetManager.Instance.GetCharacter(character2).Data;
			if (!(data2.OnLotPerimeterZone == null) && ownedLotsOfCharacterHousehold.Contains(data2.OnLotPerimeterZone.RealLotGUID))
			{
				if (character.Data.OnLotPerimeterZone != null && character.Data.OnLotPerimeterZone.RealLotGUID == data2.OnLotPerimeterZone.RealLotGUID)
				{
					return _normalResult;
				}
				character.Data.Position = data2.Position;
				PathfindingManager.Instance.Unstuck(character);
				return _normalResult;
			}
		}
		return _errorResult;
	}

	public override string GetControlPanelDisplayName(Outcome outcome)
	{
		return "Teleport character to owned lot with other household member present";
	}
}
