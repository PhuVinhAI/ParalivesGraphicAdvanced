public class IsOccupationToGoToRabbitHoleEvaluator : ContextEvaluator
{
	public override bool Evaluate(ContextRequirement requirement, ContextData data)
	{
		AssetCharacter character = _assetManager.GetCharacter(data.CharacterGUID);
		return OccupationsManager.Instance.IsOccupationRabbitHole(character, character.Data.OccupationIndexToGoTo);
	}
}
