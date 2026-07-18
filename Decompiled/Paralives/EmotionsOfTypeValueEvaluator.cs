public class EmotionsOfTypeValueEvaluator : ContextEvaluator
{
	public override bool Evaluate(ContextRequirement requirement, ContextData data)
	{
		if (data.CharacterGUID == 0L)
		{
			return false;
		}
		AssetCharacter character = _assetManager.GetCharacter(data.CharacterGUID);
		int num = 0;
		if (requirement.EmotionsInControl == EmotionsInControl.Positive || requirement.EmotionsInControl == EmotionsInControl.None)
		{
			num += EmotionManager.Instance.GetTotalEmotions(character, positive: true);
		}
		if (requirement.EmotionsInControl == EmotionsInControl.Negative || requirement.EmotionsInControl == EmotionsInControl.None)
		{
			num += EmotionManager.Instance.GetTotalEmotions(character, positive: false);
		}
		return ComparaisonService.Compare(requirement.Rule, num, requirement.Value);
	}

	public override string GetControlPanelDisplayName(ContextRequirement requirement)
	{
		if (requirement.EmotionsInControl == EmotionsInControl.None)
		{
			return $"Emotions values are {requirement.Rule} {requirement.Value}";
		}
		return $"{requirement.EmotionsInControl} emotions values are {requirement.Rule} {requirement.Value}";
	}
}
