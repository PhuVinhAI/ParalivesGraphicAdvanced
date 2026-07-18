using Setting;

public class EmotionsAreInControlEvaluator : ContextEvaluator
{
	public override bool Evaluate(ContextRequirement requirement, ContextData data)
	{
		if (data.CharacterGUID == 0L)
		{
			return false;
		}
		AssetCharacter character = _assetManager.GetCharacter(data.CharacterGUID);
		ulong traitUsedToHaveEmotionsInControl = Settings.Get<Personalities>().TraitUsedToHaveEmotionsInControl;
		bool flag = false;
		foreach (PersonalityTraitSaveData personalityTrait in character.Data.Personality.PersonalityTraits)
		{
			if (personalityTrait.PersonalityTrait == traitUsedToHaveEmotionsInControl)
			{
				flag = true;
				break;
			}
		}
		if (!flag)
		{
			return requirement.EmotionsInControl == EmotionsInControl.None;
		}
		int totalEmotions = EmotionManager.Instance.GetTotalEmotions(character, positive: true);
		int totalEmotions2 = EmotionManager.Instance.GetTotalEmotions(character, positive: false);
		if (totalEmotions >= totalEmotions2)
		{
			return requirement.EmotionsInControl == EmotionsInControl.Positive;
		}
		return requirement.EmotionsInControl == EmotionsInControl.Negative;
	}

	public override float EvaluateFloat(ContextRequirement requirement, ContextData data)
	{
		if (data.CharacterGUID == 0L)
		{
			return 0f;
		}
		AssetCharacter character = _assetManager.GetCharacter(data.CharacterGUID);
		if (requirement.EmotionsInControl == EmotionsInControl.Positive)
		{
			return EmotionManager.Instance.GetTotalEmotions(character, positive: true);
		}
		if (requirement.EmotionsInControl == EmotionsInControl.Negative)
		{
			return EmotionManager.Instance.GetTotalEmotions(character, positive: false);
		}
		return 0f;
	}

	public override string GetControlPanelDisplayName(ContextRequirement requirement)
	{
		if (requirement.EmotionsInControl == EmotionsInControl.None)
		{
			return "No emotions are in control (not sensitive)";
		}
		return $"{requirement.EmotionsInControl} emotions are in control";
	}
}
