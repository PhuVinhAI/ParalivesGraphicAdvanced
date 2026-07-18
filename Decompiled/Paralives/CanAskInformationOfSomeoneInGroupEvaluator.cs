public class CanAskInformationOfSomeoneInGroupEvaluator : ContextEvaluator
{
	public override bool Evaluate(ContextRequirement requirement, ContextData data)
	{
		SocialGroup socialGroupByGUID = SocialGroupManager.Instance.GetSocialGroupByGUID(data.SocialGroupGUID);
		if (socialGroupByGUID == null)
		{
			return false;
		}
		AssetSavedGame currentSavedGame = SavedGameManager.Instance.CurrentSavedGame;
		foreach (ulong item in socialGroupByGUID.CharactersInGroup)
		{
			if (HouseholdManager.Instance.CurrentHousehold.Data.Characters.Contains(item))
			{
				continue;
			}
			bool flag = false;
			foreach (AssetKnownInformationOnCharacterData knownInformationOnCharacter in currentSavedGame.Data.KnownInformationOnCharacters)
			{
				if (knownInformationOnCharacter.CharacterGUID == item)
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
		}
		return false;
	}

	public override string GetControlPanelDisplayName(ContextRequirement requirement)
	{
		return $"Can ask information {requirement.KnownInformation} of someone in group";
	}
}
