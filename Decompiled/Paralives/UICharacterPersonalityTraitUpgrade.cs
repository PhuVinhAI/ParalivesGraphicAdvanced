using Setting;
using UnityEngine;
using UnityEngine.UI;

public class UICharacterPersonalityTraitUpgrade : UIWindow
{
	[Header("References")]
	public TranslatedText LabelPickUpgrade;

	public UIList ChoicesList;

	private int _nbChoices;

	private int _previousNbChoices = -1;

	public void Init(Personalities setting, AssetCharacter character, LevelUpTrait levelUpTrait, PersonalityTrait traitData)
	{
		PersonalityTraitCategory personalityTraitCategoryByGUID = setting.GetPersonalityTraitCategoryByGUID(levelUpTrait.PersonalityCategory);
		LabelPickUpgrade.SetParameters(character.Data.FullName, TranslationManager.Get("Trait_" + traitData.DisplayName), TranslationManager.Get("TraitCategory_" + personalityTraitCategoryByGUID.DisplayName));
		int num = 0;
		UlongAndGuid[] choices = traitData.Evolutions[levelUpTrait.EvolutionIndex].Choices;
		foreach (UlongAndGuid ulongAndGuid in choices)
		{
			UICharacterPersonalityTraitUpgradeChoice itemAtIndex = ChoicesList.GetItemAtIndex<UICharacterPersonalityTraitUpgradeChoice>(num++);
			PersonalityTrait personalityTraitByGUID = setting.GetPersonalityTraitByGUID(ulongAndGuid);
			itemAtIndex.Init(this, traitData, personalityTraitByGUID, character);
		}
		_nbChoices = num;
		ChoicesList.DeactivateAndPoolAllItemsAtIndexAndAfter(num);
	}

	private void Update()
	{
		if (_nbChoices != _previousNbChoices)
		{
			_previousNbChoices = _nbChoices;
			RectTransform[] componentsInChildren = GetComponentsInChildren<RectTransform>();
			for (int i = 0; i < componentsInChildren.Length; i++)
			{
				LayoutRebuilder.ForceRebuildLayoutImmediate(componentsInChildren[i]);
			}
		}
	}
}
