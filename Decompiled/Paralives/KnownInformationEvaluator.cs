public class KnownInformationEvaluator : ContextEvaluator
{
	public override bool Evaluate(ContextRequirement requirement, ContextData data)
	{
		foreach (ulong character in HouseholdManager.Instance.CurrentHousehold.Data.Characters)
		{
			if (character == data.CharacterGUID)
			{
				return true;
			}
		}
		foreach (AssetKnownInformationOnCharacterData knownInformationOnCharacter in SavedGameManager.Instance.CurrentSavedGame.Data.KnownInformationOnCharacters)
		{
			if (knownInformationOnCharacter.CharacterGUID == data.CharacterGUID)
			{
				return knownInformationOnCharacter.KnownInformation.HasFlag(requirement.KnownInformation);
			}
		}
		return false;
	}

	public override string GetControlPanelDisplayName(ContextRequirement requirement)
	{
		if (requirement.KnownInformation == (KnownInformationOnCharacter)0)
		{
			return "Is [no information set] known";
		}
		return $"Is [{requirement.KnownInformation}] known";
	}
}
