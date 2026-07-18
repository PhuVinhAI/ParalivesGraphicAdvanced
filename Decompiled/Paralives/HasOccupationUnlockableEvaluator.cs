using Setting;

public class HasOccupationUnlockableEvaluator : ContextEvaluator
{
	public override bool Evaluate(ContextRequirement requirement, ContextData data)
	{
		if (!ControlPanelDataProvided(requirement.OccupationUnlockable))
		{
			return false;
		}
		AssetCharacter character = _assetManager.GetCharacter(data.CharacterGUID);
		OccupationUnlockable occupationUnlockableByGUID = Settings.Get<Occupations>().GetOccupationUnlockableByGUID(requirement.OccupationUnlockable);
		if (occupationUnlockableByGUID == null)
		{
			return false;
		}
		if (occupationUnlockableByGUID.Type == OccupationUnlockableTypes.Extra)
		{
			if (requirement.OccupationFrom == OccupationFrom.CurrentlyAffectedOccupation)
			{
				AssetCharacterOccupationData characterOccupationDataByIndex = OccupationsManager.Instance.GetCharacterOccupationDataByIndex(character, character.Data.CurrentlyAffectedOccupationIndex);
				if (characterOccupationDataByIndex == null)
				{
					return false;
				}
				return OccupationsManager.Instance.HasExtra(characterOccupationDataByIndex, requirement.OccupationUnlockable);
			}
			if (requirement.OccupationFrom == OccupationFrom.ContextDataOccupationIndex)
			{
				AssetCharacterOccupationData characterOccupationDataByIndex2 = OccupationsManager.Instance.GetCharacterOccupationDataByIndex(character, data.OccupationIndex);
				if (characterOccupationDataByIndex2 == null)
				{
					return false;
				}
				return OccupationsManager.Instance.HasExtra(characterOccupationDataByIndex2, requirement.OccupationUnlockable);
			}
			if (requirement.OccupationFrom == OccupationFrom.AnyActiveOccupation)
			{
				foreach (AssetCharacterOccupationData occupation in character.Data.Occupations)
				{
					if (occupation.IsActive && OccupationsManager.Instance.HasExtra(occupation, requirement.OccupationUnlockable))
					{
						return true;
					}
				}
			}
		}
		else if (occupationUnlockableByGUID.Type == OccupationUnlockableTypes.Expertise)
		{
			if (character.Data.OccupationExpertises == null)
			{
				return false;
			}
			foreach (AssetCharacterOccupationUnlockableData occupationExpertise in character.Data.OccupationExpertises)
			{
				if (occupationExpertise.OccupationUnlockable == requirement.OccupationUnlockable && occupationExpertise.Level >= requirement.MinLevel)
				{
					return true;
				}
			}
		}
		return false;
	}

	public override string GetControlPanelDisplayName(ContextRequirement requirement)
	{
		OccupationUnlockable occupationUnlockableByGUID = Settings.Get<Occupations>().GetOccupationUnlockableByGUID(requirement.OccupationUnlockable);
		string text = ((occupationUnlockableByGUID == null) ? "[None]" : occupationUnlockableByGUID.DisplayName);
		return "Has unlockable " + text;
	}
}
