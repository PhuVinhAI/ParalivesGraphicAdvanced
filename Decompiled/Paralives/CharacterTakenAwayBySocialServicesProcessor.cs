using UnityEngine;

public class CharacterTakenAwayBySocialServicesProcessor : OutcomeProcessor
{
	public override OutcomeResult Process(Outcome outcome, OutcomeData data)
	{
		AssetCharacter characterByGUID = CharacterManager.Instance.GetCharacterByGUID(data.CharacterGUID);
		if (characterByGUID == null)
		{
			return _errorResult;
		}
		AssetCharacter characterByGUID2 = CharacterManager.Instance.GetCharacterByGUID(characterByGUID.Data.CarriedByCharacterGUID);
		if (characterByGUID2 != null)
		{
			characterByGUID2.Data.CarryingCharacterGUID = 0uL;
		}
		characterByGUID.Data.TakenAwayBySocialServices = true;
		characterByGUID.Data.HouseholdLastIn = characterByGUID.Household.GUID;
		characterByGUID.Data.CarriedState = CharacterCarriedStates.None;
		characterByGUID.Data.CarriedLocatorStateStartTime = Time.time;
		characterByGUID.Data.CarriedByCharacterGUID = 0uL;
		return _normalResult;
	}

	public override string GetControlPanelDisplayName(Outcome outcome)
	{
		return "Character is taken away by social services";
	}
}
