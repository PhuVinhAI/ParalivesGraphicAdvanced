public class CanAskInformationEvaluator : ContextEvaluator
{
	public override bool Evaluate(ContextRequirement requirement, ContextData data)
	{
		AssetSavedGame currentSavedGame = SavedGameManager.Instance.CurrentSavedGame;
		if (HouseholdManager.Instance.CurrentHousehold.Data.Characters.Contains(data.CharacterGUID))
		{
			return false;
		}
		bool flag = false;
		foreach (AssetKnownInformationOnCharacterData knownInformationOnCharacter in currentSavedGame.Data.KnownInformationOnCharacters)
		{
			if (knownInformationOnCharacter.CharacterGUID == data.CharacterGUID)
			{
				flag = true;
				if (!knownInformationOnCharacter.KnownInformation.HasFlag(requirement.KnownInformation))
				{
					return true;
				}
			}
		}
		if (!flag)
		{
			return true;
		}
		return false;
	}

	public override string GetControlPanelDisplayName(ContextRequirement requirement)
	{
		return $"Can ask information {requirement.KnownInformation}";
	}
}
