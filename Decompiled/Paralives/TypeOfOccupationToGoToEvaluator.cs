using Setting;

public class TypeOfOccupationToGoToEvaluator : ContextEvaluator
{
	public override bool Evaluate(ContextRequirement requirement, ContextData data)
	{
		AssetCharacter character = _assetManager.GetCharacter(data.CharacterGUID);
		Occupation occupationByIndex = OccupationsManager.Instance.GetOccupationByIndex(character, character.Data.OccupationIndexToGoTo);
		if (occupationByIndex == null)
		{
			return false;
		}
		return occupationByIndex.Type == requirement.OccupationType;
	}
}
