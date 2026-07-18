using Setting;
using UnityEngine;
using UnityEngine.UI;

public class UIAdvancedPersonality : UIWindow
{
	[Header("Header")]
	public UICharacterCreator UICharacterCreator;

	public UIAdvancedPersonalityTraitGroup TraitGroup;

	public RectTransform Container;

	public RectTransform PersonalityGroupsContainer;

	public UIList PersonalityTraitList;

	protected override void OnShow()
	{
		RefreshUI();
	}

	public void RefreshUI()
	{
		AssetCharacter characterByGUID = CharacterManager.Instance.GetCharacterByGUID(UICharacterCreator.PlayerOwner.Player.GetSelectedCharacterGUID());
		Personalities personalities = Settings.Get<Personalities>();
		ContextData data = new ContextData
		{
			CharacterGUID = characterByGUID.GUID
		};
		int index = 0;
		PersonalityTrait[] personalityTraits = personalities.PersonalityTraits;
		foreach (PersonalityTrait personalityTrait in personalityTraits)
		{
			if (personalityTrait.PersonalityTraitCategory == personalities.AdvancedPersonality && personalityTrait.Choices != null && personalityTrait.Choices.Length != 0 && (personalityTrait.RequirementInAdvancedPersonality == null || ContextEvaluationManager.Instance.Evaluate(personalityTrait.RequirementInAdvancedPersonality, data)))
			{
				PersonalityTraitList.GetItemAtIndex<UIAdvancedPersonalityTraitGroup>(index++).Init(personalityTrait, characterByGUID);
			}
		}
		PersonalityTraitList.DeactivateAndPoolAllItemsAtIndexAndAfter(index);
		RebuildLayout();
	}

	private void RebuildLayout()
	{
		LayoutRebuilder.ForceRebuildLayoutImmediate(Container);
		LayoutRebuilder.ForceRebuildLayoutImmediate(PersonalityGroupsContainer);
	}

	public override void Back()
	{
		Hide();
	}
}
