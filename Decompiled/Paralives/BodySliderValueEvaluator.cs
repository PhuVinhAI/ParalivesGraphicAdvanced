using Setting;

public class BodySliderValueEvaluator : ContextEvaluator
{
	public override bool Evaluate(ContextRequirement requirement, ContextData data)
	{
		AssetCharacter character = _assetManager.GetCharacter(data.CharacterGUID);
		if (character == null)
		{
			return false;
		}
		float characterSliderValue = CharacterDeformationSliderManager.Instance.GetCharacterSliderValue(character, requirement.BodySlider);
		return ComparaisonService.Compare(requirement.Rule, characterSliderValue, requirement.Value);
	}

	public override string GetControlPanelDisplayName(ContextRequirement requirement)
	{
		if (requirement.BodySlider == 0L)
		{
			return $"Slider [...] is {requirement.Rule} {requirement.Value}";
		}
		DeformationSlider deformationSliderByGUID = Settings.Get<DeformationSliders>().GetDeformationSliderByGUID(requirement.BodySlider);
		if (deformationSliderByGUID == null)
		{
			return $"Slider [NULL] is {requirement.Rule} {requirement.Value}";
		}
		return $"Slider [{deformationSliderByGUID.DisplayName}] is {requirement.Rule} {requirement.Value}";
	}
}
