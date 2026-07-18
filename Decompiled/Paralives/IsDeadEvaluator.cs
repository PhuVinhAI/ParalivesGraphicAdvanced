public class IsDeadEvaluator : ContextEvaluator
{
	public override bool Evaluate(ContextRequirement requirement, ContextData data)
	{
		return _assetManager.GetCharacter(data.CharacterGUID)?.Data.IsDead ?? false;
	}
}
