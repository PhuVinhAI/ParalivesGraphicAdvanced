public class HeightEvaluator : ContextEvaluator
{
	public override bool Evaluate(ContextRequirement requirement, ContextData data)
	{
		float height = CharacterHeightManager.Instance.GetHeight(data.CharacterGUID);
		return ComparaisonService.Compare(requirement.Rule, height, requirement.Value);
	}
}
