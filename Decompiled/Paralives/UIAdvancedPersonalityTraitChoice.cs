using Setting;
using UnityEngine;

public class UIAdvancedPersonalityTraitChoice : UIListItemBase
{
	[Header("References")]
	public UIAdvancedPersonality UIAdvancedPersonality;

	public TranslatedText ChoiceLabelTranslation;

	private AssetCharacter _currentCharacter;

	private ulong _choice;

	private ulong _trait;

	public void Init(PersonalityTrait choice, PersonalityTrait trait, AssetCharacter character)
	{
		_currentCharacter = character;
		_choice = choice.GUID;
		_trait = trait.GUID;
		ChoiceLabelTranslation.Key = "Trait_" + choice.DisplayName;
		(bool, bool) overridenChoice = PersonalityManager.Instance.GetOverridenChoice(character.GUID, choice.GUID);
		if (overridenChoice.Item1)
		{
			base.IsOn = overridenChoice.Item2;
			return;
		}
		base.IsOn = choice.DefaultValueRequirement != null && ContextEvaluationManager.Instance.Evaluate(choice.DefaultValueRequirement, new ContextData
		{
			CharacterGUID = character.GUID
		});
	}

	protected override void OnClick()
	{
		base.OnClick();
		PersonalityManager.Instance.AddAdvancedPersonalityTrait(_currentCharacter, _trait, _choice);
	}
}
