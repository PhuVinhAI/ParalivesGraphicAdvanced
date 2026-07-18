using Setting;

public class OccupationIsTypeEvaluator : ContextEvaluator
{
	public override bool Evaluate(ContextRequirement requirement, ContextData data)
	{
		AssetCharacter character = AssetManager.Instance.GetCharacter(data.CharacterGUID);
		Occupation occupationByIndex = OccupationsManager.Instance.GetOccupationByIndex(character, data.OccupationIndex);
		if (occupationByIndex == null)
		{
			return false;
		}
		return occupationByIndex.Type == requirement.OccupationType;
	}
}
