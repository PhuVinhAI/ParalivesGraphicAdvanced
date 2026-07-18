public class StorytellerBoolEvaluator : ContextEvaluator
{
	public override bool Evaluate(ContextRequirement requirement, ContextData data)
	{
		return requirement.StorytellerBool switch
		{
			StorytellerBools.EatAtWork => StorytellerManager.Instance.CurrentStoryteller.AutomaticallyEatAtWork, 
			StorytellerBools.UseToiletAtWork => StorytellerManager.Instance.CurrentStoryteller.AutomaticallyUseToiletAtWork, 
			_ => false, 
		};
	}

	public override string GetControlPanelDisplayName(ContextRequirement requirement)
	{
		return $"Storyteller bool {requirement.StorytellerBool} is true";
	}
}
