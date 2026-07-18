using Setting;

public class WillGetFiredAfterOneMoreStrikeEvaluator : ContextEvaluator
{
	public override bool Evaluate(ContextRequirement requirement, ContextData data)
	{
		AssetCharacter character = _assetManager.GetCharacter(data.CharacterGUID);
		for (int i = 0; i < character.Data.Occupations.Count; i++)
		{
			AssetCharacterOccupationData assetCharacterOccupationData = character.Data.Occupations[i];
			if (assetCharacterOccupationData.IsActive)
			{
				int maxNumberOfStrikesToGetFired = Settings.Get<Occupations>().GetMaxNumberOfStrikesToGetFired(character, i);
				if (assetCharacterOccupationData.NumberOfStrikes == maxNumberOfStrikesToGetFired - 1)
				{
					return true;
				}
			}
		}
		return false;
	}

	public override string GetControlPanelDisplayName(ContextRequirement requirement)
	{
		return "Will get fired after one more strike in one of their occupations";
	}
}
