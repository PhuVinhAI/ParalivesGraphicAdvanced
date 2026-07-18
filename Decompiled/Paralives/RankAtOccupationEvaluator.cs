public class RankAtOccupationEvaluator : ContextEvaluator
{
	public override bool Evaluate(ContextRequirement requirement, ContextData data)
	{
		AssetCharacter character = _assetManager.GetCharacter(data.CharacterGUID);
		if (character == null)
		{
			return false;
		}
		int num = 0;
		switch (requirement.OccupationFrom)
		{
		case OccupationFrom.ContextDataOccupationIndex:
			num = OccupationsManager.Instance.GetCharacterOccupationDataByIndex(character, data.OccupationIndex).Level;
			break;
		case OccupationFrom.AnyActiveOccupation:
		{
			for (int i = 0; i < character.Data.Occupations.Count; i++)
			{
				if (character.Data.Occupations[i].IsActive)
				{
					int level = character.Data.Occupations[i].Level;
					if (level > num)
					{
						num = level;
					}
				}
			}
			break;
		}
		}
		return ComparaisonService.Compare(requirement.Rule, num, requirement.Value);
	}

	public override (bool evaluatesTrue, float progress) EvaluateSince(ContextRequirement requirement, ContextData data)
	{
		AssetCharacter character = _assetManager.GetCharacter(data.CharacterGUID);
		if (character == null)
		{
			return (evaluatesTrue: false, progress: 0f);
		}
		int num = 0;
		switch (requirement.OccupationFrom)
		{
		case OccupationFrom.ContextDataOccupationIndex:
			num = OccupationsManager.Instance.GetCharacterOccupationDataByIndex(character, data.OccupationIndex).Level;
			break;
		case OccupationFrom.AnyActiveOccupation:
		{
			for (int i = 0; i < character.Data.Occupations.Count; i++)
			{
				if (character.Data.Occupations[i].IsActive)
				{
					int level = character.Data.Occupations[i].Level;
					if (level > num)
					{
						num = level;
					}
				}
			}
			break;
		}
		}
		bool item = ComparaisonService.Compare(requirement.Rule, num, requirement.Value);
		float item2 = (float)num / requirement.Value;
		return (evaluatesTrue: item, progress: item2);
	}
}
