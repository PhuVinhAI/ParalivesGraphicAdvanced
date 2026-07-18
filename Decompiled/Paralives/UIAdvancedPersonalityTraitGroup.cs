using Setting;
using UnityEngine;

public class UIAdvancedPersonalityTraitGroup : UIListItemBase
{
	[Header("References")]
	public UIAdvancedPersonality UIAdvancedPersonality;

	public TranslatedText TraitTranslation;

	public UIList PersonalityTraitChoicesList;

	public void Init(PersonalityTrait trait, AssetCharacter character)
	{
		TraitTranslation.Key = "Trait_" + trait.DisplayName;
		Personalities personalities = Settings.Get<Personalities>();
		for (int i = 0; i < trait.Choices.Length; i++)
		{
			PersonalityTrait personalityTraitByGUID = personalities.GetPersonalityTraitByGUID(trait.Choices[i]);
			PersonalityTraitChoicesList.GetItemAtIndex<UIAdvancedPersonalityTraitChoice>(i).Init(personalityTraitByGUID, trait, character);
		}
	}
}
