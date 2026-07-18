public class IsAtOccupationEvaluator : ContextEvaluator
{
	public override bool Evaluate(ContextRequirement requirement, ContextData data)
	{
		return _assetManager.GetCharacter(data.CharacterGUID).Data.CurrentOccupationIndex != -1;
	}
}
