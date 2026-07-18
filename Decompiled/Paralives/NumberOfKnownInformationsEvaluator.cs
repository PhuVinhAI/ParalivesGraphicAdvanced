public class NumberOfKnownInformationsEvaluator : ContextEvaluator
{
	public override float EvaluateFloat(ContextRequirement requirement, ContextData data)
	{
		foreach (ulong character in HouseholdManager.Instance.CurrentHousehold.Data.Characters)
		{
			if (character == data.CharacterGUID)
			{
				return 0f;
			}
		}
		int num = 0;
		foreach (AssetKnownInformationOnCharacterData knownInformationOnCharacter in SavedGameManager.Instance.CurrentSavedGame.Data.KnownInformationOnCharacters)
		{
			if (knownInformationOnCharacter.CharacterGUID != data.CharacterGUID)
			{
				continue;
			}
			for (int i = 0; i < 16; i++)
			{
				if (knownInformationOnCharacter.KnownInformation.HasFlag((KnownInformationOnCharacter)i))
				{
					num++;
				}
			}
		}
		return (float)num * requirement.Score;
	}

	public override string GetControlPanelDisplayName(ContextRequirement requirement)
	{
		return $"Number of informations known * {requirement.Score}%";
	}
}
