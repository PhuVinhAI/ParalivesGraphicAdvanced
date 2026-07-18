public class IsInsideEvaluator : ContextEvaluator
{
	public override bool Evaluate(ContextRequirement requirement, ContextData data)
	{
		return !_assetManager.GetCharacter(data.CharacterGUID).Data.IsOnTerrain;
	}
}
